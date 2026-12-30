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

            GridCoord activeCell = _runtime.Session.ActiveCell;
            SpawnBotsForSeamlessCell(battle, activeCell, Vector3.zero);

            // If player invaded a BotBase and owner is home or within 2 cells, summon owner to defend!
            CellBlueprint bp = _runtime.Session.World.GetCell(activeCell);
            if (bp.Poi == PoiType.BotBase && !string.IsNullOrEmpty(bp.BotOwnerId))
            {
                BotProfile owner = BotSimService.FindBot(_runtime.Session.Meta, bp.BotOwnerId);
                if (owner != null
                    && owner.IsAlive(_runtime.Session.Meta.WorldTimeSec)
                    && owner.CurrentCell.ChebyshevDistance(owner.HomeCell) <= 2
                    && _spawnedBotIdsInBattle.Add(owner.BotId))
                {
                    owner.CurrentCell = owner.HomeCell;
                    StartCoroutine(SpawnPersistentBotRoutine(battle, owner, isRaidMode: false, Vector3.zero, activeCell, isBaseDefender: true));
                }
            }
        }

        public void SpawnBotsForSeamlessCell(BattleController battle, GridCoord cell, Vector3 cellWorldCenter)
        {
            if (_runtime?.Session == null || battle?.Location == null) return;
            CellBlueprint bp = _runtime.Session.World.GetCell(cell);
            List<BotProfile> botsHere = BotSimService.GetAliveBotsInCell(_runtime.Session.Meta, cell);
            for (int i = 0; i < botsHere.Count; i++)
            {
                BotProfile bot = botsHere[i];
                if (!_spawnedBotIdsInBattle.Add(bot.BotId)) continue;
                bool isRaidingHere = bot.CurrentGoal == BotGoal.RaidTarget && bot.TargetCell == cell;
                if (cell == _runtime.Session.World.HomeCell && !isRaidingHere) continue;
                bool isDefendingBase = bp.Poi == PoiType.BotBase && bp.BotOwnerId == bot.BotId;
                StartCoroutine(SpawnPersistentBotRoutine(battle, bot, isRaidingHere, cellWorldCenter, cell, isDefendingBase));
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
            StartCoroutine(SpawnPersistentBotRoutine(_runtime.CurrentBattle, raider, isRaidMode: true, center, _runtime.Session.ActiveCell, isBaseDefender: false));
        }

        public void ForceSpawnBotForDiagnostics(BattleController battle, BotProfile bot, bool isRaidMode)
        {
            if (battle == null || bot == null) return;
            Vector3 center = _runtime.ActiveStreamer != null && _runtime.ActiveStreamer.IsActiveInBattle
                ? _runtime.ActiveStreamer.CellToBattleWorld(_runtime.Session.ActiveCell)
                : Vector3.zero;
            StartCoroutine(SpawnPersistentBotRoutine(battle, bot, isRaidMode, center, _runtime.Session.ActiveCell, isBaseDefender: false));
        }

        private IEnumerator SpawnPersistentBotRoutine(
            BattleController battle,
            BotProfile bot,
            bool isRaidMode,
            Vector3 cellWorldCenter,
            GridCoord cell,
            bool isBaseDefender)
        {
            if (battle == null || battle.Location == null || battle.Character == null) yield break;

            string avatarId = PickNativeAvatarId(bot, battle);
            if (string.IsNullOrEmpty(avatarId)) yield break;

            Vector3 pPos = battle.Character.Position;
            float angle = ((bot.BotId.GetHashCode() & 255) / 255f) * Mathf.PI * 2f;
            float radius = isRaidMode ? 14f : (isBaseDefender ? 9f : 10f);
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

            bot.TimesMetPlayer++;

            // Populate real carried loot & weapon into the spawned bot's inventory
            try
            {
                if (!string.IsNullOrEmpty(bot.WeaponId) && battle.Manager.References.InventoryStacks.ContainsKey(bot.WeaponId))
                {
                    IInventoryStack wStack = battle.Manager.References.BuildInventoryStack(
                        bot.WeaponId, new Dictionary<string, object> { ["id"] = bot.WeaponId, ["amount"] = 1 });
                    spawned.Inventories.Add(wStack);
                }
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
            ai.Init(_runtime, battle, ctrl, bot, isRaidMode, cellWorldCenter, cell, isBaseDefender);
            _activeBotControllers.Add(ai);

            string dispRu = isRaidMode ? "РЕЙДЕР"
                : (isBaseDefender ? "ХОЗЯИН БАЗЫ" : BotSimService.GetDispositionLabelRu(bot.Disposition));
            string msg = $"В локации выживший: {bot.DisplayName} (ур. {bot.Level}, {dispRu})";
            _runtime.ShowNativeNotification(
                msg,
                (isRaidMode || isBaseDefender || bot.Disposition >= BotDisposition.Hostile) ? OpenWorldToastKind.Raid : OpenWorldToastKind.Info,
                alsoFollowPopup: true);
            try
            {
                string line;
                NotifyHudType speechType;
                if (isRaidMode) { line = "Эта база теперь моя!"; speechType = NotifyHudType.Bad; }
                else if (isBaseDefender) { line = "Вон с моей базы!"; speechType = NotifyHudType.Bad; }
                else if (bot.Disposition >= BotDisposition.Hostile) { line = "Стой! Отдай лут!"; speechType = NotifyHudType.Bad; }
                else if (bot.Disposition == BotDisposition.Cautious) { line = "Держи дистанцию... [T] обмен"; speechType = NotifyHudType.Neutral; }
                else { line = "Эй, не стреляй! Поторгуем? [T]"; speechType = NotifyHudType.Good; }
                battle.BattleUiController?.Speech(ctrl.CachedTransform, speechType, NotifyHudPriority.Great, line, 2.8f, 2.2f, false);
            }
            catch { }
            Debug.Log($"[OpenWorldBotBridge] Spawned live persistent bot {bot.DisplayName} ({avatarId}) at {desired} hp={bot.CurrentHp:F0}/{bot.MaxHp:F0} disp={bot.Disposition} raid={isRaidMode} def={isBaseDefender}");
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
            int idx = Math.Abs(bot.BotId.GetHashCode());
            string[] preferred;
            if (bot.Archetype == BotArchetype.Raider)
            {
                preferred = bot.GearTier >= 3
                    ? new[] { $"player_bot_hard_{(idx % 5) + 1}", "home_raider_1", "home_raider_2", "bot_new", "bot_gather" }
                    : new[] { "home_raider_1", "home_raider_2", $"player_bot_easy_{(idx % 7) + 1}", "bot_new" };
            }
            else if (bot.Archetype == BotArchetype.BunkerHunter)
            {
                preferred = new[] { $"player_bot_hard_{(idx % 5) + 1}", "home_raider_3", "bot_new", "bot_gather" };
            }
            else if (bot.Disposition == BotDisposition.Friendly)
            {
                preferred = new[] { "friendly_raider", "bot_gather", $"player_bot_easy_{(idx % 7) + 1}", "bot_new" };
            }
            else
            {
                preferred = new[] { $"player_bot_easy_{(idx % 7) + 1}", "bot_gather", "bot_new", "home_raider_1" };
            }

            for (int i = 0; i < preferred.Length; i++)
            {
                if (avatars.ContainsKey(preferred[i])) return preferred[i];
            }
            return null;
        }
    }
}
