#if LDOE_DEV || DEVELOPMENT_BUILD || UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Helpers;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Framework.Legacy.Resource.Renewable;
using Ldoe.Runtime.Rendering;
using UnityEngine;
using UnityEngine.AI;
using Debug = UnityEngine.Debug;

namespace Ldoe.Runtime.DebugTools
{
    public sealed class LdoeDebugOverlay : MonoBehaviour
    {
        private static LdoeDebugOverlay _instance;

        private bool _visible;
        private int _tab;
        private string _locationFilter = string.Empty;
        private string _customLocationId = "Farm_01";
        private int _targetLevel;
        private string _giveItemId = "aid_kit";
        private string _giveItemCount = "10";
        private bool _godMode;
        private string _statusMessage = string.Empty;
        private Vector2 _locScroll;
        private Vector2 _logScroll;
        private float _fpsSmoothed = 60f;
        private float _lastThreeFingerTapTime = -10f;
        private bool _threeFingerHeld;
        private List<string> _cachedLocationIds;

        private static readonly string[] QuickItems =
        {
            "glock", "rifle_m16", "machete", "aid_kit", "bandage",
            "backpack_military", "wood_1", "stone_1", "resource_plank_1", "resource_bar_1"
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (_instance != null || Application.isBatchMode)
            {
                return;
            }
            GameObject go = new GameObject("_LdoeDebugOverlay");
            DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            _instance = go.AddComponent<LdoeDebugOverlay>();
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (dt > 0.0001f)
            {
                _fpsSmoothed = Mathf.Lerp(_fpsSmoothed, 1f / dt, 0.1f);
            }

            if (Input.GetKeyDown(KeyCode.F1))
            {
                _visible = !_visible;
            }

            if (Input.touchCount == 3)
            {
                if (!_threeFingerHeld && Time.unscaledTime - _lastThreeFingerTapTime > 0.5f)
                {
                    _threeFingerHeld = true;
                    _lastThreeFingerTapTime = Time.unscaledTime;
                    _visible = !_visible;
                }
            }
            else if (Input.touchCount == 0)
            {
                _threeFingerHeld = false;
            }

            if (_godMode)
            {
                ApplyGodModeTick();
            }
        }

        private static void ApplyGodModeTick()
        {
            CharacterModel ch = GameManager.Instance?.Player?.Character;
            if (ch == null || ch.IsDead) return;
            var health = ch.Stats?["health"];
            if (health != null && health.GetAmount() < 100.0)
            {
                health.SetAmount(100.0);
            }
        }

        private void OnGUI()
        {
            if (!_visible)
            {
                return;
            }

            float scale = Mathf.Clamp(Screen.height / 720f, 1f, 2.2f);
            Matrix4x4 prevMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            float w = Mathf.Min(560f, (Screen.width / scale) - 24f);
            float h = Mathf.Min(620f, (Screen.height / scale) - 24f);
            Rect panel = new Rect(12f, 12f, w, h);

            GUI.Box(panel, "LDOE Dev Overlay (F1 / 3-finger tap)");
            GUILayout.BeginArea(new Rect(panel.x + 10f, panel.y + 24f, panel.width - 20f, panel.height - 34f));

            GUILayout.BeginHorizontal();
            if (GUILayout.Toggle(_tab == 0, "Locations", "Button")) _tab = 0;
            if (GUILayout.Toggle(_tab == 1, "Player", "Button")) _tab = 1;
            if (GUILayout.Toggle(_tab == 2, "Diagnostics", "Button")) _tab = 2;
            if (GUILayout.Button("X", GUILayout.Width(30f))) _visible = false;
            GUILayout.EndHorizontal();

            GameManager gm = GameManager.Instance;
            if (gm == null || !gm.LoadCompleted)
            {
                GUILayout.Label($"GameManager loading... (step={gm?.CurrentLoadStepId ?? "null"})");
            }
            else if (_tab == 0)
            {
                DrawLocationsTab(gm);
            }
            else if (_tab == 1)
            {
                DrawPlayerTab(gm);
            }
            else
            {
                DrawDiagnosticsTab(gm);
            }

            if (!string.IsNullOrEmpty(_statusMessage))
            {
                GUILayout.Space(4f);
                GUILayout.Label("Status: " + _statusMessage);
            }

            GUILayout.EndArea();
            GUI.matrix = prevMatrix;
        }

        private void DrawLocationsTab(GameManager gm)
        {
            string curScene = gm.GameSceneManager?.CurrentScene?.View?.Id ?? "none";
            string curLoc = gm.LocationsManager?.Current?.Description?.Id ?? "none";
            GUILayout.Label($"Scene: {curScene} | Location: {curLoc}");

            GUILayout.BeginHorizontal();
            GUILayout.Label("ID:", GUILayout.Width(24f));
            _customLocationId = GUILayout.TextField(_customLocationId);
            GUILayout.Label("Lvl:", GUILayout.Width(28f));
            if (GUILayout.Button("-", GUILayout.Width(24f))) _targetLevel = Mathf.Max(0, _targetLevel - 1);
            GUILayout.Label(_targetLevel.ToString(), GUILayout.Width(18f));
            if (GUILayout.Button("+", GUILayout.Width(24f))) _targetLevel = Mathf.Min(5, _targetLevel + 1);
            if (GUILayout.Button("Go", GUILayout.Width(48f)))
            {
                TeleportTo(gm, _customLocationId, _targetLevel, fresh: false);
            }
            if (GUILayout.Button("Fresh", GUILayout.Width(54f)))
            {
                TeleportTo(gm, _customLocationId, _targetLevel, fresh: true);
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Home")) TeleportTo(gm, gm.Player.GlobalMapMovement.HomeLocationId, 0, fresh: false);
            if (GUILayout.Button("GlobalMap"))
            {
                gm.GameSceneManager.SwitchLevel("global_map");
                _statusMessage = "Switched to global_map";
            }
            if (GUILayout.Button("Reload Current"))
            {
                string curGmId = gm.Player.GlobalMapMovement.GlobalMapLocationDescription?.Id;
                int curLvl = gm.Player.GlobalMapMovement.CurrentLevel;
                if (!string.IsNullOrEmpty(curGmId))
                {
                    TeleportTo(gm, curGmId, curLvl, fresh: true);
                }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Filter:", GUILayout.Width(44f));
            _locationFilter = GUILayout.TextField(_locationFilter);
            GUILayout.EndHorizontal();

            EnsureLocationCatalog(gm);
            _locScroll = GUILayout.BeginScrollView(_locScroll, GUILayout.ExpandHeight(true));
            if (_cachedLocationIds != null)
            {
                for (int i = 0; i < _cachedLocationIds.Count; i++)
                {
                    string id = _cachedLocationIds[i];
                    if (!string.IsNullOrEmpty(_locationFilter) &&
                        id.IndexOf(_locationFilter, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        continue;
                    }
                    if (GUILayout.Button(id))
                    {
                        _customLocationId = id;
                        TeleportTo(gm, id, _targetLevel, fresh: false);
                    }
                }
            }
            GUILayout.EndScrollView();
        }

        private void DrawPlayerTab(GameManager gm)
        {
            CharacterModel ch = gm.Player?.Character;
            double hp = ch?.Stats?["health"]?.GetAmount() ?? -1;
            double hunger = ch?.Stats?["hunger"]?.GetAmount() ?? -1;
            double thirst = ch?.Stats?["thirst"]?.GetAmount() ?? -1;
            double lvl = gm.Player?.Resources?["level"]?.GetAmount() ?? 1;
            GUILayout.Label($"Level: {lvl:F0} | HP: {hp:F0} | Hunger: {hunger:F0} | Thirst: {thirst:F0}");

            GUILayout.BeginHorizontal();
            _godMode = GUILayout.Toggle(_godMode, _godMode ? "GodMode: ON" : "GodMode: OFF", "Button");
            if (GUILayout.Button("Full Heal + Food/Water + Energy"))
            {
                RefillPlayerStats(gm);
            }
            if (GUILayout.Button("Close Dialogs"))
            {
                gm.ModelView?.DialogsModel?.HideDialog();
                gm.ModelView?.DialogsModel?.HideAllOverlayDialogs(true);
                _statusMessage = "Closed dialogs";
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(6f);
            GUILayout.Label("Give Item:");
            GUILayout.BeginHorizontal();
            _giveItemId = GUILayout.TextField(_giveItemId);
            _giveItemCount = GUILayout.TextField(_giveItemCount, GUILayout.Width(50f));
            if (GUILayout.Button("Give", GUILayout.Width(60f)))
            {
                int amt = int.TryParse(_giveItemCount, out int parsed) && parsed > 0 ? parsed : 1;
                GiveItem(gm, _giveItemId.Trim(), amt);
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(4f);
            for (int i = 0; i < QuickItems.Length; i += 2)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("+ " + QuickItems[i])) GiveItem(gm, QuickItems[i], 1);
                if (i + 1 < QuickItems.Length && GUILayout.Button("+ " + QuickItems[i + 1])) GiveItem(gm, QuickItems[i + 1], 1);
                GUILayout.EndHorizontal();
            }
        }

        private void DrawDiagnosticsTab(GameManager gm)
        {
            CharacterModel ch = gm.Player?.Character;
            Vector3 pos = ch != null ? ch.Position : Vector3.zero;
            bool onNav = NavMesh.SamplePosition(pos, out _, 4f, NavMesh.AllAreas);
            string inputState = gm.InputController?.InputModel != null ? gm.InputController.InputModel.State.ToString() : "null";
            string curDlg = gm.ModelView?.DialogsModel?.CurrentDialogId ?? "none";

            GUILayout.Label($"FPS: {_fpsSmoothed:F1} | Scene: {gm.GameSceneManager?.CurrentScene?.View?.Id} | Loc: {gm.LocationsManager?.Current?.Description?.Id}");
            GUILayout.Label($"Pos: {pos:F1} (NavMesh={onNav}) | Input: {inputState} | Dialog: {curDlg}");
            GUILayout.Label($"SaveDir: {SaveRootPath.Get()}");
            GUILayout.Label($"Logger: EXC={RuntimeFileLogger.ExceptionCount} ERR={RuntimeFileLogger.ErrorCount}");

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Test Save Sync Now"))
            {
                TestSaveSync(gm);
            }
            if (GUILayout.Button("Snapshot Save"))
            {
                SnapshotCurrentSave(gm);
            }
            if (GUILayout.Button($"Visual: {LdoeVisualProfile.CurrentPreset}"))
            {
                LdoeVisualProfile.Toggle();
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(4f);
            GUILayout.Label("Recent [EXC]/[ERR]:");
            string[] severe = RuntimeFileLogger.GetRecentSevereLogs();
            _logScroll = GUILayout.BeginScrollView(_logScroll, GUILayout.ExpandHeight(true));
            if (severe.Length == 0)
            {
                GUILayout.Label("(none)");
            }
            else
            {
                for (int i = severe.Length - 1; i >= Math.Max(0, severe.Length - 20); i--)
                {
                    GUILayout.Label(severe[i]);
                }
            }
            GUILayout.EndScrollView();
        }

        private void EnsureLocationCatalog(GameManager gm)
        {
            if (_cachedLocationIds != null) return;
            var locs = gm.References?.GlobalMaps?["0"]?.Locations;
            if (locs != null)
            {
                _cachedLocationIds = locs.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToList();
            }
        }

        public static bool TeleportTo(GameManager gm, string locationId, int level, bool fresh)
        {
            if (gm == null || !gm.LoadCompleted || string.IsNullOrWhiteSpace(locationId)) return false;
            string trimmed = locationId.Trim();
            if (string.Equals(trimmed, "global_map", StringComparison.OrdinalIgnoreCase))
            {
                gm.GameSceneManager.SwitchLevel("global_map");
                return true;
            }

            var locs = gm.References.GlobalMaps["0"].Locations;
            if (!locs.ContainsKey(trimmed) &&
                (string.Equals(trimmed, "Base_01", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(trimmed, "home", StringComparison.OrdinalIgnoreCase)))
            {
                trimmed = gm.Player.GlobalMapMovement.HomeLocationId;
            }

            if (!locs.TryGetValue(trimmed, out GlobalMapLocationDescription locDesc))
            {
                if (_instance != null) _instance._statusMessage = $"Unknown location '{locationId}'";
                return false;
            }

            int clampedLevel = Mathf.Clamp(level, 0, Math.Max(0, locDesc.Levels.Count - 1));
            gm.ModelView?.DialogsModel?.HideDialog();
            gm.ModelView?.DialogsModel?.HideAllOverlayDialogs(true);

            if (gm.Player.GlobalMapMovement.IsInsideLocation)
            {
                gm.LocationsManager.LeaveLocation(gm.Player.GlobalMapMovement.LastInsideLocation);
            }
            if (fresh)
            {
                gm.LocationsManager.GlobalMap.ReloadLocation(gm.Player, locDesc.Id, clampedLevel, null, true);
            }
            gm.Player.GlobalMapMovement.SetLocation(locDesc, clampedLevel, string.Empty);
            LocationModel loc = gm.LocationsManager.GetLocation(locDesc.Id, clampedLevel);
            string sceneId = gm.References.LocationsView[loc.Description.Id].Scene;
            gm.GameSceneManager.SwitchLevel(sceneId);

            if (_instance != null) _instance._statusMessage = $"Teleported -> {locDesc.Id} L{clampedLevel} ({sceneId})";
            return true;
        }

        private void RefillPlayerStats(GameManager gm)
        {
            CharacterModel ch = gm.Player?.Character;
            if (ch?.Stats != null)
            {
                ch.Stats["health"]?.SetAmount(100.0);
                ch.Stats["hunger"]?.SetAmount(100.0);
                ch.Stats["thirst"]?.SetAmount(100.0);
            }
            try
            {
                RenewableResource energy = gm.Player?.Context?.SyncModels?.UserModel?.Resources?.Get<RenewableResource>("energy");
                if (energy != null)
                {
                    energy.Amount = energy.Description.Maximum;
                }
            }
            catch { }
            _statusMessage = "Refilled HP/Hunger/Thirst/Energy";
        }

        private void GiveItem(GameManager gm, string itemId, int amount)
        {
            try
            {
                Dictionary<string, object> node = new Dictionary<string, object> { ["id"] = itemId, ["amount"] = amount };
                IInventoryStack stack = gm.References.BuildInventoryStack(itemId, node);
                if (stack == null)
                {
                    _statusMessage = $"Unknown item '{itemId}'";
                    return;
                }
                gm.Player.Character.Inventories.Add(stack);
                _statusMessage = $"Added {amount}x {itemId}";
            }
            catch (Exception ex)
            {
                _statusMessage = $"Give failed: {ex.Message}";
            }
        }

        private void TestSaveSync(GameManager gm)
        {
            Stopwatch sw = Stopwatch.StartNew();
            CryptoManager.SetForcedSave();
            gm.CryptoManager.FlushSaveSync();
            IDictionary<string, object> reloaded = gm.CryptoManager.GetData(gm.References);
            sw.Stop();
            bool ok = reloaded != null && reloaded.Count > 0;
            _statusMessage = $"SaveSync {(ok ? "OK" : "FAIL")} in {sw.Elapsed.TotalMilliseconds:F1}ms";
            Debug.Log("[LdoeDebugOverlay] " + _statusMessage);
        }

        private void SnapshotCurrentSave(GameManager gm)
        {
            CryptoManager.SetForcedSave();
            gm.CryptoManager.FlushSaveSync();
            string src = SaveRootPath.Get();
            string dst = Path.Combine(Application.persistentDataPath, "DevSnapshots", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(dst);
            int copied = 0;
            foreach (string f in Directory.GetFiles(src))
            {
                if (f.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase)) continue;
                File.Copy(f, Path.Combine(dst, Path.GetFileName(f)), overwrite: true);
                copied++;
            }
            _statusMessage = $"Snapshotted {copied} files -> {dst}";
            Debug.Log("[LdoeDebugOverlay] " + _statusMessage);
        }
    }
}
#endif
