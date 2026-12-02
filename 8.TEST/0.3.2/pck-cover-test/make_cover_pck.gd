extends SceneTree

func _init() -> void:
	var root := OS.get_cmdline_user_args()[0]
	var dst := OS.get_cmdline_user_args()[1]
	var p := PCKPacker.new()
	print("pck_start=", p.pck_start(dst))
	print("add png=", p.add_file("res://CharacterModIsolation/mod_image.png", root + "/mod_image.png"))
	print("add import=", p.add_file("res://CharacterModIsolation/mod_image.png.import", root + "/mod_image.png.import"))
	print("add res=", p.add_file("res://CharacterModIsolation/mod_image.res", root + "/mod_image.res"))
	print("flush=", p.flush())
	quit()
