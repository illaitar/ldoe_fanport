extends Node
## Autoload: SaveStore — atomic versioned JSON persistence with corrupt-file backup recovery.

const SCHEMA_VERSION: int = 2
const DEFAULT_SAVE_PATH: String = "user://ldoe_v2_save.json"

var disabled_for_tests: bool = false


func save_state(state: Dictionary, path: String = DEFAULT_SAVE_PATH) -> bool:
	if disabled_for_tests:
		return true
	var payload := state.duplicate(true)
	payload["schema_version"] = SCHEMA_VERSION
	payload["saved_unix"] = Time.get_unix_time_from_system()
	var tmp_path := path + ".tmp"
	var f := FileAccess.open(tmp_path, FileAccess.WRITE)
	if f == null:
		push_warning("SaveStore: cannot open temp save '%s'" % tmp_path)
		return false
	f.store_string(JSON.stringify(payload, "\t"))
	f.close()
	var abs_tmp := ProjectSettings.globalize_path(tmp_path)
	var abs_dst := ProjectSettings.globalize_path(path)
	var err := DirAccess.rename_absolute(abs_tmp, abs_dst)
	if err != OK:
		var f2 := FileAccess.open(path, FileAccess.WRITE)
		if f2 == null:
			return false
		f2.store_string(JSON.stringify(payload, "\t"))
		f2.close()
	return true


func load_state(path: String = DEFAULT_SAVE_PATH) -> Dictionary:
	if disabled_for_tests:
		return {}
	if not FileAccess.file_exists(path):
		return {}
	var txt := FileAccess.get_file_as_string(path)
	var json := JSON.new()
	if json.parse(txt) != OK or not (json.data is Dictionary):
		_backup_corrupt(path)
		return {}
	var data := json.data as Dictionary
	var ver := int(data.get("schema_version", -1))
	if ver != SCHEMA_VERSION:
		_backup_corrupt(path)
		return {}
	return data


func _backup_corrupt(path: String) -> void:
	var abs_src := ProjectSettings.globalize_path(path)
	var abs_bak := ProjectSettings.globalize_path(path + ".corrupt_%d.bak" % int(Time.get_unix_time_from_system()))
	DirAccess.rename_absolute(abs_src, abs_bak)
