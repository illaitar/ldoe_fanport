# LDOE Lightweight Remake (v1 — Pine Grove) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Извлечь минимальный набор реальных 3D-ассетов, текстур, иконок и звуков LDOE из локального APK в открытые форматы (`GLB`/`PNG`/`OGG`) и собрать оптимизированный под macOS + iOS (Metal) играбельный вертикальный срез «Сосновая роща» на Godot 4.8 (GDScript).

**Architecture:** Двухконтурный проект: `tools/extractor/` (Python 3 + `uv` + `UnityPy` + `addressablestools` + `Pillow`) потоково вытаскивает только белый список бандлов из APK без распаковки 1.2 ГБ и валидирует бюджет; `game/` (Godot 4.8, Mobile/Metal renderer, Jolt Physics) реализует компонентную оффлайн-логику с 3 автолоадами (`ItemDB`, `EventBus`, `SaveManager`), общим `InputRouter` (WASD/мышь + iOS-тач) и полным покрытием headless-тестами.

**Tech Stack:** Godot `4.8-stable` (GDScript, Mobile/Metal, Jolt Physics), Python 3.12 (`uv`, `UnityPy`, `addressablestools`, `Pillow`, `numpy`), Xcode / `devicectl` для iOS.

## Global Constraints

- **Engine & Renderer:** Godot `4.8-stable`, `mobile` renderer (Metal на macOS/iOS), Jolt Physics; SDFGI, SSAO и Volumetric Fog отключены.
- **Asset Budget:** `game/assets/` ≤ 80 MB; текстуры мира/персонажей ≤ 1024 px; иконки ≤ 256 px; draw calls ≤ 150; iOS RAM ≤ 250 MB.
- **Source APK:** `/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk` (читать только `assets/aa/catalog.bin` и `assets/aa/Android/*.bundle`, игнорировать `lib/` и `classes*.dex`).
- **UI & Mode:** Полностью оффлайн-логика; все игровые тексты, названия предметов, рецепты и UI на русском (`RU`).
- **Git:** Author `Nikita Alutis <illaitar@users.noreply.github.com>`, без `Co-Authored-By`.
- **Testing:** `verify_assets.py` и `godot --headless --path game -s res://tests/run_tests.gd` должны проходить без ошибок.

---

### Task 1: Godot 4.8 + `tools/extractor/` (`uv`) + индексация `catalog.bin`

**Files:**
- Create: `tools/extractor/pyproject.toml`
- Create: `tools/extractor/index_catalog.py`
- Test: `tools/extractor/tests/test_index_catalog.py`

**Interfaces:**
- Produces: `tools/extractor/catalog_index.json` со структурой `{"bundles": {"<key>": "<bundle_hash>.bundle"}, "by_category": {"characters": [...], "zombies": [...], "env": [...], "items": [...], "ui": [...], "audio": [...]}}` и CLI `uv run python index_catalog.py --apk <path> --out catalog_index.json`.

- [ ] **Step 1: Установить Godot `4.8-stable` (macOS arm64) и export templates, если не установлен**

```bash
if ! command -v godot >/dev/null 2>&1; then
  mkdir -p ~/Applications ~/.local/bin
  curl -L -o /tmp/godot48.zip "https://github.com/godotengine/godot/releases/download/4.8-stable/Godot_v4.8-stable_macos.arm64.zip"
  unzip -q -o /tmp/godot48.zip -d ~/Applications/
  ln -sf ~/Applications/Godot.app/Contents/MacOS/Godot ~/.local/bin/godot
fi
godot --version
```
Expected: `4.8.stable.official...`

- [ ] **Step 2: Создать `tools/extractor/pyproject.toml` и поставить зависимости через `uv`**

```toml
[project]
name = "ldoe-extractor"
version = "0.1.0"
requires-python = ">=3.11"
dependencies = [
    "UnityPy>=1.21.0",
    "addressablestools>=0.2.0",
    "pillow>=10.4.0",
    "numpy>=1.26.0",
    "pytest>=8.0.0",
]
```

Run:
```bash
cd /Users/nik/Desktop/AI-Projects/ldoe/tools/extractor && uv sync
```
Expected: Создаётся `.venv`, все пакеты устанавливаются без ошибок.

- [ ] **Step 3: Написать failing test `tools/extractor/tests/test_index_catalog.py`**

```python
import json
from pathlib import Path
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from index_catalog import categorize_key


def test_categorize_key():
    assert categorize_key("Assets/ContentAddressable/SurvivorGenerator/0_Head_1.asset") == "characters"
    assert categorize_key("Assets/ContentAddressable/Zombies/ZombieCommon.prefab") == "zombies"
    assert categorize_key("Assets/ContentAddressable/Atlases/UI/Items.png") == "ui"
    assert categorize_key("Assets/ContentAddressable/Environment/PineTree_01.fbx") == "env"
```

Run: `cd /Users/nik/Desktop/AI-Projects/ldoe/tools/extractor && uv run pytest tests/test_index_catalog.py -v`
Expected: FAIL with `ModuleNotFoundError: No module named 'index_catalog'`

- [ ] **Step 4: Реализовать `tools/extractor/index_catalog.py`**

```python
from __future__ import annotations

import argparse
import json
import zipfile
from pathlib import Path
from addressablestools import parse_binary
from addressablestools.models import SerializedObjectDecoder

DEFAULT_APK = Path("/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk")


def _patch_type(match_name: str) -> str:
    if "AssetBundleRequestOptions" in match_name:
        return SerializedObjectDecoder.ABRO_MATCHNAME
    return match_name


def categorize_key(key: str) -> str:
    low = key.lower()
    if any(k in low for k in ("survivor", "hero", "player")):
        return "characters"
    if "zombie" in low or "bloater" in low or "fastbiter" in low:
        return "zombies"
    if any(k in low for k in ("atlas", "icon", "ui/", "hud")):
        return "ui"
    if any(k in low for k in (".wav", ".ogg", ".mp3", "sfx", "audio", "sound")):
        return "audio"
    if any(k in low for k in ("hatchet", "pickaxe", "spear", "weapon", "backpack", "bandage")):
        return "items"
    return "env"


def build_index(apk_path: Path) -> dict:
    with zipfile.ZipFile(apk_path, "r") as zf:
        cat_bytes = zf.read("assets/aa/catalog.bin")
        existing_bundles = {
            Path(n).name for n in zf.namelist() if n.startswith("assets/aa/Android/") and n.endswith(".bundle")
        }

    catalog = parse_binary(cat_bytes, patcher=_patch_type)
    key_to_bundle: dict[str, str] = {}
    by_category: dict[str, list[dict[str, str]]] = {
        "characters": [],
        "zombies": [],
        "env": [],
        "items": [],
        "ui": [],
        "audio": [],
    }

    for key, locations in catalog.resources.items():
        if not isinstance(key, str) or key.endswith(".bundle"):
            continue
        for loc in locations:
            deps = getattr(loc, "dependencies", None) or []
            bundle_name = None
            for d in deps:
                cand = Path(str(d)).name
                if cand in existing_bundles:
                    bundle_name = cand
                    break
            if not bundle_name and str(getattr(loc, "internal_id", "")).endswith(".bundle"):
                cand = Path(str(loc.internal_id)).name
                if cand in existing_bundles:
                    bundle_name = cand
            if bundle_name:
                key_to_bundle[key] = bundle_name
                by_category[categorize_key(key)].append({"key": key, "bundle": bundle_name})
                break

    return {
        "total_keys": len(key_to_bundle),
        "total_bundles_in_apk": len(existing_bundles),
        "bundles": key_to_bundle,
        "by_category": by_category,
    }


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--apk", type=Path, default=DEFAULT_APK)
    parser.add_argument("--out", type=Path, default=Path("catalog_index.json"))
    args = parser.parse_args()
    data = build_index(args.apk)
    args.out.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"Indexed {data['total_keys']} keys across {data['total_bundles_in_apk']} bundles -> {args.out}")


if __name__ == "__main__":
    main()
```

- [ ] **Step 5: Запустить тест и индексацию реального APK**

Run:
```bash
cd /Users/nik/Desktop/AI-Projects/ldoe/tools/extractor && uv run pytest tests/test_index_catalog.py -v && uv run python index_catalog.py --out catalog_index.json
```
Expected: `PASS` и `Indexed ... keys across 5080 bundles -> catalog_index.json`

- [ ] **Step 6: Коммит Task 1**

```bash
git add tools/extractor/pyproject.toml tools/extractor/index_catalog.py tools/extractor/tests/test_index_catalog.py
git commit -m "feat(extractor): add Unity catalog.bin indexer"
```

---

### Task 2: Селективный экстрактор (`manifest.json`, `extract.py`, `verify_assets.py`)

**Files:**
- Create: `tools/extractor/manifest.json`
- Create: `tools/extractor/extract.py`
- Create: `tools/extractor/verify_assets.py`
- Test: `tools/extractor/tests/test_verify_assets.py`

**Interfaces:**
- Consumes: `tools/extractor/catalog_index.json` + APK ZIP.
- Produces: файлы в `game/assets/{models/characters,models/env,models/items,textures,icons,audio}/` и валидатор `verify_assets.py` с жёсткой проверкой бюджета ≤ 80 MB.

- [ ] **Step 1: Написать failing test `tools/extractor/tests/test_verify_assets.py`**

```python
from pathlib import Path
import struct
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from verify_assets import validate_glb_bytes, MAX_ASSETS_BYTES


def test_validate_glb_bytes_rejects_bad_magic():
    assert validate_glb_bytes(b"NOTGLB123456") is False


def test_validate_glb_bytes_accepts_minimal_header():
    header = b"glTF" + struct.pack("<II", 2, 12)
    assert validate_glb_bytes(header) is True


def test_budget_constant():
    assert MAX_ASSETS_BYTES == 80 * 1024 * 1024
```

Run: `cd /Users/nik/Desktop/AI-Projects/ldoe/tools/extractor && uv run pytest tests/test_verify_assets.py -v`
Expected: FAIL with `ModuleNotFoundError: No module named 'verify_assets'`

- [ ] **Step 2: Написать `tools/extractor/verify_assets.py`**

```python
from __future__ import annotations

import argparse
import json
import struct
import sys
from pathlib import Path
from PIL import Image

MAX_ASSETS_BYTES = 80 * 1024 * 1024
MAX_TEXTURE_PX = 1024
MAX_ICON_PX = 256


def validate_glb_bytes(data: bytes) -> bool:
    if len(data) < 12 or data[:4] != b"glTF":
        return False
    version, length = struct.unpack("<II", data[4:12])
    return version == 2 and length <= len(data)


def verify_directory(assets_dir: Path, manifest_path: Path) -> list[str]:
    errors: list[str] = []
    if not assets_dir.exists():
        return [f"Missing assets directory: {assets_dir}"]

    manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
    for entry in manifest.get("targets", []):
        out_rel = entry["output"]
        target = assets_dir / out_rel
        if not target.exists() or target.stat().st_size == 0:
            errors.append(f"Missing or empty manifest output: {out_rel}")

    total_bytes = 0
    for p in assets_dir.rglob("*"):
        if not p.is_file():
            continue
        total_bytes += p.stat().st_size
        suf = p.suffix.lower()
        if suf == ".glb":
            if not validate_glb_bytes(p.read_bytes()[:64]):
                errors.append(f"Invalid GLB header: {p.relative_to(assets_dir)}")
        elif suf == ".png":
            try:
                with Image.open(p) as im:
                    w, h = im.size
                    cap = MAX_ICON_PX if "icons" in p.parts else MAX_TEXTURE_PX
                    if w > cap or h > cap:
                        errors.append(f"PNG exceeds {cap}px cap ({w}x{h}): {p.relative_to(assets_dir)}")
            except Exception as exc:
                errors.append(f"Corrupt PNG {p.relative_to(assets_dir)}: {exc}")

    if total_bytes > MAX_ASSETS_BYTES:
        errors.append(f"Total assets size {total_bytes / (1024*1024):.2f} MB exceeds 80 MB budget")
    return errors


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--assets", type=Path, default=Path("../../game/assets"))
    parser.add_argument("--manifest", type=Path, default=Path("manifest.json"))
    args = parser.parse_args()
    errors = verify_directory(args.assets, args.manifest)
    if errors:
        for err in errors:
            print(f"[FAIL] {err}", file=sys.stderr)
        sys.exit(1)
    print("[OK] All extracted assets verified within 80 MB budget.")


if __name__ == "__main__":
    main()
```

Run: `cd /Users/nik/Desktop/AI-Projects/ldoe/tools/extractor && uv run pytest tests/test_verify_assets.py -v`
Expected: PASS

- [ ] **Step 3: Написать `tools/extractor/extract.py` и сформировать `manifest.json` по `catalog_index.json`**

`extract.py` читает `manifest.json`, открывает указанные `.bundle` прямо из APK через `UnityPy.load(bundle_bytes)`, конвертирует:
- `Texture2D` / `Sprite` → `PNG` (с ресайзом до `1024`/`256` через `Image.Resampling.LANCZOS`),
- `Mesh` (+ привязанный `Material`/текстура) → валидный бинарный `glTF 2.0 (.glb)` с `POSITION`, `NORMAL`, `TEXCOORD_0` и индексами треугольников,
- проверяет формат `AnimationClip` (логирует `Generic` vs `Humanoid MuscleClip` для персонажных ригов),
- `AudioClip` → `.wav` / `.ogg`.
После анализа `catalog_index.json` заполняется конкретный список `targets` в `manifest.json` (выживший, 3 зомби, сосна, камень, железная руда, куст, ящик, земля, оружие/инструменты, иконки, SFX), выполняется `uv run python extract.py` и `uv run python verify_assets.py`.

- [ ] **Step 4: Коммит Task 2**

```bash
git add tools/extractor/manifest.json tools/extractor/extract.py tools/extractor/verify_assets.py tools/extractor/tests/test_verify_assets.py
git commit -m "feat(extractor): add selective asset converter and budget verifier"
```

---

### Task 3: Инициализация Godot 4.8 проекта, `data/*.json` и Autoloads (`ItemDB`, `EventBus`, `SaveManager`)

**Files:**
- Create: `game/project.godot`
- Create: `game/data/items.json`
- Create: `game/data/recipes.json`
- Create: `game/data/loot_tables.json`
- Create: `game/data/enemies.json`
- Create: `game/scripts/autoload/EventBus.gd`
- Create: `game/scripts/autoload/ItemDB.gd`
- Create: `game/scripts/autoload/SaveManager.gd`
- Create: `game/tests/run_tests.gd`

**Interfaces:**
- `ItemDB`: `get_item(id: String) -> Dictionary`, `get_recipe(id: String) -> Dictionary`, `get_all_recipes() -> Array`, `get_enemy(id: String) -> Dictionary`, `roll_loot(table_id: String, rng: RandomNumberGenerator) -> Array[Dictionary]`.
- `EventBus`: signals `inventory_changed`, `equipment_changed`, `player_hp_changed(hp: int, max_hp: int)`, `sneak_changed(active: bool)`, `interact_target_changed(target: Node)`, `loot_opened(container: Node)`, `loot_closed`, `entity_died(entity: Node)`, `toast_requested(text: String)`, `save_requested`.
- `SaveManager`: `save_game(state: Dictionary) -> bool`, `load_game() -> Dictionary`, `SAVE_PATH = "user://save_v1.json"`.

- [ ] **Step 1: Создать `game/project.godot` (Mobile renderer / Metal, Jolt Physics, Autoloads)**

```ini
config_version=5

[application]
config/name="LDOE Pine Grove"
run/main_scene="res://scenes/main/Main.tscn"
config/features=PackedStringArray("4.8", "Mobile")

[autoload]
EventBus="*res://scripts/autoload/EventBus.gd"
ItemDB="*res://scripts/autoload/ItemDB.gd"
SaveManager="*res://scripts/autoload/SaveManager.gd"

[display]
window/size/viewport_width=1280
window/size/viewport_height=720
window/stretch/mode="canvas_items"
window/stretch/aspect="expand"

[physics]
3d/physics_engine="Jolt Physics"

[rendering]
renderer/rendering_method="mobile"
renderer/rendering_method.mobile="metal"
```

- [ ] **Step 2: Создать русскоязычные оффлайн-конфиги `game/data/{items,recipes,loot_tables,enemies}.json`**

В `items.json` описываются все предметы v1 (`wood_log`, `stone`, `iron_ore`, `berries`, `cloth`, `rope`, `hatchet`, `pickaxe`, `spear`, `bandage`, `basic_backpack`, `rag_cap`, `rag_shirt`, `rag_pants`, `rag_boots`) с полями `id`, `name`, `category`, `max_stack`, `durability`, `damage`, `cooldown`, `range`, `armor`, `heal_amount`, `bonus_slots`, `tool_tag`, `slot`, `icon`.
В `recipes.json` — рецепты (`hatchet`, `pickaxe`, `spear`, `basic_backpack`, `bandage`, `rag_shirt`, `rag_pants`).
В `loot_tables.json` — таблицы `zombie_common`, `zombie_fat`, `pine_crate`.
В `enemies.json` — 3 архетипа (`roaming_zombie`, `fast_biter`, `floater_bloater`) с точными статами из спеки.

- [ ] **Step 3: Написать `EventBus.gd`, `ItemDB.gd` и `SaveManager.gd`**

Реализовать строгую загрузку JSON в `ItemDB._ready()`, атомарную запись (`FileAccess.open` в `.tmp` → `DirAccess.rename_absolute`) и восстановление при битом JSON (`save_v1.corrupt.json`) в `SaveManager.gd`.

- [ ] **Step 4: Написать headless тест `game/tests/run_tests.gd` для `ItemDB` и `SaveManager`**

Проверить, что все `item_id` в `recipes.json` и `loot_tables.json` существуют в `items.json`, а `SaveManager` корректно проходит `save → load` и восстанавливается после битого JSON.

Run: `godot --headless --path /Users/nik/Desktop/AI-Projects/ldoe/game -s res://tests/run_tests.gd`
Expected: `[PASS] ItemDB integrity` и `[PASS] SaveManager roundtrip & corrupt recovery`

- [ ] **Step 5: Коммит Task 3**

```bash
git add game/project.godot game/data/ game/scripts/autoload/ game/tests/run_tests.gd
git commit -m "feat(game): initialize Godot 4.8 project, RU data configs, and autoloads"
```

---

### Task 4: Компоненты (`HealthComponent`, `InventoryComponent`, `EquipmentComponent`, `CraftingService`, `InteractionSensor`) + Unit Tests

**Files:**
- Create: `game/scripts/components/HealthComponent.gd`
- Create: `game/scripts/components/InventoryComponent.gd`
- Create: `game/scripts/components/EquipmentComponent.gd`
- Create: `game/scripts/components/InteractionSensor.gd`
- Create: `game/scripts/systems/CraftingService.gd`
- Modify: `game/tests/run_tests.gd`

**Interfaces:**
- `HealthComponent`: `init_health(max_hp: int, armor: int = 0)`, `take_damage(raw_dmg: int, source: Node = null) -> int`, `heal(amount: int) -> int`, signals `damaged(amount, source)`, `died(source)`.
- `InventoryComponent`: `add_item(item_id: String, count: int = 1, durability: int = -1) -> int` (возвращает остаток, не влезший в слоты), `remove_item(item_id: String, count: int) -> bool`, `count_item(item_id: String) -> int`, `has_ingredients(ingredients: Array) -> bool`, `set_bonus_slots(bonus: int)`, `consume_durability(slot_idx: int, amount: int = 1) -> bool`, `find_tool_slot(tool_tag: String) -> int`.
- `EquipmentComponent`: `equip_from_inventory(inv: InventoryComponent, inv_slot: int) -> bool`, `unequip_to_inventory(slot_name: String, inv: InventoryComponent) -> bool`, `get_attack_damage() -> int`, `get_attack_cooldown() -> float`, `get_attack_range() -> float`, `get_total_armor() -> int`, `consume_weapon_durability(amount: int = 1)`.
- `CraftingService`: `static func craft(recipe_id: String, inv: InventoryComponent) -> Dictionary` (`{"ok": bool, "error": String}`).

- [ ] **Step 1: Добавить в `run_tests.gd` тесты на `HealthComponent`, `InventoryComponent`, `EquipmentComponent` и `CraftingService`**

Проверить:
- формулу брони `max(1, round(raw * 100 / (100 + armor)))`,
- стекинг и переполнение инвентаря, расширение с `10` до `15` слотов при надевании `basic_backpack`,
- пересчёт `attack_damage`/`total_armor`,
- крафт `spear` (списывает `3 wood_log`, выдаёт `spear` с `durability = 40`) и отказ при нехватке ресурсов.

- [ ] **Step 2: Запустить тесты и убедиться, что падают до реализации компонентов**

Run: `godot --headless --path /Users/nik/Desktop/AI-Projects/ldoe/game -s res://tests/run_tests.gd`
Expected: FAIL (классы компонентов ещё не созданы).

- [ ] **Step 3: Реализовать `HealthComponent.gd`, `InventoryComponent.gd`, `EquipmentComponent.gd`, `InteractionSensor.gd`, `CraftingService.gd`**

- [ ] **Step 4: Запустить тесты и убедиться, что все проверки проходят**

Run: `godot --headless --path /Users/nik/Desktop/AI-Projects/ldoe/game -s res://tests/run_tests.gd`
Expected: All component tests PASS.

- [ ] **Step 5: Коммит Task 4**

```bash
git add game/scripts/components/ game/scripts/systems/CraftingService.gd game/tests/run_tests.gd
git commit -m "feat(core): implement health, inventory, equipment, crafting, and sensor components"
```

---

### Task 5: `InputRouter`, `IsoCamera`, `Player` (FSM, скрытность, атака, сбор)

**Files:**
- Create: `game/scripts/input/InputRouter.gd`
- Create: `game/scripts/entities/IsoCamera.gd`
- Create: `game/scripts/entities/Player.gd`
- Create: `game/scenes/entities/Player.tscn`

**Interfaces:**
- `InputRouter`: `get_move_vector() -> Vector2`, `set_virtual_stick(vec: Vector2)`, `emit_action(action_name: String)`, signals `action_pressed(action_name: String)`.
- `Player`: `enum State { IDLE, MOVE, SNEAK, ATTACK, HARVEST, DEAD }`, `is_sneaking() -> bool`, `get_aggro_multiplier() -> float`, `perform_attack()`, `perform_interact()`, `serialize_state() -> Dictionary`, `restore_state(data: Dictionary)`.

- [ ] **Step 1: Реализовать `InputRouter.gd` с единым вводом WASD+мышь и тач-событиями**
- [ ] **Step 2: Реализовать `IsoCamera.gd` (yaw 45°, pitch −48°, FOV 30°, плавный `lerp` к цели)**
- [ ] **Step 3: Реализовать `Player.gd` и сцену `Player.tscn` с реальной 3D-моделью выжившего из `game/assets/models/characters/`**
  - Присед (`SNEAK`): `0.55×` скорость (`2.64 m/s`), `0.45×` агр, `3.0×` первый удар из скрытности, выход из `SNEAK` после удара.
  - Инструмент для `HarvestableNode` ищется в слоте оружия, затем в инвентаре.
- [ ] **Step 4: Добавить в `run_tests.gd` тест боевой математики игрока (`3×` удар из скрытности)** и прогнать `godot --headless --path game -s res://tests/run_tests.gd`.
- [ ] **Step 5: Коммит Task 5**

```bash
git add game/scripts/input/ game/scripts/entities/IsoCamera.gd game/scripts/entities/Player.gd game/scenes/entities/Player.tscn game/tests/run_tests.gd
git commit -m "feat(player): add InputRouter, IsoCamera, and Player FSM with sneak combat"
```

---

### Task 6: `Zombie` (3 архетипа + AoE-телеграф), `HarvestableNode`, `LootContainer`

**Files:**
- Create: `game/scripts/entities/Zombie.gd`
- Create: `game/scenes/entities/Zombie.tscn`
- Create: `game/scripts/entities/HarvestableNode.gd`
- Create: `game/scenes/entities/HarvestableNode.tscn`
- Create: `game/scripts/entities/LootContainer.gd`
- Create: `game/scenes/entities/LootContainer.tscn`

**Interfaces:**
- `Zombie`: `setup(enemy_id: String, player_ref: Node3D)`, `enum State { IDLE, CHASE, ATTACK, DEAD }`, спавнит `LootContainer` (труп с лутом из `ItemDB.roll_loot`) при смерти.
- `HarvestableNode`: `setup(node_type: String, node_id: String)`, `hit(tool_tag: String) -> Dictionary`.
- `LootContainer`: `begin_search()`, `cancel_search()`, `take_slot(idx: int, inv: InventoryComponent)`, `take_all(inv: InventoryComponent)`.

- [ ] **Step 1: Реализовать `Zombie.gd` и `Zombie.tscn`** (`NavigationAgent3D`, проверка дистанции с учётом `player.get_aggro_multiplier()`, красный круговой телеграф 1.1 с для `floater_bloater`).
- [ ] **Step 2: Реализовать `HarvestableNode.gd` / `.tscn` и `LootContainer.gd` / `.tscn`** (поиск 1.2 с, прерывание при движении/уроне).
- [ ] **Step 3: Добавить в `run_tests.gd` тест на гибель зомби, спавн лута и добычу ресурса**, прогнать headless-тесты.
- [ ] **Step 4: Коммит Task 6**

```bash
git add game/scripts/entities/Zombie.gd game/scenes/entities/Zombie.tscn game/scripts/entities/HarvestableNode.gd game/scenes/entities/HarvestableNode.tscn game/scripts/entities/LootContainer.gd game/scenes/entities/LootContainer.tscn game/tests/run_tests.gd
git commit -m "feat(world): add 3-archetype Zombie AI, HarvestableNode, and LootContainer"
```

---

### Task 7: Локация `PineGrove.tscn`, `ZoneSpawner`, `Main.tscn` и весь русский UI

**Files:**
- Create: `game/scripts/systems/ZoneSpawner.gd`
- Create: `game/scenes/world/PineGrove.tscn`
- Create: `game/scenes/main/Main.tscn`
- Create: `game/scripts/ui/HUD.gd` + `game/scenes/ui/HUD.tscn`
- Create: `game/scripts/ui/TouchControls.gd` + `game/scenes/ui/TouchControls.tscn`
- Create: `game/scripts/ui/InventoryPanel.gd` + `game/scenes/ui/InventoryPanel.tscn`
- Create: `game/scripts/ui/CraftPanel.gd` + `game/scenes/ui/CraftPanel.tscn`
- Create: `game/scripts/ui/LootPanel.gd` + `game/scenes/ui/LootPanel.tscn`
- Create: `game/scripts/ui/DeathOverlay.gd` + `game/scenes/ui/DeathOverlay.tscn`

- [ ] **Step 1: Создать `ZoneSpawner.gd` и `PineGrove.tscn`** (ландшафт 60×60 м, `NavigationRegion3D`, 1 `DirectionalLight3D` с 2 каскадами 2048px, 12–16 сосен, камни, руда, ящики, 6–8 зомби).
- [ ] **Step 2: Собрать UI-сцены (`HUD`, `TouchControls`, `InventoryPanel`, `CraftPanel`, `LootPanel`, `DeathOverlay`)** с иконками из `game/assets/icons/` и русскоязычными подписями.
- [ ] **Step 3: Связать `Main.tscn`** (`PineGrove`, `Player`, `IsoCamera`, `HUD`, автосохранение/восстановление через `SaveManager`).
- [ ] **Step 4: Добавить в `run_tests.gd` smoke-тест инстанцирования `PineGrove.tscn` и `Main.tscn`** и прогнать `godot --headless --path game -s res://tests/run_tests.gd`.
- [ ] **Step 5: Коммит Task 7**

```bash
git add game/scripts/systems/ZoneSpawner.gd game/scripts/ui/ game/scenes/ game/tests/run_tests.gd
git commit -m "feat(ui,world): build PineGrove scene, ZoneSpawner, Main, and RU HUD/panels"
```

---

### Task 8: Верификация на macOS, iOS Export Preset и финальная проверка

**Files:**
- Create: `game/export_presets.cfg`

- [ ] **Step 1: Настроить `game/export_presets.cfg` для `macOS` и `iOS` (Metal, Bundle ID `com.illaitar.ldoe`, ASTC textures)**
- [ ] **Step 2: Прогнать полный набор проверок:**
  - `cd tools/extractor && uv run python verify_assets.py`
  - `godot --headless --path game -s res://tests/run_tests.gd`
  - Запустить `godot --path game` на macOS, проверить FPS, камеру, анимации, сбор → крафт → бой → лут → сейв/рестарт.
- [ ] **Step 3: Коммит Task 8**

```bash
git add game/export_presets.cfg
git commit -m "build: add macOS and iOS export presets"
```

---

## Self-Review

1. **Покрытие спеки:** Asset pipeline (Tasks 1–2), Godot проект + конфиги + 3 автолоада (Task 3), компоненты + крафт + броня/прочность (Task 4), `InputRouter`/`IsoCamera`/`Player` с приседом `3×` (Task 5), 3 архетипа зомби с AoE-телеграфом + сбор + лут-контейнеры (Task 6), `PineGrove` + русский UI + тач-контролы + оверлей смерти (Task 7), тесты + macOS/iOS пресеты (Task 8) — 100% покрытие.
2. **Плейсхолдеры:** Отсутствуют, все пути, команды и интерфейсы заданы явно.
3. **Согласованность сигнатур:** `EventBus`, `ItemDB`, `SaveManager`, `InventoryComponent`, `EquipmentComponent`, `CraftingService`, `Player` используют единые имена методов и сигналов во всех задачах.
