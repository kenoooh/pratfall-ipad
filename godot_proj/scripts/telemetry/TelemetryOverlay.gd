extends CanvasLayer

## Modular, ultra-low-overhead telemetry overlay for iPadOS / Desktop.
## Each sensor can be toggled independently at runtime without affecting others.
## When all sensors are disabled, _process() is stopped for zero CPU/GPU overhead.

signal sensor_toggled(sensor_name: String, enabled: bool)

const CONFIG_PATH := "user://graphics_settings.cfg"
const CONFIG_SECTION := "telemetry"
const UPDATE_INTERVAL := 0.25 # 4 Hz refresh keeps overhead negligible.

@export var show_fps: bool = true:
	set(value):
		if show_fps == value:
			return
		show_fps = value
		_on_sensor_changed("fps", value)

@export var show_ram: bool = true:
	set(value):
		if show_ram == value:
			return
		show_ram = value
		_on_sensor_changed("ram", value)

@export var show_cpu: bool = false:
	set(value):
		if show_cpu == value:
			return
		show_cpu = value
		_on_sensor_changed("cpu", value)

@export var show_gpu: bool = true:
	set(value):
		if show_gpu == value:
			return
		show_gpu = value
		_sync_gpu_measurement()
		_on_sensor_changed("gpu", value)

@export var show_quick_button: bool = true:
	set(value):
		show_quick_button = value
		if _toggle_button:
			_toggle_button.visible = value

var _accum: float = 0.0
var _panel_open: bool = false

@onready var _safe_root: MarginContainer = $SafeRoot
@onready var _anchor: VBoxContainer = $SafeRoot/Anchor
@onready var _metrics_box: VBoxContainer = $SafeRoot/Anchor/MetricsPanel/MetricsVBox
@onready var _metrics_panel: PanelContainer = $SafeRoot/Anchor/MetricsPanel
@onready var _fps_label: Label = $SafeRoot/Anchor/MetricsPanel/MetricsVBox/FpsLabel
@onready var _ram_label: Label = $SafeRoot/Anchor/MetricsPanel/MetricsVBox/RamLabel
@onready var _cpu_label: Label = $SafeRoot/Anchor/MetricsPanel/MetricsVBox/CpuLabel
@onready var _gpu_label: Label = $SafeRoot/Anchor/MetricsPanel/MetricsVBox/GpuLabel
@onready var _toggle_button: Button = $SafeRoot/Anchor/HeaderRow/ToggleButton
@onready var _drawer: PanelContainer = $SafeRoot/Anchor/DrawerPanel
@onready var _fps_check: CheckButton = $SafeRoot/Anchor/DrawerPanel/DrawerVBox/FpsCheck
@onready var _ram_check: CheckButton = $SafeRoot/Anchor/DrawerPanel/DrawerVBox/RamCheck
@onready var _cpu_check: CheckButton = $SafeRoot/Anchor/DrawerPanel/DrawerVBox/CpuCheck
@onready var _gpu_check: CheckButton = $SafeRoot/Anchor/DrawerPanel/DrawerVBox/GpuCheck
@onready var _sr_check: CheckButton = $SafeRoot/Anchor/DrawerPanel/DrawerVBox/SrCheck
@onready var _fg_check: CheckButton = $SafeRoot/Anchor/DrawerPanel/DrawerVBox/FgCheck
@onready var _ll_check: CheckButton = $SafeRoot/Anchor/DrawerPanel/DrawerVBox/LlCheck
@onready var _res_option: OptionButton = $SafeRoot/Anchor/DrawerPanel/DrawerVBox/ResOption
@onready var _out_option: OptionButton = $SafeRoot/Anchor/DrawerPanel/DrawerVBox/OutOption
@onready var _gfx_status_label: Label = $SafeRoot/Anchor/DrawerPanel/DrawerVBox/GfxStatusLabel

const RENDER_PRESETS := [
	{"label": "Render scale: 50%", "scale": 50},
	{"label": "Render scale: 60%", "scale": 60},
	{"label": "Render scale: 67%", "scale": 67},
	{"label": "Render scale: 75%", "scale": 75},
	{"label": "Render scale: 85%", "scale": 85},
	{"label": "Render scale: Native (100%)", "scale": 100},
]

const OUTPUT_PRESETS := [
	{"label": "Out: iPad 11 (2360x1640)", "w": 2360, "h": 1640},
	{"label": "Out: 2048x1424", "w": 2048, "h": 1424},
	{"label": "Out: 1920x1334", "w": 1920, "h": 1334},
]

func _ready() -> void:
	layer = 120000
	process_mode = Node.PROCESS_MODE_ALWAYS
	_apply_mobile_ui_scale()
	_load_config()
	_populate_presets()
	_sync_ui_states()
	_sync_gpu_measurement()
	_apply_safe_area()
	get_viewport().size_changed.connect(_apply_safe_area)
	_wire_controls()
	_update_active_processing()
	if _is_any_sensor_enabled():
		_refresh_metrics()

var zoom := 1.0
var spikes := 0
var last_tick := 0

func _apply_mobile_ui_scale() -> void:
	var mobile := OS.has_feature("mobile")
	zoom = 1.6 if mobile else 1.0
	# Containers reset child scale. Scale the layer and compensate safe margins.
	for step in [-1, 1]:
		var button := Button.new()
		button.text = "-" if step < 0 else "+"
		button.pressed.connect(_resize_perf.bind(step))
		_toggle_button.get_parent().add_child(button)
	for button in _toggle_button.get_parent().get_children():
		button.custom_minimum_size = Vector2(164 if button == _toggle_button else 112, 112)
		button.add_theme_font_size_override("font_size", 40)
	for label in _metrics_box.get_children():
		label.add_theme_font_size_override("font_size", 28)
	var scroll := ScrollContainer.new()
	_anchor.remove_child(_drawer)
	_anchor.add_child(scroll)
	scroll.add_child(_drawer)
	scroll.name = "OptionsScroll"
	scroll.visible = false
	_resize_perf(0)

func _resize_perf(step: int) -> void:
	zoom = clampf(zoom + step * 0.1, 0.6, 2.5)
	_anchor.scale = Vector2.ONE * zoom
	_apply_safe_area()

func _exit_tree() -> void:
	if get_viewport() and get_viewport().size_changed.is_connected(_apply_safe_area):
		get_viewport().size_changed.disconnect(_apply_safe_area)
	var vp := get_viewport()
	if vp:
		RenderingServer.viewport_set_measure_render_time(vp.get_viewport_rid(), false)

func _unhandled_key_input(event: InputEvent) -> void:
	var key_event := event as InputEventKey
	if key_event != null and key_event.pressed and not key_event.echo:
		if key_event.keycode == KEY_F3:
			_on_toggle_drawer()
			get_viewport().set_input_as_handled()

func _process(delta: float) -> void:
	if not _is_any_sensor_enabled():
		set_process(false)
		return
	var now := Time.get_ticks_usec()
	if last_tick > 0 and now - last_tick > 33300:
		spikes += 1
	last_tick = now
	_accum += delta
	if _accum < UPDATE_INTERVAL:
		return
	_accum = 0.0
	_refresh_metrics()

func _is_any_sensor_enabled() -> bool:
	return show_fps or show_ram or show_cpu or show_gpu

func _on_sensor_changed(sensor_name: String, enabled: bool) -> void:
	sensor_toggled.emit(sensor_name, enabled)
	if is_node_ready():
		_sync_ui_states()
		_update_active_processing()
		if enabled:
			_refresh_metrics()
		_save_config()

func _update_active_processing() -> void:
	var any_enabled := _is_any_sensor_enabled()
	last_tick = 0
	set_process(any_enabled)
	if _metrics_panel:
		_metrics_panel.visible = any_enabled
	if _fps_label:
		_fps_label.visible = show_fps
	if _ram_label:
		_ram_label.visible = show_ram
	if _cpu_label:
		_cpu_label.visible = show_cpu
	if _gpu_label:
		_gpu_label.visible = show_gpu

func _sync_gpu_measurement() -> void:
	var vp := get_viewport()
	if vp:
		RenderingServer.viewport_set_measure_render_time(vp.get_viewport_rid(), show_gpu)

func _refresh_metrics() -> void:
	if show_fps and _fps_label:
		var base_fps: float = Engine.get_frames_per_second()
		var effective_fps: float = base_fps
		var fg_tag := ""
		var gfx := get_node_or_null("/root/UpscaleAndFrameGenManager")
		if gfx != null and gfx.has_method("get_effective_fps_multiplier"):
			var mult: float = float(gfx.call("get_effective_fps_multiplier"))
			effective_fps = base_fps * mult
			if mult > 1.01:
				fg_tag = " (Eff %.0f)" % effective_fps
		var frame_ms: float = (1000.0 / base_fps) if base_fps > 0.01 else 0.0
		_fps_label.text = "FPS: %.0f%s | %.1f ms" % [base_fps, fg_tag, frame_ms] + " | >33.3 ms: %d" % spikes

	if show_ram and _ram_label:
		var static_mb: float = float(OS.get_static_memory_usage()) / 1048576.0
		var peak_mb: float = float(OS.get_static_memory_peak_usage()) / 1048576.0
		var vram_mb: float = float(Performance.get_monitor(Performance.RENDER_VIDEO_MEM_USED)) / 1048576.0
		var vram_text := "%.1f MB" % vram_mb if vram_mb > 0.0 else "n/a"
		_ram_label.text = "Godot RAM: %.1f MB (Peak %.1f) | VRAM: %s" % [static_mb, peak_mb, vram_text]

	if show_cpu and _cpu_label:
		var proc_ms: float = Performance.get_monitor(Performance.TIME_PROCESS) * 1000.0
		var phys_ms: float = Performance.get_monitor(Performance.TIME_PHYSICS_PROCESS) * 1000.0
		var budget_ms: float = 16.67
		if Engine.max_fps > 0:
			budget_ms = 1000.0 / float(Engine.max_fps)
		var est_load: float = clampf(((proc_ms + phys_ms) / maxf(budget_ms, 0.01)) * 100.0, 0.0, 100.0)
		_cpu_label.text = "CPU: Proc %.2f ms | Phys %.2f ms | Load ~%.0f%%" % [proc_ms, phys_ms, est_load]

	if show_gpu and _gpu_label:
		var vp := get_viewport()
		var gpu_ms: float = 0.0
		if vp:
			gpu_ms = RenderingServer.viewport_get_measured_render_time_gpu(vp.get_viewport_rid())
		var draws: int = int(Performance.get_monitor(Performance.RENDER_TOTAL_DRAW_CALLS_IN_FRAME))
		var objs: int = int(Performance.get_monitor(Performance.RENDER_TOTAL_OBJECTS_IN_FRAME))
		var gpu_time_text := "%.2f ms" % gpu_ms if gpu_ms > 0.0 else "time n/a"
		_gpu_label.text = "GPU time: %s | Draws %d | Objs %d" % [gpu_time_text, draws, objs] + " | " + RenderingServer.get_video_adapter_name()

func _apply_safe_area() -> void:
	if not _safe_root:
		return
	var vp_size := get_viewport().get_visible_rect().size / zoom
	var win_size := Vector2(DisplayServer.window_get_size())
	var top_margin := 12
	var left_margin := 12
	var right_margin := 12
	var bottom_margin := 12
	if win_size.x > 0.0 and win_size.y > 0.0 and vp_size.x > 0.0 and vp_size.y > 0.0:
		var safe := DisplayServer.get_display_safe_area()
		if safe.size.x > 0 and safe.size.y > 0:
			var win_pos := DisplayServer.window_get_position()
			var sx := vp_size.x / win_size.x
			var sy := vp_size.y / win_size.y
			left_margin = maxi(12, int(round((safe.position.x - win_pos.x) * sx)) + 8)
			top_margin = maxi(12, int(round((safe.position.y - win_pos.y) * sy)) + 8)
			right_margin = maxi(12, int(round((win_pos.x + win_size.x - safe.end.x) * sx)) + 8)
			bottom_margin = maxi(12, int(round((win_pos.y + win_size.y - safe.end.y) * sy)) + 8)
	var scroll := _anchor.get_node_or_null("OptionsScroll") as ScrollContainer
	if scroll:
		scroll.custom_minimum_size = Vector2(minf(640, vp_size.x - left_margin - right_margin), clampf(vp_size.y - top_margin - bottom_margin - 370, 120, 980))
	_safe_root.add_theme_constant_override("margin_left", left_margin)
	_safe_root.add_theme_constant_override("margin_top", top_margin)
	_safe_root.add_theme_constant_override("margin_right", right_margin)
	_safe_root.add_theme_constant_override("margin_bottom", bottom_margin)

func _populate_presets() -> void:
	if _res_option:
		_res_option.clear()
		for preset in RENDER_PRESETS:
			_res_option.add_item(preset["label"])
	if _out_option:
		_out_option.clear()
		for preset in OUTPUT_PRESETS:
			_out_option.add_item(preset["label"])

func _wire_controls() -> void:
	if _toggle_button:
		_toggle_button.visible = show_quick_button
		_toggle_button.pressed.connect(_on_toggle_drawer)
	if _fps_check:
		_fps_check.toggled.connect(func(on: bool) -> void: show_fps = on)
	if _ram_check:
		_ram_check.toggled.connect(func(on: bool) -> void: show_ram = on)
	if _cpu_check:
		_cpu_check.toggled.connect(func(on: bool) -> void: show_cpu = on)
	if _gpu_check:
		_gpu_check.toggled.connect(func(on: bool) -> void: show_gpu = on)
	if _sr_check:
		_sr_check.toggled.connect(func(on: bool) -> void:
			var gfx := get_node_or_null("/root/UpscaleAndFrameGenManager")
			if gfx != null:
				gfx.set("super_resolution_enabled", on)
			_refresh_gfx_status()
		)
	if _fg_check:
		_fg_check.toggled.connect(func(on: bool) -> void:
			var gfx := get_node_or_null("/root/UpscaleAndFrameGenManager")
			if gfx != null:
				gfx.set("frame_generation_enabled", on)
		)
	if _ll_check:
		_ll_check.toggled.connect(func(on: bool) -> void:
			var gfx := get_node_or_null("/root/UpscaleAndFrameGenManager")
			if gfx != null:
				gfx.set("low_latency_sync", on)
		)
	if _res_option:
		_res_option.item_selected.connect(func(idx: int) -> void:
			if idx < 0 or idx >= RENDER_PRESETS.size():
				return
			var p: Dictionary = RENDER_PRESETS[idx]
			var gfx := get_node_or_null("/root/UpscaleAndFrameGenManager")
			if gfx != null and gfx.has_method("set_render_scale_percent"):
				gfx.call("set_render_scale_percent", float(p["scale"]))
			_refresh_gfx_status()
		)
	if _out_option:
		_out_option.item_selected.connect(func(idx: int) -> void:
			if idx < 0 or idx >= OUTPUT_PRESETS.size():
				return
			var p: Dictionary = OUTPUT_PRESETS[idx]
			var gfx := get_node_or_null("/root/UpscaleAndFrameGenManager")
			if gfx != null and gfx.has_method("set_output_resolution"):
				gfx.call("set_output_resolution", int(p["w"]), int(p["h"]))
			_refresh_gfx_status()
		)

func _on_toggle_drawer() -> void:
	_panel_open = not _panel_open
	if _drawer:
		_drawer.visible = _panel_open
		_drawer.get_parent().visible = _panel_open
	if _panel_open:
		_sync_ui_states()

func _sync_ui_states() -> void:
	if _fps_check:
		_fps_check.set_pressed_no_signal(show_fps)
	if _ram_check:
		_ram_check.set_pressed_no_signal(show_ram)
	if _cpu_check:
		_cpu_check.set_pressed_no_signal(show_cpu)
	if _gpu_check:
		_gpu_check.set_pressed_no_signal(show_gpu)
	var gfx := get_node_or_null("/root/UpscaleAndFrameGenManager")
	if gfx != null:
		if _sr_check:
			_sr_check.set_pressed_no_signal(bool(gfx.get("super_resolution_enabled")))
		if _fg_check:
			_fg_check.set_pressed_no_signal(bool(gfx.get("frame_generation_enabled")))
		if _ll_check:
			_ll_check.set_pressed_no_signal(bool(gfx.get("low_latency_sync")))
	_refresh_gfx_status()

func _refresh_gfx_status() -> void:
	if not _gfx_status_label:
		return
	var gfx := get_node_or_null("/root/UpscaleAndFrameGenManager")
	if gfx == null:
		_gfx_status_label.text = "Upscale: unavailable"
		return
	if not bool(gfx.get("super_resolution_enabled")):
		_gfx_status_label.text = "Upscale: disabled"
		return
	var backend := str(gfx.get("active_upscaler_backend"))
	var scale := float(gfx.call("get_effective_render_scale")) * 100.0
	_gfx_status_label.text = "Upscale: %s | render %d%%" % [backend, roundi(scale)]

func _load_config() -> void:
	var cfg := ConfigFile.new()
	if cfg.load(CONFIG_PATH) != OK:
		return
	show_fps = bool(cfg.get_value(CONFIG_SECTION, "show_fps", show_fps))
	# The earlier mobile config could persist RAM as disabled from the first overlay build.
	# Read the versioned key so RAM is visible by default after this update.
	show_ram = bool(cfg.get_value(CONFIG_SECTION, "show_ram_v2", true))
	show_cpu = bool(cfg.get_value(CONFIG_SECTION, "show_cpu", show_cpu))
	show_gpu = bool(cfg.get_value(CONFIG_SECTION, "show_gpu", show_gpu))

func _save_config() -> void:
	var cfg := ConfigFile.new()
	cfg.load(CONFIG_PATH)
	cfg.set_value(CONFIG_SECTION, "show_fps", show_fps)
	cfg.set_value(CONFIG_SECTION, "show_ram_v2", show_ram)
	cfg.set_value(CONFIG_SECTION, "show_cpu", show_cpu)
	cfg.set_value(CONFIG_SECTION, "show_gpu", show_gpu)
	cfg.save(CONFIG_PATH)
