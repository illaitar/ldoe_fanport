# Unity UI Porter & Renderer Plugin for Godot (`addons/unity_ui_porter`)

**Date:** 2026-12-25
**Target Engine:** Godot 4.8 (Forward+ Metal)
**Source Assets:** Last Day on Earth: Survival APK `1.55.2` (Unity `6000.3.29f1`, `1,303` uGUI trees + `7` UI Toolkit UXML/USS screens + `5,592` sprites)

---

## 1. Goal & Motivation

Replace ad-hoc hand-built Godot UI screens with a reusable hybrid Godot plugin (`addons/unity_ui_porter`) that:
1. Extracts **1-to-1 Unity UI definitions** (both uGUI `RectTransform` prefabs and UI Toolkit `.uxml`/`.uss` screens) **including serialized C# controller bindings (`MonoBehaviour` field → node path / sprite key / list)** and UI `Animator` clip states into `packs/ui.ldoepak` v3.
2. Provides a **faithful Unity UI rendering & layout engine inside Godot** (2-pass Unity `Horizontal`/`Vertical`/`GridLayoutGroup` + `LayoutElement` + `ContentSizeFitter` + `CanvasScaler`, 9-slice scaling with `pixelsPerUnitMultiplier`, `Filled` H/V/Radial, `Tiled`, `ScrollRect`, `Slider`, `Toggle`, `StateGroup`, and UI Toolkit Flexbox + USS class selectors).
3. Exports any APK screen into an **editable Godot `.tscn` scene** plus a **typed `*Bindings.gd` wrapper** (via headless CLI or a Godot `EditorPlugin` dock panel), separating ported visuals from gameplay logic.
4. Migrates **all 16 UI view modules** in `client/src/ui/views/` onto real APK-ported trees, verified with deterministic **Before / After** screenshots (`1280x720` Metal) and blind visual QA (`0 CRITICAL`, `0 MAJOR`).

---

## 2. System Architecture

```mermaid
flowchart LR
    APK["APK 1.55.2<br/>1,303 uGUI + 7 UXML/USS"] --> EXT["Extractor v3<br/>compile_ui.py + compile_uxml.py"]
    EXT --> PAK["packs/ui.ldoepak v3<br/>uGUI trees + UXML/USS<br/>+ MonoBehaviour bindings<br/>+ StateGroups + UI Anims"]
    PAK --> RT["addons/unity_ui_porter/runtime/<br/>UnityCanvas + 2-Pass Layout<br/>+ UnityImage + StateGroup<br/>+ UXML Flex + Bindings"]
    PAK --> EXP["addons/unity_ui_porter/exporter/<br/>UnityTscnExporter + Headless CLI"]
    PAK --> ED["addons/unity_ui_porter/editor/<br/>Godot EditorPlugin Dock"]
    EXP --> TSCN["client/ui_ported/*.tscn<br/>editable Godot scenes"]
    EXP --> BIND["client/ui_ported/*Bindings.gd<br/>typed C# field accessors"]
    RT --> TSCN
    TSCN --> VIEWS["16 Views in client/src/ui/views/<br/>gameplay logic & signals only"]
    BIND --> VIEWS
```

---

## 3. Data Format: `packs/ui.ldoepak` v3 (Backward Compatible)

Every uGUI tree record preserves all v2 fields (`name`, `active`, `anchor_min`, `anchor_max`, `anchored_pos`, `size_delta`, `pivot`, `scale`, `rot_z`, `image`, `raw_image`, `text`, `i2`, `button`, `layout`, `layout_elem`, `size_fitter`, `scroll_rect`, `slider`, `mask`, `flip`, `effect`, `scripts`, `state_groups`, `children`) and adds:

1. **`bindings` (root dictionary):**
   Maps `<ScriptShortName>` (or `<node_path>#<ScriptShortName>` when multiple instances exist, e.g. `MaterialCells`) to serialized C# fields extracted from custom `MonoBehaviour` typetrees:
   ```json
   {
     "ConversionPanel": {
       "node": "ConversionPanel",
       "fields": {
         "TitleIcon": {"t": "node", "v": "ConversionPanel/MainPanel/Header/TitleIcon"},
         "TitleLabel": {"t": "node", "v": "ConversionPanel/MainPanel/Header/TitleLabel"},
         "MaterialCells": {"t": "node_list", "v": [".../MaterialCell_0", ".../MaterialCell_1", ".../MaterialCell_2", ".../MaterialCell_3"]},
         "FuelCell": {"t": "node", "v": ".../FuelCell"},
         "ResultCell": {"t": "node", "v": ".../ResultCell"},
         "ProgressBar": {"t": "node", "v": ".../ProgressBar/Fill"},
         "ProgressBarAmountLabel": {"t": "node", "v": ".../ProgressBar/AmountLabel"},
         "RecipesButton": {"t": "node", "v": ".../RecipesButton"},
         "FuelBar": {"t": "node", "v": ".../FuelBar/Fill"}
       }
     }
   }
   ```
   Supported field value kinds:
   - `"node"`: resolved `PPtr<GameObject>` or `PPtr<Component>` → exact relative node path in the tree.
   - `"node_list"`: array of resolved node paths.
   - `"sprite"`: resolved `PPtr<Sprite>` → canonical `CAB:path_id` key in `packs/sprites.ldoepak`.
   - `"sprite_list"`: array of canonical sprite keys.
   - `"scalar"`: primitive `bool`/`int`/`float`/`str` configuration fields (capped at concise non-blob fields).

2. **`image.ppu_mult` & `image.use_sprite_mesh`:** exact `m_PixelsPerUnitMultiplier` (default `1.0`) for true 9-slice border scaling (`border_px / ppu_mult * ui_scale`).
3. **`scroll_rect.viewport` / `scroll_rect.content` / `scroll_rect.h_bar` / `scroll_rect.v_bar`:** resolved node paths for exact scroll viewport clipping and scrollable content binding.
4. **`slider.fill_rect` / `slider.handle_rect` / `slider.direction`:** resolved node paths so Unity `Slider` drives the real APK fill bar and handle knob.
5. **`toggle`:** `is_on`, `graphic` (resolved checkmark path), `interactable`.
6. **`aspect_fitter`:** `mode` (`WidthControlsHeight`, `HeightControlsWidth`, `FitInParent`, `EnvelopeParent`), `ratio`.
7. **`anim_states`:** extracted `Animator` / `AnimationClip` end-keyframe property overrides (`active`, `alpha`, `anchored_pos`, `scale`) keyed by clip/state name (`Open`, `Close`, `Idle`, `Active`, `Disabled`).
8. **UI Toolkit entries (`uxml/<ScreenName>`):** extracted from all 7 `.uxml` (`VisualTreeAsset`) + `.uss` (`StyleSheet`) bundles in APK `1.55.2`:
   - `kind: "uxml"`
   - `root`: hierarchical element tree (`type`, `name`, `classes`, `inline_style`, `text`, `template_ref`, `children`)
   - `styles`: decoded USS rules (`selector`, `specificity`, `props`: `flex_direction`, `flex_grow`, `flex_shrink`, `flex_wrap`, `align_items`, `justify_content`, `position`, `left/right/top/bottom`, `width/height/min_w/min_h/max_w/max_h`, `margin`, `padding`, `bg_color`, `bg_image`, `color`, `font_size`, `border_color`, `border_width`, `border_radius`, `display`, `overflow`, `unity_text_align`).

---

## 4. Godot Addon Structure (`client/addons/unity_ui_porter/`)

```text
client/addons/unity_ui_porter/
├── plugin.cfg
├── plugin.gd                         # EditorPlugin registration + dock lifecycle
├── runtime/
│   ├── UnityCanvas.gd                # CanvasScaler (ScaleWithScreenSize + live resize)
│   ├── UnityLayoutGroup.gd           # True 2-pass Unity H/V/Grid + LayoutElement + ContentSizeFitter
│   ├── UnityImage.gd                 # Simple / Sliced (ppu_mult) / Tiled / Filled / Flip
│   ├── UnityWidgetControls.gd        # UnityScrollView, UnitySlider, UnityToggle, UnityAspectFitter
│   ├── UnityStateController.gd       # StateGroup + UI Animator state playback
│   ├── UnityUiBindings.gd            # Runtime C# serialized field lookup & typed accessors
│   ├── UnityUxmlView.gd              # UI Toolkit UXML + USS Flexbox renderer + live class toggle
│   └── UnityUiRuntime.gd             # Unified factory: build_ugui(), build_uxml(), instantiate()
├── exporter/
│   ├── UnityTscnExporter.gd          # Compiles any ui_key -> .tscn + *Bindings.gd
│   └── UnityUiPorterCli.gd           # Headless CLI batch exporter (--all / --key <k>)
└── editor/
    ├── UnityUiDock.gd                # Search 1,303 uGUI + 7 UXML, live preview, StateGroup toggle, Export button
    └── UnityUiDock.tscn
```

### Key Runtime Design Decisions
- **True 2-Pass Unity Layout (`UnityLayoutGroup`):**
  - Instead of replacing Unity nodes with Godot `HBoxContainer`/`VBoxContainer` (which rejects background images and `ignoreLayout` children), `UnityLayoutGroup` extends `Control` and performs Unity's exact 2-pass layout on `NOTIFICATION_SORT_CHILDREN` and child resize:
    - **Pass 1 (bottom-up):** query each active child without `ignore_layout` for `(min_w, pref_w, flex_w)` and `(min_h, pref_h, flex_h)` from `LayoutElement` metadata, `Label` text size, nested `UnityLayoutGroup`, or `RectTransform.size_delta`. If `ContentSizeFitter` is attached (`MinSize` or `PreferredSize`), update own size accordingly.
    - **Pass 2 (top-down):** lay out children inside `padding` (`left, right, top, bottom`) with `spacing`, `child_alignment` (`0..8`), `child_control_w/h`, `child_force_expand_w/h`, `reverse_arrangement`, or `GridLayoutGroup` (`cell_size`, `spacing`, `constraint`, `constraint_count`). Children with `ignore_layout = true` keep their native Unity `RectTransform` anchors untouched!
- **9-Slice Precision (`UnityImage`):**
  - Scale patch margins by `ui_scale / ppu_mult` (clamped to `floor(min_dim * 0.48)` so corners never invert or distort on compact buttons).
- **Clean `.tscn` Serialization (`UnityTscnExporter`):**
  - Every generated `.tscn` uses exported script classes (`UnityCanvas`, `UnityLayoutGroup`, `UnityImage`, `UnityStateController`, `UnityUxmlView`) with `node.owner = scene_root`, storing sprite keys (`@export var sprite_key: String`) so `.tscn` files stay tiny, diffable, reload textures cleanly from `AssetRegistry` at runtime/editor, and never embed megabytes of duplicated PNGs.

---

## 5. Worked Examples (Traced With Real APK Numbers)

### Example A (uGUI): `ConversionPanel` (Woodworking Bench / Campfire)
1. **APK Source:** `af86d024115d0ab624eaee85c052ccae/ConversionPanel` — `249` MonoBehaviours, `6` Buttons, `4` Animators.
2. **Extracted Bindings (`packs/ui.ldoepak` v3):**
   - `ConversionPanel.TitleIcon`, `TitleLabel`, `SmallPanel`, `LargePanel`
   - `MaterialCells[0..3]` → each binds its own `ItemCellContainer` (`Root`, `Icon`, `Background`, `ActiveSprite`, `BlockedSprite`, `InactiveSprite`, `DurabilityBar`, `CountLabel`)
   - `FuelCell`, `ResultCell`, `ProgressBar`, `ProgressBarAmountLabel`, `RecipesButton`, `FuelBar`
3. **Exported Artifacts:**
   - `client/ui_ported/ConversionPanel.tscn` (exact APK hierarchy & 9-slice frames at `1920x1080` reference scaled dynamically to `1280x720`, `ui_scale = 0.6667`)
   - `client/ui_ported/ConversionPanelBindings.gd` (`recipes_button()`, `material_cells()`, `fuel_cell()`, `result_cell()`, `progress_bar()`, `fuel_bar()`, `title_label()`, `title_icon()`)
4. **Consumer (`DeathAndUtilityViews.gd`):**
   - Instantiates `ConversionPanel.tscn` (paired with `UI_InventoryPanel.tscn` on the left side, matching APK `Inventory.unity` split layout), wires `RecipesButton.pressed` → `RecipesDialog.tscn` (populated with `RecipeItem.tscn` instances), and binds live workbench state (`queued`, `ready`, `progress`, `fuel_sec`).

### Example B (UI Toolkit UXML/USS): `NewTrophyRoadDialog` (Survivor's Path)
1. **APK Source:** `NewTrophyRoadDialog.uxml` (`b2ae876531c14048086de585b5c7fef1.bundle`) + `TrophyRoad.uss` (`e793f0463f54dd6334a56d3b416a5fbd.bundle`).
2. **Extracted Data (`uxml/NewTrophyRoadDialog`):**
   - Full `VisualElement` hierarchy + decoded USS rules (`.tr-dialog`, `.tr-tabs`, `.tr-chapter__info-panel`, `.tr-chapter--locked`, `.tr-chapter--collapsed`, `.tr-chapter__quest-panel`, `.tr-buttons-panel`, `.close-button-host`, `.new-badge`).
3. **Exported Artifacts:**
   - `client/ui_ported/NewTrophyRoadDialog.tscn` (`UnityUxmlView`) + `NewTrophyRoadDialogBindings.gd`.
4. **Consumer (`ProgressionViews.gd`):**
   - Toggles real USS classes (`set_element_class(ch_node, "tr-chapter--locked", is_locked)`) and populates chapter/quest templates using the authentic APK stylesheet.

---

## 6. Complete 16-View Migration Matrix (3 Waves)

| Wave | View Script (`client/src/ui/views/`) | Ported APK Prefabs / UXML (`client/ui_ported/*.tscn`) |
|---|---|---|
| **1** | `BattleHudView.gd` | `Battle_UI_MainScreen.tscn`, `Battle_TaskTips.tscn`, `Battle_FollowStats.tscn` |
| **1** | `InventoryDialogView.gd` | `UI_InventoryPanel.tscn`, `Inventory_StatsDialog.tscn` |
| **1** | `LootDialogView.gd` | `LootPanel.tscn`, `Battle_ContainerDialog.tscn` |
| **1** | `CraftDialogView.gd` | `CraftDialogNew.tscn`, `RecipeCell.tscn`, `CraftFilterButton.tscn` |
| **1** | `DeathAndUtilityViews.gd` | `ConversionPanel.tscn`, `RecipesDialog.tscn`, `RecipeItem.tscn`, `TransportPanel.tscn`, `Battle_DeathDialog.tscn`, `Battle_UI_BuilderMenu.tscn` |
| **2** | `GlobalMapView.gd` | `GlobalMap_UICanvas.tscn`, `GoToDialogNew.tscn` |
| **2** | `LiftDialogView.gd` | `UI_LiftPanel.tscn` |
| **2** | `BunkerCouponView.gd` | `SupplyTerminalDialog.tscn` / `BunkerTerminal` APK layout |
| **2** | `TerminalDialogView.gd` | `HardModeTerminalDialog.tscn`, `TerminalCoordinatesPanel.tscn` |
| **2** | `BravoTerminalView.gd` | `TerminalBravoDialog.tscn` |
| **2** | `PerkModalView.gd` + `SettingsDialogView.gd` | `PerkItem.tscn` / `PerkAndAntiThreatItem.tscn`, `SettingsDialog.tscn` |
| **3** | `ProgressionViews.gd` | `NewTrophyRoadDialog.tscn` (**UXML/USS**), `RaidersPanel.tscn`, `ExpeditionRewardsInfoDialog.tscn` |
| **3** | `BaseAdvancedViews.gd` | `RecyclingPanel.tscn`, `WorkbenchUpgradeDialog.tscn`, `Inventory_AcidBathDialog.tscn` |
| **3** | `DogAndVehicleViews.gd` | `DogPanel.tscn`, `DogBreedingCell.tscn`, `TransportPanelATV.tscn` |
| **3** | `PortAndLabViews.gd` | `GenesisReputationDialog.tscn`, `LaboratoryTerminalPerksDialog.tscn`, `SyncDeliveryFurnitureDialog.tscn` |
| **3** | `UiSpriteHelper.gd` | Thin compatibility bridge delegating to `addons/unity_ui_porter` |

---

## 7. Before / After Screenshot Protocol & Verification Gates

1. **Deterministic Capture Harness (`client/src/tests/UiBeforeAfterCapture.gd` + `.tscn`):**
   - Captures **all 24 screens across all 16 UI views** at `1280x720` Metal with identical game state, inventory, and seed:
     - `--before` → `user://ui_before_after/before/<01..24>_<screen>.png` (captured **before** any UI migration begins).
     - `--after` → `user://ui_before_after/after/<01..24>_<screen>.png` (captured after each wave & final pass).
   - Python collage generator (`tools/apk_compiler/make_ui_before_after.py`) builds side-by-side **`ДО | ПОСЛЕ`** comparison sheets (`ui_before_after/comparisons/*.png`) + a master index image.
2. **Unit Tests (`client/src/tests/TestUnityUiPorter.tscn`):**
   - Verifies 2-pass `UnityLayoutGroup` (`H/V/Grid`, `ignoreLayout`, `ContentSizeFitter`), `UnityCanvas` scaling, `UnityImage` 9-slice & `Filled`, `UnityStateController`, `UnityUiBindings` C# field resolution, `UnityUxmlView` Flexbox & USS class toggling, and `UnityTscnExporter` `.tscn` save/reload round-trip.
3. **Regression & Visual QA Gates:**
   - All 7 existing headless test suites (`415+ PASSED, 0 FAILED, 0 SCRIPT ERROR`).
   - Blind visual QA critic (`visual-qa-critic-v2`) inspecting every migrated screen asking *"есть ли визуальные артефакты или что-то странное на этом скриншоте?"* → **`0 CRITICAL`, `0 MAJOR`**.
   - Local git commits authored strictly by `Nikita Alutis <illaitar@users.noreply.github.com>` (no `Co-Authored-By`, no `git push`).
