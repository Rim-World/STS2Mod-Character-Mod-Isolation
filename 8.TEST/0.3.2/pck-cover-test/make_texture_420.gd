extends SceneTree

func _init() -> void:
	var src := OS.get_cmdline_user_args()[0]
	var dst := OS.get_cmdline_user_args()[1]
	var img := Image.load_from_file(src)
	print("image=", img, " size=", img.get_size() if img else "null")
	img.resize(420, 420, Image.INTERPOLATE_LANCZOS)
	var tex := ImageTexture.create_from_image(img)
	print("tex=", tex, " size=", tex.get_size())
	print("save=", ResourceSaver.save(tex, dst))
	quit()
