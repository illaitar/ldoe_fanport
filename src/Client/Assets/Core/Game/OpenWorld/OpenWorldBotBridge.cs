using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Core.OpenWorld;
using UnityEngine;
using UnityEngine.AI;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.OpenWorld
{
    public sealed class OpenWorldBotBridge : MonoBehaviour
    {
        private OpenWorldRuntime _runtime;
        private readonly List<BotTacticalAiController> _activeBotControllers = new List<BotTacticalAiController>();
        private readonly HashSet<string> _spawnedBotIdsInBattle = new HashSet<string>(StringComparer.Ordinal);

        public IReadOnlyList<BotTacticalAiController> ActiveBotControllers => _activeBotControllers;

        public void Init(OpenWorldRuntime runtime)
        {
            _runtime = runtime;
            _runtime.OnBattleEnteredExt += OnBattleEntered;
            _runtime.OnBattleDisposingExt += OnBattleDisposing;
            _runtime.OnLiveRaidExt += OnLiveRaidArrived;
        }

        private void OnBattleEntered(BattleController battle)
        {
            _activeBotControllers.Clear();
            _spawnedBotIdsInBattle.Clear();
            if (_runtime?.Session == null || battle?.Location == null) return;
            if (_runtime.Manager.Player.GlobalMapMovement.CurrentLevel > 0) return;

            SpawnBotsForSeamlessCell(battle, _runtime.Session.ActiveCell, Vector3.zero);
        }

        public void SpawnBotsForSeamlessCell(BattleController battle, GridCoord cell, Vector3 cellWorldCenter)
        {
            if (_runtime?.Session == null || battle?.Location == null) return;
            List<BotProfile> botsHere = BotSimService.GetAliveBotsInCell(_runtime.Session.Meta, cell);
            for (int i = 0; i < botsHere.Count; i++)
            {
                BotProfile bot = botsHere[i];
                if (!_spawnedBotIdsInBattle.Add(bot.BotId)) continue;
                bool isRaidingHere = bot.CurrentGoal == BotGoal.RaidTarget && bot.TargetCell == cell;
                if (cell == _runtime.Session.World.HomeCell && !isRaidingHere) continue;
                StartCoroutine(SpawnPersistentBotRoutine(battle, bot, isRaidingHere, cellWorldCenter, cell));
            }
        }

        private void OnLiveRaidArrived(RaidWarningRecord raid)
        {
            if (_runtime?.CurrentBattle == null || _runtime.Session == null) return;
            BotProfile raider = BotSimService.FindBot(_runtime.Session.Meta, raid.BotId);
            if (raider == null || !raider.IsAlive(_runtime.Session.Meta.WorldTimeSec)) return;
            Vector3 center = _runtime.ActiveStreamer != null && _runtime.ActiveStreamer.IsActiveInBattle
                ? _runtime.ActiveStreamer.CellToBattleWorld(_runtime.Session.ActiveCell)
                : Vector3.zero;
            StartCoroutine(SpawnPersistentBotRoutine(_runtime.CurrentBattle, raider, isRaidMode: true, center, _runtime.Session.ActiveCell));
        }

        public void ForceSpawnBotForDiagnostics(BattleController battle, BotProfile bot, bool isRaidMode)
        {
            if (battle == null || bot == null) return;
            Vector3 center = _runtime.ActiveStreamer != null && _runtime.ActiveStreamer.IsActiveInBattle
                ? _runtime.ActiveStreamer.CellToBattleWorld(_runtime.Session.ActiveCell)
                : Vector3.zero;
            StartCoroutine(SpawnPersistentBotRoutine(battle, bot, isRaidMode, center, _runtime.Session.ActiveCell));
        }

        private IEnumerator SpawnPersistentBotRoutine(BattleController battle, BotProfile bot, bool isRaidMode, Vector3 cellWorldCenter, GridCoord cell)
        {
            if (battle == null || battle.Location == null || battle.Character == null) yield break;

            string avatarId = PickNativeAvatarId(bot, battle);
            if (string.IsNullOrEmpty(avatarId)) yield break;

            Vector3 pPos = battle.Character.Position;
            float angle = ((bot.BotId.GetHashCode() & 255) / 255f) * Mathf.PI * 2f;
            float radius = isRaidMode ? 14f : 10f;
            Vector3 desired = pPos + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            desired.x = Mathf.Clamp(desired.x, cellWorldCenter.x - 28f, cellWorldCenter.x + 28f);
            desired.z = Mathf.Clamp(desired.z, cellWorldCenter.z - 28f, cellWorldCenter.z + 28f);
            if (NavMesh.SamplePosition(desired, out NavMeshHit hit, 10f, NavMesh.AllAreas))
            {
                desired = hit.position;
            }

            CharacterModel spawned = null;
            try
            {
                spawned = battle.Location.Characters.AddAvatarWithName(avatarId, desired, battle.Location, battle.Manager.Player, bot.DisplayName, 0f, bot.BotId);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[OpenWorldBotBridge] Failed to spawn {bot.DisplayName} ({avatarId}): {ex.Message}");
                yield break;
            }

            if (spawned == null) yield break;

            // Populate real carried loot into the spawned bot's inventory so looting corpse yields their real items!
            try
            {
                for (int i = 0; i < bot.CarriedLoot.Count && i < 6; i++)
                {
                    BotItemStack st = bot.CarriedLoot[i];
                    if (battle.Manager.References.InventoryStacks.ContainsKey(st.ItemId))
                    {
                        IInventoryStack invStack = battle.Manager.References.BuildInventoryStack(
                            st.ItemId, new Dictionary<string, object> { ["id"] = st.ItemId, ["amount"] = st.Amount });
                        spawned.Inventories.Add(invStack);
                    }
                }
                if (spawned.Stats.ContainsKey("health"))
                {
                    spawned.Stats["health"].SetAmount(Mathf.Clamp(bot.CurrentHp, 10f, bot.MaxHp));
                }
            }
            catch { }

            // Wait up to 3 seconds for LocationCharactersController to spawn the 3D view
            float startWait = Time.unscaledTime;
            CharacterController ctrl = null;
            while (Time.unscaledTime - startWait < 3.0f)
            {
                if (battle == null || battle.Characters == null) yield break;
                if (battle.Characters.TryGetValue(spawned, out ctrl) && ctrl != null) break;
                yield return null;
            }

            if (ctrl == null) yield break;

            if (!string.IsNullOrEmpty(bot.DisplayName))
            {
                spawned.SetName(bot.DisplayName);
                if (ctrl.CharacterContainer?.TextName != null)
                {
                    ctrl.CharacterContainer.TextName.text = bot.DisplayName;
                }
            }

            BotTacticalAiController ai = ctrl.gameObject.GetComponent<BotTacticalAiController>() ?? ctrl.gameObject.AddComponent<BotTacticalAiController>();
            ai.Init(_runtime, battle, ctrl, bot, isRaidMode, cellWorldCenter, cell);
            _activeBotControllers.Add(ai);

            string tagRu = isRaidMode ? "РЕЙДЕР" : bot.Archetype.ToString();
            string msg = $"В локации замечен выживший: {bot.DisplayName} (ур. {bot.Level}, {tagRu})";
            _runtime.ShowNativeNotification(msg, isRaidMode ? OpenWorldToastKind.Raid : OpenWorldToastKind.Info, alsoFollowPopup: true);
            try
            {
                string line = isRaidMode ? "Эта база теперь моя!" : "Стой! Не подходи!";
                battle.BattleUiController?.Speech(ctrl.CachedTransform, NotifyHudType.Bad, NotifyHudPriority.Great, line, 2.8f, 2.2f, false);
            }
            catch { }
            Debug.Log($"[OpenWorldBotBridge] Spawned live persistent bot {bot.DisplayName} ({avatarId}) at {desired} hp={bot.CurrentHp:F0}/{bot.MaxHp:F0} raid={isRaidMode}");
        }

        private void OnBattleDisposing(BattleController battle)
        {
            for (int i = 0; i < _activeBotControllers.Count; i++)
            {
                BotTacticalAiController ai = _activeBotControllers[i];
                if (ai != null && ai.Profile != null)
                {
                    _runtime.Session?.SaveMeta();
                }
            }
            _activeBotControllers.Clear();
            _spawnedBotIdsInBattle.Clear();
        }

        private static string PickNativeAvatarId(BotProfile bot, BattleController battle)
        {
            var avatars = battle.Manager.References.Avatars;
            string[] preferred = bot.Archetype == BotArchetype.Raider
                ? new[] { "home_raider_1", "home_raider_2", "bot_new", "bot_gather" }
                : (bot.Archetype == BotArchetype.BunkerHunter
                    ? new[] { "home_raider_3", "bot_new", "bot_gather" }
                    : new[] { "bot_gather", "bot_new", "home_raider_1" });

            for (int i = 0; i < preferred.Length; i++)
            {
                if (avatars.ContainsKey(preferred[i])) return preferred[i];
            }
            return null;
        }
    }
}
