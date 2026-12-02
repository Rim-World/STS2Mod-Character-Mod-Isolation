extends SceneTree

func _init() -> void:
	var src := OS.get_cmdline_user_args()[0]
	var dst := OS.get_cmdline_user_args()[1]
	var p := PCKPacker.new()
	print("pck_start=", p.pck_start(dst))
	print("add=", p.add_file("res://CharacterModIsolation/mod_image.png", src))
	print("flush=", p.flush())
	quit()
