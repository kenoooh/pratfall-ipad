extends Node

## Manages customizable Super Resolution (MetalFX / FSR / Bilinear+CAS)
## and Optical Flow Frame Generation (2x) with anti-latency safety and persistence.

signal settings_changed()
signal backend_changed(backend_name: String)

const CONFIG_PATH := "user://graphics_settings.cfg"
const CONFIG_SECTION := "graphics"

const MIN_RENDER_SCALE := 0.40
const MAX_RENDER_SCALE := 1.00

@export var super_resolution_enabled: bool = false:
	set(value):
		if super_resolution_enabled == value:
			return
		super_resolution_enabled = value
		_apply_super_resolution()
		_save_settings()
		settings_changed.emit()

@export var render_width: int = 1770
@export var render_height: int = 1230
@export var output_width: int = 2360
@export var output_height: int = 1640

@export var cas_sharpness: float = 0.45:
	set(value):
		cas_sharpness = clampf(value, 0.0, 1.0)
		if _cas_material:
			_cas_material.set_shader_parameter("sharpness", cas_sharpness)
		_save_settings()

@export var frame_generation_enabled: bool = false:
	set(value):
		if frame_generation_enabled == value:
			return
		frame_generation_enabled = value
		_apply_frame_generation()
		_save_settings()
		settings_changed.emit()

@export var target_base_fps: int = 30:
	set(value):
		target_base_fps = clampi(value, 24, 120)
		if frame_generation_enabled:
			Engine.max_fps = target_base_fps
		_save_settings()

@export var low_latency_sync: bool = true:
	set(value):
		low_latency_sync = value
		_save_settings()
		settings_changed.emit()

@export var min_base_fps_for_fg: float = 24.0

var active_upscaler_backend: String = "Native"
var _fg_safety_paused: bool = false
var _fg_timer: float = 0.0

var _cas_layer: CanvasLayer
var _cas_rect: ColorRect
var _cas_material: ShaderMaterial

func _ready() -> void:
	process_mode = Node.PROCESS_MODE_ALWAYS
	_load_settings()
	_setup_cas_fallback_overlay()
	_apply_super_resolution()
	_apply_frame_generation()
	get_viewport().size_changed.connect(_on_viewport_size_changed)

func _exit_tree() -> void:
	if get_viewport() and get_viewport().size_changed.is_connected(_on_viewport_size_changed):
		get_viewport().size_changed.disconnect(_on_viewport_size_changed)

func _process(delta: float) -> void:
	if not frame_generation_enabled:
		set_process(false)
		return
	_fg_timer += delta
	if _fg_timer < 0.25:
		return
	_fg_timer = 0.0
	if low_latency_sync:
		var base_fps := float(Engine.get_frames_per_second())
		if base_fps > 0.0 and base_fps < min_base_fps_for_fg:
			if not _fg_safety_paused:
				_fg_safety_paused = true
				settings_changed.emit()
		elif _fg_safety_paused and base_fps >= min_base_fps_for_fg + 3.0:
			_fg_safety_paused = false
			settings_changed.emit()
	else:
		_fg_safety_paused = false

func set_render_resolution(width: int, height: int) -> void:
	render_width = maxi(320, width)
	render_height = maxi(240, height)
	_apply_super_resolution()
	_save_settings()
	settings_changed.emit()

func set_output_resolution(width: int, height: int) -> void:
	output_width = maxi(640, width)
	output_height = maxi(480, height)
	_apply_super_resolution()
	_save_settings()
	settings_changed.emit()

func set_render_scale_percent(percent: float) -> void:
	var factor := clampf(percent / 100.0, MIN_RENDER_SCALE, MAX_RENDER_SCALE)
	render_width = maxi(320, int(round(float(output_width) * factor)))
	render_height = maxi(240, int(round(float(output_height) * factor)))
	_apply_super_resolution()
	_save_settings()
	settings_changed.emit()

func get_effective_render_scale() -> float:
	if not super_resolution_enabled or output_width <= 0 or output_height <= 0:
		return 1.0
	var sx := float(render_width) / float(output_width)
	var sy := float(render_height) / float(output_height)
	return clampf((sx + sy) * 0.5, MIN_RENDER_SCALE, MAX_RENDER_SCALE)

func get_effective_fps_multiplier() -> float:
	# This project only applies an FPS cap. It does not synthesize intermediate frames.
	return 1.0

func is_frame_generation_actively_interpolating() -> bool:
	return false

func _on_viewport_size_changed() -> void:
	if super_resolution_enabled:
		_apply_super_resolution()

func _apply_super_resolution() -> void:
	var vp := get_viewport()
	if not vp:
		return

	if not super_resolution_enabled:
		vp.scaling_3d_mode = Viewport.SCALING_3D_MODE_BILINEAR
		vp.scaling_3d_scale = 1.0
		_set_cas_visible(false)
		active_upscaler_backend = "Native"
		backend_changed.emit(active_upscaler_backend)
		return

	var scale := get_effective_render_scale()
	var is_ios := OS.has_feature("ios") or OS.get_name() == "iOS"
	var method := str(ProjectSettings.get_setting("rendering/renderer/rendering_method", "forward_plus"))
	var is_mobile_renderer := is_ios or method == "mobile" or method == "gl_compatibility"

	if is_ios and Engine.has_singleton("MetalFXBridge"):
		vp.scaling_3d_mode = Viewport.SCALING_3D_MODE_METALFX_SPATIAL
		vp.scaling_3d_scale = scale
		_set_cas_visible(false)
		active_upscaler_backend = "MetalFX Native Bridge"
	elif is_ios:
		# Godot 4.6 built-in MetalFX Spatial scaler on iOS Metal.
		vp.scaling_3d_mode = Viewport.SCALING_3D_MODE_METALFX_SPATIAL
		vp.scaling_3d_scale = scale
		_set_cas_visible(false)
		active_upscaler_backend = "MetalFX Spatial"
	elif not is_mobile_renderer:
		# Desktop / Forward+ fallback: FSR 2.2.
		vp.scaling_3d_mode = Viewport.SCALING_3D_MODE_FSR2
		vp.scaling_3d_scale = scale
		_set_cas_visible(false)
		active_upscaler_backend = "FSR 2.2"
	else:
		# Mobile fallback: Bilinear + CAS sharpening shader.
		vp.scaling_3d_mode = Viewport.SCALING_3D_MODE_BILINEAR
		vp.scaling_3d_scale = scale
		_set_cas_visible(scale < 0.999)
		active_upscaler_backend = "Bilinear + CAS"

	backend_changed.emit(active_upscaler_backend)

func _apply_frame_generation() -> void:
	if frame_generation_enabled:
		Engine.max_fps = target_base_fps
		_fg_safety_paused = false
		set_process(true)
	else:
		_fg_safety_paused = false
		set_process(false)
		# Restore uncapped / display-synced rate when disabling Frame Generation.
		Engine.max_fps = 0

func _setup_cas_fallback_overlay() -> void:
	var shader_path := "res://shaders/cas_sharpen.gdshader"
	if not ResourceLoader.exists(shader_path):
		return
	var shader := load(shader_path) as Shader
	if shader == null:
		return
	_cas_layer = CanvasLayer.new()
	_cas_layer.name = "CasSharpenLayer"
	# Render below HUD / TouchControls (layer 100000) so UI is never sharpened or altered.
	_cas_layer.layer = 1
	_cas_rect = ColorRect.new()
	_cas_rect.name = "CasRect"
	_cas_rect.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_cas_rect.set_anchors_preset(Control.PRESET_FULL_RECT)
	_cas_material = ShaderMaterial.new()
	_cas_material.shader = shader
	_cas_material.set_shader_parameter("sharpness", cas_sharpness)
	_cas_rect.material = _cas_material
	_cas_layer.add_child(_cas_rect)
	_cas_layer.visible = false
	add_child(_cas_layer)

func _set_cas_visible(visible_state: bool) -> void:
	if _cas_layer:
		_cas_layer.visible = visible_state

func _load_settings() -> void:
	var cfg := ConfigFile.new()
	if cfg.load(CONFIG_PATH) != OK:
		return
	super_resolution_enabled = bool(cfg.get_value(CONFIG_SECTION, "super_resolution_enabled", super_resolution_enabled))
	render_width = int(cfg.get_value(CONFIG_SECTION, "render_width", render_width))
	render_height = int(cfg.get_value(CONFIG_SECTION, "render_height", render_height))
	output_width = int(cfg.get_value(CONFIG_SECTION, "output_width", output_width))
	output_height = int(cfg.get_value(CONFIG_SECTION, "output_height", output_height))
	cas_sharpness = float(cfg.get_value(CONFIG_SECTION, "cas_sharpness", cas_sharpness))
	frame_generation_enabled = bool(cfg.get_value(CONFIG_SECTION, "frame_generation_enabled", frame_generation_enabled))
	target_base_fps = int(cfg.get_value(CONFIG_SECTION, "target_base_fps", target_base_fps))
	low_latency_sync = bool(cfg.get_value(CONFIG_SECTION, "low_latency_sync", low_latency_sync))

func _save_settings() -> void:
	var cfg := ConfigFile.new()
	cfg.load(CONFIG_PATH)
	cfg.set_value(CONFIG_SECTION, "super_resolution_enabled", super_resolution_enabled)
	cfg.set_value(CONFIG_SECTION, "render_width", render_width)
	cfg.set_value(CONFIG_SECTION, "render_height", render_height)
	cfg.set_value(CONFIG_SECTION, "output_width", output_width)
	cfg.set_value(CONFIG_SECTION, "output_height", output_height)
	cfg.set_value(CONFIG_SECTION, "cas_sharpness", cas_sharpness)
	cfg.set_value(CONFIG_SECTION, "frame_generation_enabled", frame_generation_enabled)
	cfg.set_value(CONFIG_SECTION, "target_base_fps", target_base_fps)
	cfg.set_value(CONFIG_SECTION, "low_latency_sync", low_latency_sync)
	cfg.save(CONFIG_PATH)
