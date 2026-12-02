extends SceneTree

func _init() -> void:
	var pck_path := OS.get_cmdline_user_args()[0]
	var resource_path := OS.get_cmdline_user_args()[1]
	print("pck=", pck_path)
	print("load_resource_pack=", ProjectSettings.load_resource_pack(pck_path, true))
	print("exists=", ResourceLoader.exists(resource_path))
	if ResourceLoader.exists(resource_path):
		var res = ResourceLoader.load(resource_path)
		print("res=", res)
		if res != null:
			print("class=", res.get_class())
			if res is Texture2D:
				print("size=", res.get_size())
	quit()
