extends Node
## Autoload: AudioHub — pooled 2D UI, 3D spatial SFX, music & ambient OGG Vorbis player with dedicated AudioServer buses.

const UI_POOL_SIZE: int = 8
const SFX3D_POOL_SIZE: int = 16
const BUS_SFX: String = "SFX"
const BUS_MUSIC: String = "Music"
const BUS_AMBIENT: String = "Ambient"

var _ui_pool: Array[AudioStreamPlayer] = []
var _ui_idx: int = 0
var _sfx3d_pool: Array[AudioStreamPlayer3D] = []
var _sfx3d_idx: int = 0
var _music_player: AudioStreamPlayer = null
var _ambient_player: AudioStreamPlayer = null
var _muted: bool = false
var current_music_key: String = ""
var current_ambient_key: String = ""


func _ready() -> void:
	_ensure_audio_buses()
	if DisplayServer.get_name() == "headless":
		_muted = true
		return
	for i in range(UI_POOL_SIZE):
		var p := AudioStreamPlayer.new()
		p.name = "UiSfx_%d" % i
		p.bus = BUS_SFX
		add_child(p)
		_ui_pool.append(p)
	for i in range(SFX3D_POOL_SIZE):
		var p3 := AudioStreamPlayer3D.new()
		p3.name = "Sfx3D_%d" % i
		p3.bus = BUS_SFX
		p3.unit_size = 12.0
		p3.max_db = 3.0
		p3.max_distance = 32.0
		p3.attenuation_model = AudioStreamPlayer3D.ATTENUATION_INVERSE_DISTANCE
		add_child(p3)
		_sfx3d_pool.append(p3)
	_music_player = AudioStreamPlayer.new()
	_music_player.name = "MusicPlayer"
	_music_player.bus = BUS_MUSIC
	_music_player.volume_db = -14.0
	add_child(_music_player)
	_ambient_player = AudioStreamPlayer.new()
	_ambient_player.name = "AmbientPlayer"
	_ambient_player.bus = BUS_AMBIENT
	_ambient_player.volume_db = -18.0
	add_child(_ambient_player)


func _ensure_audio_buses() -> void:
	for bname in [BUS_SFX, BUS_MUSIC, BUS_AMBIENT]:
		if AudioServer.get_bus_index(bname) == -1:
			var idx := AudioServer.bus_count
			AudioServer.add_bus(idx)
			AudioServer.set_bus_name(idx, bname)
			AudioServer.set_bus_send(idx, "Master")


func apply_audio_settings(sound_on: bool, music_on: bool) -> void:
	_ensure_audio_buses()
	AudioServer.set_bus_mute(0, false)
	var sfx_i := AudioServer.get_bus_index(BUS_SFX)
	if sfx_i >= 0:
		AudioServer.set_bus_mute(sfx_i, not sound_on)
	var amb_i := AudioServer.get_bus_index(BUS_AMBIENT)
	if amb_i >= 0:
		AudioServer.set_bus_mute(amb_i, not sound_on)
	var mus_i := AudioServer.get_bus_index(BUS_MUSIC)
	if mus_i >= 0:
		AudioServer.set_bus_mute(mus_i, not music_on)


func play_sfx(clip_key_or_name: String, volume_db: float = -2.0, pitch: float = 1.0) -> void:
	play_ui(clip_key_or_name, volume_db, pitch)


func play_ui(clip_key_or_name: String, volume_db: float = -2.0, pitch: float = 1.0) -> void:
	if _muted or _ui_pool.is_empty():
		return
	var stream := AssetRegistry.get_audio(clip_key_or_name)
	if stream == null:
		return
	var p := _ui_pool[_ui_idx]
	_ui_idx = (_ui_idx + 1) % _ui_pool.size()
	p.stream = stream
	p.volume_db = volume_db
	p.pitch_scale = pitch
	p.play()


func play_3d(clip_key_or_name: String, world_pos: Vector3, volume_db: float = 0.0, pitch_jitter: float = 0.04) -> void:
	if _muted or _sfx3d_pool.is_empty():
		return
	var stream := AssetRegistry.get_audio(clip_key_or_name)
	if stream == null:
		return
	var p := _sfx3d_pool[_sfx3d_idx]
	_sfx3d_idx = (_sfx3d_idx + 1) % _sfx3d_pool.size()
	p.global_position = world_pos
	p.stream = stream
	p.volume_db = volume_db
	p.pitch_scale = 1.0 + randf_range(-pitch_jitter, pitch_jitter) if pitch_jitter > 0.0 else 1.0
	p.play()


func play_music(clip_key_or_name: String, volume_db: float = -14.0) -> void:
	current_music_key = clip_key_or_name
	if _muted or _music_player == null:
		return
	var stream := AssetRegistry.get_audio(clip_key_or_name)
	if stream == null:
		return
	stream.loop = true
	if _music_player.stream == stream and _music_player.playing:
		_music_player.volume_db = volume_db
		return
	_music_player.stream = stream
	_music_player.volume_db = volume_db
	_music_player.play()


func stop_music() -> void:
	current_music_key = ""
	if _music_player != null:
		_music_player.stop()


func play_ambient(clip_key_or_name: String, volume_db: float = -18.0) -> void:
	current_ambient_key = clip_key_or_name
	if _muted or _ambient_player == null:
		return
	var stream := AssetRegistry.get_audio(clip_key_or_name)
	if stream == null:
		return
	stream.loop = true
	if _ambient_player.stream == stream and _ambient_player.playing:
		_ambient_player.volume_db = volume_db
		return
	_ambient_player.stream = stream
	_ambient_player.volume_db = volume_db
	_ambient_player.play()


func stop_ambient() -> void:
	current_ambient_key = ""
	if _ambient_player != null:
		_ambient_player.stop()
