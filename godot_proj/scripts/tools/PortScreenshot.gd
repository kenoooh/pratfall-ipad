extends Node

## Ferramenta de port (nao faz parte do jogo original).
## Executa uma sequencia de passos definida em PORT_STEPS (separados por ';'):
##   wait=<frames>          espera N frames de processo
##   shot=<arquivo.png>     salva screenshot do viewport principal
##   press=<texto>          procura um BaseButton cujo texto contenha <texto> e emite "pressed"
##   action=<input_action>  dispara uma acao do InputMap por 2 frames
##   quit                   encerra o jogo
## Exemplo: PORT_STEPS="wait=300;shot=C:\out\intro.png;press=Pular;wait=120;shot=C:\out\menu.png;quit"

func _ready() -> void:
	var steps := OS.get_environment("PORT_STEPS")
	if steps == "":
		return
	await get_tree().process_frame
	for step in steps.split(";", false):
		var parts := step.split("=", true, 1)
		var cmd := parts[0].strip_edges()
		var arg := parts[1] if parts.size() > 1 else ""
		match cmd:
			"wait":
				await _wait_frames(int(arg))
			"shot":
				await _save_shot(arg)
			"press":
				_press_button(arg)
			"pressname":
				_press_button_by_name(arg)
			"dumpbuttons":
				_dump_buttons()
			"action":
				await _press_action(arg)
			"quit":
				print("[PortScreenshot] quit")
				get_tree().quit(0)
				return
			_:
				print("[PortScreenshot] unknown step: ", step)

func _wait_frames(count: int) -> void:
	for _i in count:
		await get_tree().process_frame

func _save_shot(path: String) -> void:
	await RenderingServer.frame_post_draw
	var image := get_viewport().get_texture().get_image()
	var err := image.save_png(path)
	print("[PortScreenshot] shot=%s err=%s size=%s" % [path, err, str(image.get_size())])

func _find_button(node: Node, text: String) -> BaseButton:
	if node is BaseButton or (node is Node and node.has_method("get_text")):
		var label := ""
		if node is Button:
			label = node.text
		elif node is CheckButton or node is CheckBox:
			label = node.text
		if label != "" and label.to_lower().contains(text.to_lower()):
			return node as BaseButton
	for child in node.get_children():
		var found := _find_button(child, text)
		if found != null:
			return found
	return null

func _press_button(text: String) -> void:
	var button := _find_button(get_tree().root, text)
	if button == null:
		print("[PortScreenshot] button not found: ", text)
		return
	print("[PortScreenshot] pressing button: ", text, " -> ", button.name)
	button.emit_signal("pressed")

func _find_button_by_name(node: Node, name_text: String) -> BaseButton:
	if node is BaseButton and String(node.name).to_lower() == name_text.to_lower():
		return node as BaseButton
	for child in node.get_children():
		var found := _find_button_by_name(child, name_text)
		if found != null:
			return found
	return null

func _press_button_by_name(name_text: String) -> void:
	var button := _find_button_by_name(get_tree().root, name_text)
	if button == null:
		print("[PortScreenshot] button by name not found: ", name_text)
		return
	print("[PortScreenshot] pressing button by name: ", button.get_path())
	button.emit_signal("pressed")

func _dump_buttons() -> void:
	print("[PortScreenshot] dump buttons:")
	_dump_buttons_rec(get_tree().root)

func _dump_buttons_rec(node: Node) -> void:
	if node is BaseButton and node.is_visible_in_tree():
		var label := ""
		if node is Button:
			label = node.text
		print("  BTN ", node.get_path(), " name=", node.name, " text='", label, "' visible=", node.is_visible_in_tree())
	for child in node.get_children():
		_dump_buttons_rec(child)

func _press_action(action: String) -> void:
	var down := InputEventAction.new()
	down.action = action
	down.pressed = true
	Input.parse_input_event(down)
	await _wait_frames(2)
	var up := InputEventAction.new()
	up.action = action
	up.pressed = false
	Input.parse_input_event(up)
	await _wait_frames(2)
