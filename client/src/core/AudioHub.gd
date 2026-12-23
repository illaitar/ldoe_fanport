extends Node
## Autoload: AudioHub — pooled 2D UI and 3D spatial OGG Vorbis player backed by AssetRegistry.

const UI_POOL_SIZE: int = 8
const SFX3D_POOL_SIZE: int = 16

var _ui_pool: Array[AudioStreamPlayer] = []
var _ui_idx: int = 0
var _sfx3d_pool: Array[AudioStreamPlayer3D] = []
var _sfx3d_idx: int = 0
var _music_player: AudioStreamPlayer = null
var _muted: bool = false


func _ready() -> void:
	if DisplayServer.get_name() == "headless":
		_muted = true
		return
	for i in range(UI_POOL_SIZE):
		var p := AudioStreamPlayer.new()
		p.name = "UiSfx_%d" % i
		add_child(p)
		_ui_pool.append(p)
	for i in range(SFX3D_POOL_SIZE):
		var p3 := AudioStreamPlayer3D.new()
		p3.name = "Sfx3D_%d" % i
		p3.max_distance = 28.0
		p3.attenuation_model = AudioStreamPlayer3D.ATTENUATION_INVERSE_DISTANCE
		add_child(p3)
		_sfx3d_pool.append(p3)
	_music_player = AudioStreamPlayer.new()
	_music_player.name = "MusicPlayer"
	_music_player.volume_db = -14.0
	add_child(_music_player)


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
	if _muted or _music_player == null:
		return
	var stream := AssetRegistry.get_audio(clip_key_or_name)
	if stream == null:
		return
	stream.loop = true
	if _music_player.stream == stream and _music_player.playing:
		return
	_music_player.stream = stream
	_music_player.volume_db = volume_db
	_music_player.play()


func stop_music() -> void:
	if _music_player != null:
		_music_player.stop()
