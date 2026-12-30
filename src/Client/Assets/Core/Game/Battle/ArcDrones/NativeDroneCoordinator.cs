using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using UnityEngine;
using LdoeCharCtrl = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle.ArcDrones
{
    /// <summary>
    /// Injects 2 native ARC drones (1 Flying Scout with flight jitter + 1 Procedural-IK Crab)
    /// into LDOE's real starting locations as normal enemies with full internal drone AI.
    /// Zero save corruption, zero separate scene, zero cluttered VFX.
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

            SelectOrSpawnStarterDrones(battle, locId);
        }

        public static void DetachFromBattle(BattleController battle)
        {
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

        private static bool IsStarterLocation(string locId)
        {
            if (string.IsNullOrEmpty(locId)) return false;
            return StarterLocationIds.Contains(locId);
        }

        private static void SelectOrSpawnStarterDrones(BattleController battle, string locId)
        {
            CharacterModel player = battle.Character;
            Vector3 playerPos = player != null ? player.Position : Vector3.zero;

            // Gather alive aggressive non-player enemies currently in the location
            List<CharacterModel> candidates = new List<CharacterModel>();
            foreach (CharacterModel cm in battle.Location.Characters)
            {
                if (cm == null || cm == player || cm.IsDead) continue;
                if (cm.Attitude != Attitude.Aggressive) continue;
                candidates.Add(cm);
            }

            // Sort by proximity to player so the drones are easy to encounter in starting zones
            candidates.Sort((a, b) =>
            {
                float da = (a.Position - playerPos).sqrMagnitude;
                float db = (b.Position - playerPos).sqrMagnitude;
                return da.CompareTo(db);
            });

            bool isHome = string.Equals(locId, "home", StringComparison.OrdinalIgnoreCase);

            // Ensure at least 2 native enemy CharacterModels exist (spawn weak_zombie if player already cleared them)
            Vector3[] fallbackOffsets =
            {
                new Vector3(-6.2f, 0f, -2.0f),
                new Vector3( 6.8f, 0f, -6.4f)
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

            // Assign Drone 0 = Flying Scout (flight jitter), Drone 1 = Procedural Crab (4-leg IK)
            NativeDroneArchetype[] types = { NativeDroneArchetype.FlyingScout, NativeDroneArchetype.ProceduralCrab };
            for (int i = 0; i < Math.Min(2, candidates.Count); i++)
            {
                CharacterModel cm = candidates[i];
                Vector3 homePos = cm.Position;
                if (isHome)
                {
                    // Keep safe distance (~9.5..12.8m from player) biased toward Base_01 interior so both drones
                    // stay outside spawn aggro, inside CharactersCulling active radius, and off the map border.
                    float distSq = (cm.Position - playerPos).sqrMagnitude;
                    if (distSq < 9.2f * 9.2f || distSq > 12.8f * 12.8f)
                    {
                        Vector3 inward = new Vector3(-20f - playerPos.x, 0f, -20f - playerPos.z);
                        inward = inward.sqrMagnitude > 1f ? inward.normalized : new Vector3(0.7f, 0f, -0.7f).normalized;
                        Vector3 side = new Vector3(-inward.z, 0f, inward.x);
                        Vector3 offset = i == 0
                            ? inward * 7.8f + side * 6.4f
                            : inward * 7.8f - side * 6.4f;
                        Vector3 desired = playerPos + offset;
                        if (battle.LocationController != null)
                            desired = battle.LocationController.TryPutOnTheGround(desired);
                        cm.SetPosition(desired, sendEvent: true, strictConfirm: true, adjustYPosition: true);
                        homePos = desired;
                    }
                }

                _droneModels[cm] = types[i];
                _droneHomePositions[cm] = homePos;

                if (battle.Characters.TryGetValue(cm, out LdoeCharCtrl existingCtrl) && existingCtrl != null)
                {
                    AttachAgentToController(existingCtrl, types[i], homePos);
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
