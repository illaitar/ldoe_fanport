"""LPK1 binary asset pack format writer & verifier (Zstd-compressed, O(1) TOC lookup in Godot 4.8)."""
from __future__ import annotations

import hashlib
import struct
from pathlib import Path
import zstandard as zstd

MAGIC = b"LPK1"
VERSION = 1

KIND_TEX = 1
KIND_SPRITE = 2
KIND_MESH = 3
KIND_ANIM = 4
KIND_AUDIO_OGG = 5
KIND_UI_JSON = 6
KIND_SCENE_JSON = 7
KIND_CONFIG_JSON = 8
KIND_FONT = 9
KIND_MATERIAL = 10
KIND_RAW = 11

FLAG_RAW = 0
FLAG_ZSTD = 1


class LpkWriter:
    """Streams deduplicated, optionally Zstd-compressed binary records into an LPK1 archive."""

    def __init__(self, path: Path, zstd_level: int = 5) -> None:
        self.path = Path(path)
        self.path.parent.mkdir(parents=True, exist_ok=True)
        self._fp = self.path.open("wb")
        self._fp.write(b"\x00" * 28)  # Header placeholder
        self._cctx = zstd.ZstdCompressor(level=zstd_level)
        self._entries: dict[str, tuple[int, int, int, int, int]] = {}  # key -> (offset, comp_sz, raw_sz, flags, kind)
        self._hash_to_blob: dict[bytes, tuple[int, int, int, int]] = {}  # sha256 -> (offset, comp_sz, raw_sz, flags)
        self.raw_bytes_total = 0
        self.unique_comp_bytes = 0
        self.dedup_hits = 0

    def add(self, key: str, raw_data: bytes, kind: int, compress: bool = True, dedup: bool = True) -> None:
        if key in self._entries:
            return
        raw_sz = len(raw_data)
        self.raw_bytes_total += raw_sz

        if dedup:
            digest = hashlib.sha256(raw_data).digest()
            prev = self._hash_to_blob.get(digest)
            if prev is not None:
                off, comp_sz, p_raw, flags = prev
                self._entries[key] = (off, comp_sz, p_raw, flags, kind)
                self.dedup_hits += 1
                return
        else:
            digest = b""

        if compress and raw_sz >= 64:
            comp = self._cctx.compress(raw_data)
            if len(comp) < raw_sz * 0.96:
                payload = comp
                flags = FLAG_ZSTD
            else:
                payload = raw_data
                flags = FLAG_RAW
        else:
            payload = raw_data
            flags = FLAG_RAW

        off = self._fp.tell()
        self._fp.write(payload)
        comp_sz = len(payload)
        self.unique_comp_bytes += comp_sz
        self._entries[key] = (off, comp_sz, raw_sz, flags, kind)
        if dedup:
            self._hash_to_blob[digest] = (off, comp_sz, raw_sz, flags)

    def close(self) -> dict[str, int]:
        index_offset = self._fp.tell()
        toc_parts: list[bytes] = []
        for key, (off, comp_sz, raw_sz, flags, kind) in sorted(self._entries.items()):
            kb = key.encode("utf-8")
            toc_parts.append(struct.pack("<H", len(kb)))
            toc_parts.append(kb)
            toc_parts.append(struct.pack("<QIIBB", off, comp_sz, raw_sz, flags, kind))
        toc_raw = b"".join(toc_parts)
        toc_comp = self._cctx.compress(toc_raw)
        self._fp.write(toc_comp)

        self._fp.seek(0)
        self._fp.write(
            struct.pack(
                "<4sIIQII",
                MAGIC,
                VERSION,
                len(self._entries),
                index_offset,
                len(toc_comp),
                len(toc_raw),
            )
        )
        self._fp.close()
        final_size = self.path.stat().st_size
        return {
            "entries": len(self._entries),
            "unique_blobs": len(self._hash_to_blob) if self._hash_to_blob else len(self._entries),
            "dedup_hits": self.dedup_hits,
            "raw_bytes": self.raw_bytes_total,
            "pack_bytes": final_size,
        }


def verify_lpk(path: Path) -> tuple[int, int]:
    """Quick structural validation of an LPK1 archive."""
    data = Path(path).read_bytes()
    magic, ver, count, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    assert magic == MAGIC and ver == VERSION, f"Bad LPK1 header in {path}"
    toc_raw = zstd.ZstdDecompressor().decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
    assert len(toc_raw) == idx_rsz, f"TOC size mismatch in {path}"
    pos = 0
    for _ in range(count):
        (klen,) = struct.unpack_from("<H", toc_raw, pos)
        pos += 2 + klen
        off, csz, rsz, flags, _kind = struct.unpack_from("<QIIBB", toc_raw, pos)
        pos += 18
        assert off + csz <= idx_off, f"Entry out of bounds in {path}"
    assert pos == len(toc_raw)
    return count, len(data)
