using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using UnityEngine;
using LdoeCharCtrl = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle.ArcDrones
{
    /// <summary>
    /// Injects 2 native ARC drones (1 Flying Scout with LDOE turret fire + 1 Procedural-IK Crab),
    /// spawns the Industrial Concrete Test Compound in Base_01 (home), and grants the player
    /// an original LDOE AK-47 (rifle_ak47) for combat testing.
    /// </summary>
    public static class NativeDroneCoordinator
    {
        private static readonly HashSet<string> StarterLocationIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "home",
            "easy_forest",
            "easy_rocks",
            "normal_forest",
            "normal_rocks"
        };

        private static readonly Dictionary<CharacterModel, NativeDroneArchetype> _droneModels =
            new Dictionary<CharacterModel, NativeDroneArchetype>();
        private static readonly Dictionary<CharacterModel, Vector3> _droneHomePositions =
            new Dictionary<CharacterModel, Vector3>();
        private static readonly List<NativeDroneAgent> _activeAgents = new List<NativeDroneAgent>(4);

        private static BattleController _activeBattle;

        public static IReadOnlyList<NativeDroneAgent> ActiveAgents => _activeAgents;
        public static int TrackedDroneCount => _droneModels.Count;
        public static bool PlayerHasTestAk47
        {
            get
            {
                if (_activeBattle == null || _activeBattle.Character == null) return false;
                IInventoryStack w = _activeBattle.Character.WeaponStack;
                return w != null && string.Equals(w.Id, "rifle_ak47", StringComparison.OrdinalIgnoreCase);
            }
        }

        public static bool HandlesAi(CharacterModel model)
        {
            return model != null && _droneModels.ContainsKey(model);
        }

        public static void AttachToBattle(BattleController battle)
        {
            DetachFromBattle(_activeBattle);
            if (battle == null || battle.Location == null) return;

            string locId = battle.Location.Id ?? string.Empty;
            if (!IsStarterLocation(locId)) return;

            _activeBattle = battle;
            battle.LocationCharactersController.CharacterAdded += HandleCharacterAdded;
            battle.LocationCharactersController.CharacterRemoved += HandleCharacterRemoved;

            if (string.Equals(locId, "home", StringComparison.OrdinalIgnoreCase))
            {
                NativeIndustrialTestArena.SpawnForBattle(battle);
                GrantPlayerTestAk47(battle);
            }

            SelectOrSpawnStarterDrones(battle, locId);
        }

        public static void DetachFromBattle(BattleController battle)
        {
            NativeIndustrialTestArena.Despawn();
            if (_activeBattle != null)
            {
                if (_activeBattle.LocationCharactersController != null)
                {
                    _activeBattle.LocationCharactersController.CharacterAdded -= HandleCharacterAdded;
                    _activeBattle.LocationCharactersController.CharacterRemoved -= HandleCharacterRemoved;
                }
                _activeBattle = null;
            }
            _droneModels.Clear();
            _droneHomePositions.Clear();
            _activeAgents.Clear();
        }

        public static void BroadcastAlert(Vector3 playerPos, NativeDroneAgent sender)
        {
            for (int i = 0; i < _activeAgents.Count; i++)
            {
                NativeDroneAgent other = _activeAgents[i];
                if (other == null || other == sender || other.Model == null || other.Model.IsDead) continue;
                Vector3 d = other.Model.Position - playerPos;
                d.y = 0f;
                if (d.sqrMagnitude <= 32f * 32f)
                    other.OnSquadAlert(playerPos);
            }
        }

        private static void GrantPlayerTestAk47(BattleController battle)
        {
            CharacterModel player = battle?.Character;
            if (player == null || player.IsDead || player.Context == null || player.Context.References == null)
                return;

            try
            {
                bool alreadyHasAk = false;
                if (player.WeaponStack != null && string.Equals(player.WeaponStack.Id, "rifle_ak47", StringComparison.OrdinalIgnoreCase))
                    alreadyHasAk = true;
                if (!alreadyHasAk && player.Inventories != null)
                {
                    foreach (IInventoryStack s in player.Inventories.Stacks)
                    {
                        if (s != null && string.Equals(s.Id, "rifle_ak47", StringComparison.OrdinalIgnoreCase))
                        {
                            alreadyHasAk = true;
                            break;
                        }
                    }
                }
                if (alreadyHasAk) return;

                if (!player.Context.References.InventoryStacks.TryGetValue("rifle_ak47", out InventoryStackDescription akDesc) || akDesc == null)
                    return;

                IInventoryStack akPrimary = FactoryManager.Factory.Build<IInventoryStack>(akDesc.Type, akDesc.Id, akDesc, EmptyRaw.Default);
                if (akPrimary == null) return;

                IInventoryCell weaponCell = player.WeaponCell;
                if (weaponCell != null)
                {
                    if (!weaponCell.IsEmpty())
                    {
                        IInventoryStack prev = weaponCell.Stack;
                        weaponCell.Clear();
                        if (prev != null && player.Inventories != null)
                            player.Inventories.Add(prev);
                    }
                    weaponCell.Add(akPrimary);
                    // Force immediate 3D modular AK-47 visual generation on the player controller if already initialized
                    if (battle.Characters != null && battle.Characters.TryGetValue(player, out LdoeCharCtrl pCtrl) && pCtrl != null)
                        pCtrl.UpdateCurrentWeapon(false, true, true);
                }
                else if (player.Inventories != null)
                {
                    player.Inventories.Add(akPrimary);
                }

                // Also place one spare full-durability AK-47 in backpack for extended combat tests
                if (player.Inventories != null)
                {
                    IInventoryStack akSpare = FactoryManager.Factory.Build<IInventoryStack>(akDesc.Type, akDesc.Id, akDesc, EmptyRaw.Default);
                    if (akSpare != null) player.Inventories.Add(akSpare);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NativeDroneCoordinator] GrantPlayerTestAk47 warning: " + ex.Message);
            }
        }

        private static bool IsStarterLocation(string locId)
        {
            if (string.IsNullOrEmpty(locId)) return false;
            return StarterLocationIds.Contains(locId);
        }

        private static void SelectOrSpawnStarterDrones(BattleController battle, string locId)
        {
            CharacterModel player = battle.Character;
            Vector3 playerPos = player != null ? player.Position : Vector3.zero;

            List<CharacterModel> candidates = new List<CharacterModel>();
            foreach (CharacterModel cm in battle.Location.Characters)
            {
                if (cm == null || cm == player || cm.IsDead) continue;
                if (cm.Attitude != Attitude.Aggressive) continue;
                candidates.Add(cm);
            }

            candidates.Sort((a, b) =>
            {
                float da = (a.Position - playerPos).sqrMagnitude;
                float db = (b.Position - playerPos).sqrMagnitude;
                return da.CompareTo(db);
            });

            bool isHome = string.Equals(locId, "home", StringComparison.OrdinalIgnoreCase);

            Vector3[] fallbackOffsets =
            {
                new Vector3( 5.8f, 0f, -2.0f),
                new Vector3( 3.2f, 0f, -7.2f)
            };

            while (candidates.Count < 2)
            {
                int idx = candidates.Count;
                Vector3 spawnPos = playerPos + fallbackOffsets[idx];
                if (battle.LocationController != null)
                    spawnPos = battle.LocationController.TryPutOnTheGround(spawnPos);
                CharacterModel spawned = battle.Location.Characters.AddAvatar(
                    "weak_zombie",
                    spawnPos,
                    battle.Location,
                    battle.Manager.Player,
                    idx == 0 ? 120f : -60f,
                    string.Empty);
                if (spawned != null)
                {
                    spawned.InitPosition();
                    candidates.Add(spawned);
                }
                else
                {
                    break;
                }
            }

            NativeDroneArchetype[] types = { NativeDroneArchetype.FlyingScout, NativeDroneArchetype.ProceduralCrab };
            for (int i = 0; i < Math.Min(2, candidates.Count); i++)
            {
                CharacterModel cm = candidates[i];
                Vector3 homePos = cm.Position;
                if (isHome)
                {
                    Vector3 desired;
                    if (NativeIndustrialTestArena.Active != null && NativeIndustrialTestArena.Active.IsSpawned)
                    {
                        desired = i == 0
                            ? NativeIndustrialTestArena.Active.ScoutSpawnPoint
                            : NativeIndustrialTestArena.Active.CrabSpawnPoint;
                    }
                    else
                    {
                        Vector3 inward = new Vector3(-20f - playerPos.x, 0f, -20f - playerPos.z);
                        inward = inward.sqrMagnitude > 1f ? inward.normalized : new Vector3(0.7f, 0f, -0.7f).normalized;
                        Vector3 side = new Vector3(-inward.z, 0f, inward.x);
                        Vector3 offset = i == 0
                            ? inward * 7.8f + side * 6.4f
                            : inward * 7.8f - side * 6.4f;
                        desired = playerPos + offset;
                    }

                    if (battle.LocationController != null)
                        desired = battle.LocationController.TryPutOnTheGround(desired);
                    cm.SetPosition(desired, sendEvent: true, strictConfirm: true, adjustYPosition: true);
                    homePos = desired;
                }

                _droneModels[cm] = types[i];
                _droneHomePositions[cm] = homePos;

                if (battle.Characters.TryGetValue(cm, out LdoeCharCtrl existingCtrl) && existingCtrl != null)
                {
                    AttachAgentToController(existingCtrl, types[i], homePos);
                }
            }

            // In the standalone Industrial Test Location, park any leftover Base_01 zombies & wildlife (deer) far outside the compound
            // so ONLY our ARC drones inhabit the industrial facility!
            if (isHome && NativeIndustrialTestArena.Active != null && NativeIndustrialTestArena.Active.IsSpawned)
            {
                int parked = 0;
                foreach (CharacterModel extra in battle.Location.Characters)
                {
                    if (extra == null || extra == player || _droneModels.ContainsKey(extra)) continue;
                    extra.SetPosition(new Vector3(60f + parked * 2f, 0f, 60f), sendEvent: true, strictConfirm: true, adjustYPosition: false);
                    parked++;
                }
            }
        }

        private static void HandleCharacterAdded(LdoeCharCtrl ctrl)
        {
            if (ctrl == null || ctrl.Model == null) return;
            if (_droneModels.TryGetValue(ctrl.Model, out NativeDroneArchetype archetype))
            {
                Vector3 home = _droneHomePositions.TryGetValue(ctrl.Model, out Vector3 h) ? h : ctrl.Model.Position;
                AttachAgentToController(ctrl, archetype, home);
            }
        }

        private static void HandleCharacterRemoved(LdoeCharCtrl ctrl)
        {
            if (ctrl == null) return;
            NativeDroneAgent agent = ctrl.GetComponent<NativeDroneAgent>();
            if (agent != null)
            {
                _activeAgents.Remove(agent);
                UnityEngine.Object.Destroy(agent);
            }
        }

        private static void AttachAgentToController(LdoeCharCtrl ctrl, NativeDroneArchetype archetype, Vector3 homePos)
        {
            if (ctrl == null || _activeBattle == null) return;
            NativeDroneAgent agent = ctrl.GetComponent<NativeDroneAgent>();
            if (agent == null)
                agent = ctrl.gameObject.AddComponent<NativeDroneAgent>();
            agent.Initialize(_activeBattle, ctrl, archetype, homePos);
            if (!_activeAgents.Contains(agent))
                _activeAgents.Add(agent);
        }
    }
}
