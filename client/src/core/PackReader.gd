class_name PackReader
extends RefCounted
## O(1) indexed binary LPK1 archive reader supporting native Godot Zstd decompression.

const MAGIC_BYTES := [0x4C, 0x50, 0x4B, 0x31] # "LPK1"
const FLAG_ZSTD: int = 1

var pack_path: String = ""
var _file: FileAccess = null
var _toc: Dictionary = {} # key -> PackedInt64Array([offset, comp_size, raw_size, flags, kind])


func open(path: String) -> bool:
	close()
	if not FileAccess.file_exists(path):
		push_error("PackReader: missing pack file '%s'" % path)
		return false
	var f := FileAccess.open(path, FileAccess.READ)
	if f == null:
		push_error("PackReader: cannot open '%s'" % path)
		return false
	var hdr := f.get_buffer(28)
	if hdr.size() < 28:
		f.close()
		return false
	for i in range(4):
		if hdr[i] != MAGIC_BYTES[i]:
			push_error("PackReader: bad magic in '%s'" % path)
			f.close()
			return false
	var ver := hdr.decode_u32(4)
	if ver != 1:
		push_error("PackReader: unsupported version %d in '%s'" % [ver, path])
		f.close()
		return false
	var entry_count := hdr.decode_u32(8)
	var idx_offset := hdr.decode_u64(12)
	var idx_zsize := hdr.decode_u32(20)
	var idx_rsize := hdr.decode_u32(24)

	f.seek(idx_offset)
	var toc_comp := f.get_buffer(idx_zsize)
	var toc_raw := toc_comp.decompress(idx_rsize, FileAccess.COMPRESSION_ZSTD)
	if toc_raw.size() != idx_rsize:
		push_error("PackReader: TOC zstd decompress failed in '%s'" % path)
		f.close()
		return false

	_toc.clear()
	var pos := 0
	for _i in range(entry_count):
		var klen := toc_raw.decode_u16(pos)
		pos += 2
		var key := toc_raw.slice(pos, pos + klen).get_string_from_utf8()
		pos += klen
		var off := toc_raw.decode_u64(pos)
		var csz := toc_raw.decode_u32(pos + 8)
		var rsz := toc_raw.decode_u32(pos + 12)
		var flags := toc_raw.decode_u8(pos + 16)
		var kind := toc_raw.decode_u8(pos + 17)
		pos += 18
		_toc[key] = PackedInt64Array([off, csz, rsz, flags, kind])

	_file = f
	pack_path = path
	return true


func close() -> void:
	if _file != null:
		_file.close()
		_file = null
	_toc.clear()


func has_key(key: String) -> bool:
	return _toc.has(key)


func keys() -> Array:
	return _toc.keys()


func size() -> int:
	return _toc.size()


func read_bytes(key: String) -> PackedByteArray:
	if _file == null or not _toc.has(key):
		return PackedByteArray()
	var rec: PackedInt64Array = _toc[key]
	var off := rec[0]
	var csz := int(rec[1])
	var rsz := int(rec[2])
	var flags := int(rec[3])
	_file.seek(off)
	var payload := _file.get_buffer(csz)
	if (flags & FLAG_ZSTD) != 0:
		return payload.decompress(rsz, FileAccess.COMPRESSION_ZSTD)
	return payload


func read_json(key: String) -> Variant:
	var raw := read_bytes(key)
	if raw.is_empty():
		return null
	return JSON.parse_string(raw.get_string_from_utf8())
