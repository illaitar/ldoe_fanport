using System;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.ResourceObjects;
using Client.Core.OpenWorld;
using UnityEngine;
using UnityEngine.AI;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.OpenWorld
{
    public enum BotTacticalState
    {
        PatrolOrLoot = 0,
        EngageRanged = 1,
        EngageMelee = 2,
        TakeCoverAndHeal = 3,
        BreachWall = 4,
        FleeToBorder = 5
    }

    public sealed class BotTacticalAiController : MonoBehaviour
    {
        public BotProfile Profile { get; private set; }
        public BotTacticalState State { get; private set; }
        public bool IsRaidMode { get; private set; }

        private OpenWorldRuntime _runtime;
        private BattleController _battle;
        private CharacterController _botCtrl;
        private CharacterModel _botModel;
        private NavMeshAgent _agent;
        private float _nextDecisionTime;
        private float _healFinishTime;
        private float _lastHealTime = -30f;
        private float _strafeSign = 1f;
        private float _nextStrafeFlip;
        private float _lastTrapTick;
        private bool _fledOrDead;
        private Vector3 _coverPoint;
        private GridDirection _fleeDir;
        private Vector3 _cellCenter;
        private GridCoord _botCell;

        public void Init(OpenWorldRuntime runtime, BattleController battle, CharacterController botCtrl, BotProfile profile, bool isRaidMode, Vector3 cellWorldCenter = default, GridCoord botCell = default)
        {
            _runtime = runtime;
            _battle = battle;
            _botCtrl = botCtrl;
            _botModel = botCtrl != null ? botCtrl.Model : null;
            _agent = botCtrl != null ? botCtrl.GetComponent<NavMeshAgent>() : null;
            Profile = profile;
            IsRaidMode = isRaidMode;
            _cellCenter = cellWorldCenter;
            _botCell = botCell.IsValid ? botCell : (runtime?.Session != null ? runtime.Session.ActiveCell : default);
            State = isRaidMode ? BotTacticalState.BreachWall : BotTacticalState.PatrolOrLoot;
            _strafeSign = (profile.BotId.GetHashCode() & 1) == 0 ? 1f : -1f;
        }

        private void Update()
        {
            if (_fledOrDead || _runtime?.Session == null || _battle == null || _botModel == null || _battle.Character == null)
            {
                return;
            }

            float hp = GetHp();
            float maxHp = Mathf.Max(1f, Profile.MaxHp);
            Profile.CurrentHp = hp;

            // Handle bot death
            if (_botModel.IsDead || hp <= 0f)
            {
                _fledOrDead = true;
                BotSimService.OnBotKilledByPlayer(_runtime.Session.Meta, Profile.BotId);
                _runtime.Session.EmitNotification($"Повержен выживший: {Profile.DisplayName} (ур. {Profile.Level}) — заберите лут!");
                _runtime.Session.SaveMeta();
                return;
            }

            // Apply spike & turret defensive damage during live raids!
            if (IsRaidMode && Time.time - _lastTrapTick >= 1.0f)
            {
                _lastTrapTick = Time.time;
                ApplyDefenseDamageFromPlayerBuildings();
            }

            if (Time.time < _nextDecisionTime) return;
            _nextDecisionTime = Time.time + 0.25f;

            Vector3 botPos = _botModel.Position;
            Vector3 playerPos = _battle.Character.Position;
            float distToPlayer = Vector3.Distance(botPos, playerPos);
            float hpRatio = hp / maxHp;

            // 1. Tactical Flee (< 25% HP and out of bandages, or critically low <= 20% HP)
            if (hpRatio <= 0.20f || (hpRatio < 0.25f && Profile.BandagesCount <= 0))
            {
                if (State != BotTacticalState.FleeToBorder)
                {
                    State = BotTacticalState.FleeToBorder;
                    _fleeDir = PickNearestPassableBorderDir(botPos);
                    SpeakNative("Отступаю!", NotifyHudType.Bad);
                    Debug.Log($"[OpenWorldBotAI] {Profile.DisplayName} fleeing to {_fleeDir} at {hp:F0}/{maxHp:F0} HP");
                }
                ExecuteFleeToBorder(botPos);
                return;
            }

            // 2. Take Cover & Heal (25%..55% HP with bandages available)
            if (State == BotTacticalState.TakeCoverAndHeal)
            {
                ExecuteCoverAndHeal(botPos, maxHp);
                return;
            }
            if (hpRatio < 0.55f && Profile.BandagesCount > 0 && Time.time - _lastHealTime >= 8.0f && distToPlayer < 22f)
            {
                State = BotTacticalState.TakeCoverAndHeal;
                _coverPoint = FindCoverPoint(botPos, playerPos);
                _healFinishTime = Time.time + 2.2f;
                MoveAgentTo(_coverPoint, 5.2f);
                SpeakNative("Перевязываюсь!", NotifyHudType.Neutral);
                Debug.Log($"[OpenWorldBotAI] {Profile.DisplayName} taking cover to heal ({hp:F0}/{maxHp:F0} HP, bandages={Profile.BandagesCount})");
                return;
            }

            // 3. Raid Wall-Breach behavior when player is far or bot is storming base
            if (IsRaidMode && distToPlayer > 14f)
            {
                State = BotTacticalState.BreachWall;
                ExecuteBreachWall(botPos);
                return;
            }

            // 4. Smart Combat (Ranged Kiting vs Melee Flanking)
            if (distToPlayer <= 18f)
            {
                bool isRanged = IsRangedWeapon(Profile.WeaponId);
                if (isRanged)
                {
                    State = BotTacticalState.EngageRanged;
                    ExecuteRangedKite(botPos, playerPos, distToPlayer);
                }
                else
                {
                    State = BotTacticalState.EngageMelee;
                    ExecuteMeleeFlank(botPos, playerPos, distToPlayer);
                }
                return;
            }

            // 5. Out of combat: patrol / loot containers in wild cell
            State = BotTacticalState.PatrolOrLoot;
            ExecutePatrol(botPos);
        }

        private void SpeakNative(string line, NotifyHudType hudType)
        {
            try
            {
                if (_battle?.BattleUiController != null && _botCtrl != null)
                {
                    _battle.BattleUiController.Speech(_botCtrl.CachedTransform, hudType, NotifyHudPriority.Great, line, 2.5f, 2.2f, false);
                }
            }
            catch { }
        }

        private void ExecuteRangedKite(Vector3 botPos, Vector3 playerPos, float dist)
        {
            if (Time.time >= _nextStrafeFlip)
            {
                _strafeSign = -_strafeSign;
                _nextStrafeFlip = Time.time + 2.4f;
            }

            Vector3 toPlayer = (playerPos - botPos);
            toPlayer.y = 0f;
            Vector3 fwd = toPlayer.sqrMagnitude > 0.01f ? toPlayer.normalized : Vector3.forward;
            Vector3 right = new Vector3(-fwd.z, 0f, fwd.x) * _strafeSign;

            Vector3 desired;
            if (dist < 5.5f)
            {
                // Back off while strafing to keep ranged advantage
                desired = botPos - fwd * 4.0f + right * 2.5f;
            }
            else if (dist > 10.5f)
            {
                desired = botPos + fwd * 3.0f + right * 2.0f;
            }
            else
            {
                desired = botPos + right * 3.5f;
            }

            MoveAgentTo(desired, 4.4f);
            FaceTarget(fwd);
        }

        private void ExecuteMeleeFlank(Vector3 botPos, Vector3 playerPos, float dist)
        {
            Vector3 toPlayer = playerPos - botPos;
            toPlayer.y = 0f;
            Vector3 fwd = toPlayer.sqrMagnitude > 0.01f ? toPlayer.normalized : Vector3.forward;
            Vector3 flank = Quaternion.Euler(0f, 30f * _strafeSign, 0f) * fwd;

            Vector3 target = dist > 2.2f ? (playerPos - flank * 1.4f) : playerPos;
            MoveAgentTo(target, 4.8f);
            FaceTarget(fwd);
        }

        private void ExecuteCoverAndHeal(Vector3 botPos, float maxHp)
        {
            if (Vector3.Distance(botPos, _coverPoint) > 1.8f && Time.time < _healFinishTime - 0.6f)
            {
                MoveAgentTo(_coverPoint, 5.2f);
                return;
            }

            if (Time.time >= _healFinishTime)
            {
                Profile.BandagesCount = Math.Max(0, Profile.BandagesCount - 1);
                float healed = Mathf.Min(maxHp, GetHp() + 35f);
                SetHp(healed);
                Profile.CurrentHp = healed;
                _lastHealTime = Time.time;
                State = IsRangedWeapon(Profile.WeaponId) ? BotTacticalState.EngageRanged : BotTacticalState.EngageMelee;
                Debug.Log($"[OpenWorldBotAI] {Profile.DisplayName} healed to {healed:F0}/{maxHp:F0} HP");
            }
        }

        private void ExecuteBreachWall(Vector3 botPos)
        {
            if (_battle.Location?.BuilderModel?.Furnitures != null)
            {
                foreach (IFurnitureBuilding f in _battle.Location.BuilderModel.Furnitures.Values)
                {
                    if (f.Id != null && (f.Id.Contains("chest") || f.Id.Contains("box")))
                    {
                        MoveAgentTo(_battle.Location.GetWorldPosition(f), 4.6f);
                        return;
                    }
                }
            }
            MoveAgentTo(_cellCenter, 4.4f);
        }

        private void ExecuteFleeToBorder(Vector3 botPos)
        {
            LocationDescription desc = _battle.Location.Description;
            float halfX = desc.MaxBorderX > 1f ? desc.MaxBorderX - 1.5f : 36f;
            float halfZ = desc.MaxBorderZ > 1f ? desc.MaxBorderZ - 1.5f : 36f;
            float maxX = _cellCenter.x + halfX;
            float minX = _cellCenter.x - halfX;
            float maxZ = _cellCenter.z + halfZ;
            float minZ = _cellCenter.z - halfZ;

            Vector3 edgeTarget = botPos;
            switch (_fleeDir)
            {
                case GridDirection.East: edgeTarget = new Vector3(maxX, 0f, Mathf.Clamp(botPos.z, minZ, maxZ)); break;
                case GridDirection.West: edgeTarget = new Vector3(minX, 0f, Mathf.Clamp(botPos.z, minZ, maxZ)); break;
                case GridDirection.North: edgeTarget = new Vector3(Mathf.Clamp(botPos.x, minX, maxX), 0f, maxZ); break;
                case GridDirection.South: edgeTarget = new Vector3(Mathf.Clamp(botPos.x, minX, maxX), 0f, minZ); break;
            }

            MoveAgentTo(edgeTarget, 5.8f);
            if (Vector3.Distance(botPos, edgeTarget) <= 3.5f)
            {
                _fledOrDead = true;
                BotSimService.OnBotFledToNeighbor(_runtime.Session.World, _runtime.Session.Meta, Profile.BotId, _fleeDir);
                _runtime.Session.EmitNotification($"Выживший {Profile.DisplayName} сбежал в соседнюю ячейку (сохранив лут)!");
                _runtime.Session.SaveMeta();
                _battle.CharacterLeaveLocation(_botModel);
            }
        }

        private void ExecutePatrol(Vector3 botPos)
        {
            // Wander softly within this bot's cell
            if (_agent != null && _agent.enabled && !_agent.pathPending && _agent.remainingDistance < 1.5f)
            {
                float ang = (Time.time * 0.7f + Profile.BotId.GetHashCode()) % (Mathf.PI * 2f);
                Vector3 wp = botPos + new Vector3(Mathf.Cos(ang) * 7f, 0f, Mathf.Sin(ang) * 7f);
                wp.x = Mathf.Clamp(wp.x, _cellCenter.x - 28f, _cellCenter.x + 28f);
                wp.z = Mathf.Clamp(wp.z, _cellCenter.z - 28f, _cellCenter.z + 28f);
                MoveAgentTo(wp, 3.2f);
            }
        }

        private void ApplyDefenseDamageFromPlayerBuildings()
        {
            if (_battle.Location?.BuilderModel?.Furnitures == null) return;
            Vector3 botPos = _botModel.Position;
            float dmg = 0f;
            foreach (IFurnitureBuilding f in _battle.Location.BuilderModel.Furnitures.Values)
            {
                string fid = f.Id ?? string.Empty;
                float d = Vector3.Distance(botPos, _battle.Location.GetWorldPosition(f));
                if (fid.Contains("spike") && d <= 2.4f) dmg += 12f;
                else if (fid.Contains("turret") && d <= 12.0f) dmg += 18f;
            }
            if (dmg > 0f)
            {
                SetHp(Mathf.Max(0f, GetHp() - dmg));
            }
        }

        private Vector3 FindCoverPoint(Vector3 botPos, Vector3 playerPos)
        {
            Vector3 away = (botPos - playerPos);
            away.y = 0f;
            Vector3 dir = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.back;
            Vector3 fallback = botPos + dir * 7.5f;

            if (_battle.Location?.ResourceObjects != null)
            {
                float bestScore = float.MaxValue;
                foreach (ResourceObjectModel ro in _battle.Location.ResourceObjects)
                {
                    if (ro.Amount <= 0) continue;
                    float dBot = Vector3.Distance(botPos, ro.Position);
                    if (dBot < 2f || dBot > 14f) continue;
                    float dPlayer = Vector3.Distance(playerPos, ro.Position);
                    if (dPlayer <= Vector3.Distance(playerPos, botPos)) continue;
                    if (dBot < bestScore)
                    {
                        bestScore = dBot;
                        fallback = ro.Position + dir * 1.6f;
                    }
                }
            }
            return fallback;
        }

        private GridDirection PickNearestPassableBorderDir(Vector3 pos)
        {
            GridDirection best = GridDirection.South;
            float bestDist = float.MaxValue;
            TravelCapabilities caps = new TravelCapabilities { HasChopper = true };
            LocationDescription desc = _battle.Location.Description;
            float halfX = desc.MaxBorderX > 1f ? desc.MaxBorderX : 38f;
            float halfZ = desc.MaxBorderZ > 1f ? desc.MaxBorderZ : 38f;
            GridCoord origin = _botCell.IsValid ? _botCell : _runtime.Session.ActiveCell;
            (GridDirection dir, float d)[] edges =
            {
                (GridDirection.East,  Mathf.Abs((_cellCenter.x + halfX) - pos.x)),
                (GridDirection.West,  Mathf.Abs(pos.x - (_cellCenter.x - halfX))),
                (GridDirection.North, Mathf.Abs((_cellCenter.z + halfZ) - pos.z)),
                (GridDirection.South, Mathf.Abs(pos.z - (_cellCenter.z - halfZ)))
            };
            foreach (var e in edges)
            {
                GridCoord nb = origin.Step(e.dir);
                if (e.d < bestDist && GridPathfinder.CanEnterCell(_runtime.Session.World, _runtime.Session.Meta, nb, caps, out _))
                {
                    bestDist = e.d;
                    best = e.dir;
                }
            }
            return best;
        }

        private void MoveAgentTo(Vector3 target, float speed)
        {
            if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                _agent.speed = speed;
                if (NavMesh.SamplePosition(target, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                {
                    _agent.SetDestination(hit.position);
                }
            }
        }

        private void FaceTarget(Vector3 fwd)
        {
            if (fwd.sqrMagnitude > 0.001f)
            {
                Quaternion look = Quaternion.LookRotation(fwd);
                _botModel.SetRotation(look.eulerAngles, false);
            }
        }

        private float GetHp()
        {
            try { return (float)_botModel.Stats["health"].GetAmount(); }
            catch { return Profile.CurrentHp; }
        }

        private void SetHp(float value)
        {
            try { _botModel.Stats["health"].SetAmount(value); }
            catch { }
        }

        private static bool IsRangedWeapon(string weaponId)
        {
            if (string.IsNullOrEmpty(weaponId)) return false;
            return weaponId == "glock" || weaponId == "shotgun" || weaponId == "m16" || weaponId == "ak47";
        }
    }
}
