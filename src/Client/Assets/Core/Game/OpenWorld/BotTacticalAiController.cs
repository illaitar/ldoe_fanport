using System;
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Location;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.ResourceObjects;
using Client.Core.OpenWorld;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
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
        FleeToBorder = 5,
        TakeCoverAndReload = 6,
        FightZombie = 7,
        IdleFriendly = 8
    }

    public sealed class BotTacticalAiController : MonoBehaviour
    {
        public BotProfile Profile { get; private set; }
        public BotTacticalState State { get; private set; }
        public bool IsRaidMode { get; private set; }
        public bool IsBaseDefender { get; private set; }

        private OpenWorldRuntime _runtime;
        private BattleController _battle;
        private CharacterController _botCtrl;
        private CharacterModel _botModel;
        private NavMeshAgent _agent;
        private float _nextDecisionTime;
        private float _healFinishTime;
        private float _lastHealTime = -30f;
        private float _reloadFinishTime;
        private float _lastAttackTime = -5f;
        private float _lastGrenadeTime = -30f;
        private float _lastObservedHp = -1f;
        private float _strafeSign = 1f;
        private float _nextStrafeFlip;
        private float _lastTrapTick;
        private float _gatherFinishTime;
        private float _lastBarterPromptTime = -30f;
        private float _lastCautiousWarnTime = -30f;
        private int _shotsInMag = 8;
        private bool _provokedByPlayer;
        private bool _fledOrDead;
        private bool _usingMeleeFallback;
        private Vector3 _coverPoint;
        private GridDirection _fleeDir;
        private Vector3 _cellCenter;
        private GridCoord _botCell;
        private ResourceObjectModel _gatherTarget;

        // Pending telegraphed grenade state
        private bool _grenadeActive;
        private Vector3 _grenadeLandingPos;
        private float _grenadeExplodeTime;
        private GameObject _grenadeTelegraphGo;
        private Material _grenadeTelegraphMat;

        public void Init(
            OpenWorldRuntime runtime,
            BattleController battle,
            CharacterController botCtrl,
            BotProfile profile,
            bool isRaidMode,
            Vector3 cellWorldCenter = default,
            GridCoord botCell = default,
            bool isBaseDefender = false)
        {
            _runtime = runtime;
            _battle = battle;
            _botCtrl = botCtrl;
            _botModel = botCtrl != null ? botCtrl.Model : null;
            _agent = botCtrl != null ? botCtrl.GetComponent<NavMeshAgent>() : null;
            Profile = profile;
            IsRaidMode = isRaidMode;
            IsBaseDefender = isBaseDefender;
            _cellCenter = cellWorldCenter;
            _botCell = botCell.IsValid ? botCell : (runtime?.Session != null ? runtime.Session.ActiveCell : default);
            State = isRaidMode ? BotTacticalState.BreachWall : BotTacticalState.PatrolOrLoot;
            _strafeSign = (profile.BotId.GetHashCode() & 1) == 0 ? 1f : -1f;
            _shotsInMag = GetMagSize(profile.WeaponId);
            _lastObservedHp = GetHp();
            _usingMeleeFallback = !IsRangedWeapon(profile.WeaponId) || profile.AmmoCount <= 0;
        }

        private void OnDestroy()
        {
            CleanupGrenadeTelegraph();
        }

        private void Update()
        {
            if (_fledOrDead || _runtime?.Session == null || _battle == null || _botModel == null || _battle.Character == null)
            {
                return;
            }

            UpdatePendingGrenade();

            float hp = GetHp();
            float maxHp = Mathf.Max(1f, Profile.MaxHp);
            Profile.CurrentHp = hp;

            if (_botModel.IsDead || hp <= 0f)
            {
                _fledOrDead = true;
                CleanupGrenadeTelegraph();
                BotSimService.OnBotKilledByPlayer(_runtime.Session.Meta, Profile.BotId);
                _runtime.Session.EmitNotification($"Повержен выживший: {Profile.DisplayName} (ур. {Profile.Level}) — заберите лут!");
                _runtime.Session.SaveMeta();
                return;
            }

            Vector3 botPos = _botModel.Position;
            Vector3 playerPos = _battle.Character.Position;
            float distToPlayer = Vector3.Distance(botPos, playerPos);

            // Detect player provocation if HP dropped while player is nearby
            if (_lastObservedHp > 0f && hp < _lastObservedHp - 0.5f && distToPlayer <= 17f && !IsHostileToPlayer())
            {
                CharacterModel nearbyZombie = FindNearestHostileZombie(botPos, 3.2f);
                if (nearbyZombie == null)
                {
                    _provokedByPlayer = true;
                    BotSimService.AdjustBotReputation(_runtime.Session.Meta, Profile.BotId, -30);
                    SpeakNative("Ты сам напросился!", NotifyHudType.Bad);
                    _runtime.Session.SaveMeta();
                }
            }
            _lastObservedHp = hp;

            // Live [T] field barter when non-hostile bot is close to player
            if (!IsHostileToPlayer() && distToPlayer <= 4.6f)
            {
                HandleFieldBarterInput();
            }

            if (IsRaidMode && Time.time - _lastTrapTick >= 1.0f)
            {
                _lastTrapTick = Time.time;
                ApplyDefenseDamageFromPlayerBuildings();
            }

            if (Time.time < _nextDecisionTime) return;
            _nextDecisionTime = Time.time + 0.25f;

            float hpRatio = hp / maxHp;

            // 1. Tactical Flee (< 20% HP, or < 25% HP with no healing left)
            if (hpRatio <= 0.20f || (hpRatio < 0.25f && Profile.BandagesCount <= 0 && Profile.MedkitsCount <= 0))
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

            // 2. Take Cover & Heal (medkit or bandage)
            if (State == BotTacticalState.TakeCoverAndHeal)
            {
                ExecuteCoverAndHeal(botPos, maxHp);
                return;
            }
            bool hasHeal = Profile.MedkitsCount > 0 || Profile.BandagesCount > 0;
            if (hpRatio < 0.55f && hasHeal && Time.time - _lastHealTime >= 7.0f && distToPlayer < 24f)
            {
                State = BotTacticalState.TakeCoverAndHeal;
                _coverPoint = FindCoverPoint(botPos, playerPos);
                _healFinishTime = Time.time + 2.0f;
                MoveAgentTo(_coverPoint, 5.2f);
                SpeakNative(Profile.MedkitsCount > 0 && hpRatio < 0.35f ? "Аптечка!" : "Перевязываюсь!", NotifyHudType.Neutral);
                Debug.Log($"[OpenWorldBotAI] {Profile.DisplayName} taking cover to heal ({hp:F0}/{maxHp:F0} HP, kits={Profile.MedkitsCount}, bandages={Profile.BandagesCount})");
                return;
            }

            // 3. Reload in cover when magazine empty and reserve ammo exists
            if (State == BotTacticalState.TakeCoverAndReload)
            {
                ExecuteCoverAndReload(botPos);
                return;
            }

            // 4. Live Zombie Combat (all bots fight zombies; Friendly/Neutral bots prioritize protecting player!)
            float zombieScanRange = IsHostileToPlayer() ? 5.5f : 14.0f;
            CharacterModel nearestZombie = FindNearestHostileZombie(botPos, zombieScanRange);
            if (nearestZombie != null)
            {
                State = BotTacticalState.FightZombie;
                EngageTarget(botPos, nearestZombie, isZombie: true);
                return;
            }

            // 5. Raid Wall-Breach when storming player base
            if (IsRaidMode && distToPlayer > 14f)
            {
                State = BotTacticalState.BreachWall;
                ExecuteBreachWall(botPos);
                return;
            }

            // 6. Disposition-aware Player Interaction
            bool hostile = IsHostileToPlayer();
            if (!hostile && Profile.Disposition == BotDisposition.Cautious && distToPlayer <= 8.0f)
            {
                if (distToPlayer <= 3.2f)
                {
                    _provokedByPlayer = true;
                    BotSimService.AdjustBotReputation(_runtime.Session.Meta, Profile.BotId, -15);
                    SpeakNative("Я же предупреждал!", NotifyHudType.Bad);
                    hostile = true;
                }
                else
                {
                    State = BotTacticalState.IdleFriendly;
                    Vector3 away = (botPos - playerPos);
                    away.y = 0f;
                    Vector3 dir = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.back;
                    MoveAgentTo(botPos + dir * 2.2f, 3.4f);
                    FaceTarget(-dir);
                    if (Time.time - _lastCautiousWarnTime > 8.0f)
                    {
                        _lastCautiousWarnTime = Time.time;
                        SpeakNative("Держи дистанцию... [T] обмен", NotifyHudType.Neutral);
                    }
                    return;
                }
            }

            if (hostile && distToPlayer <= 18f)
            {
                // Telegraphed grenade throw for Tier 3+ tactical bots
                if (!_grenadeActive
                    && Profile.GrenadesCount > 0
                    && distToPlayer >= 4.8f
                    && distToPlayer <= 11.5f
                    && Time.time - _lastGrenadeTime >= 18.0f)
                {
                    LaunchTelegraphedGrenade(playerPos);
                }

                EngageTarget(botPos, _battle.Character, isZombie: false);
                return;
            }

            if (!hostile && distToPlayer <= 5.0f)
            {
                State = BotTacticalState.IdleFriendly;
                FaceTarget(playerPos - botPos);
                if (Time.time - _lastBarterPromptTime > 12.0f)
                {
                    _lastBarterPromptTime = Time.time;
                    TryGetBarterOffer(out string needLabel, out _, out string giveLabel, out _);
                    SpeakNative($"[T] Обмен: {needLabel} -> {giveLabel}", NotifyHudType.Good);
                }
                return;
            }

            // 7. Out of combat: live resource gathering & container looting
            State = BotTacticalState.PatrolOrLoot;
            ExecutePatrolOrGather(botPos);
        }

        public bool IsHostileToPlayer()
        {
            if (IsRaidMode || _provokedByPlayer) return true;
            if (IsBaseDefender && Profile.Disposition != BotDisposition.Friendly) return true;
            return Profile.Disposition >= BotDisposition.Hostile;
        }

        private void EngageTarget(Vector3 botPos, CharacterModel target, bool isZombie)
        {
            Vector3 targetPos = target.Position;
            float dist = Vector3.Distance(botPos, targetPos);

            bool canShoot = IsRangedWeapon(Profile.WeaponId) && Profile.AmmoCount > 0;
            if (canShoot && _shotsInMag <= 0)
            {
                State = BotTacticalState.TakeCoverAndReload;
                _coverPoint = FindCoverPoint(botPos, targetPos);
                _reloadFinishTime = Time.time + 2.1f;
                MoveAgentTo(_coverPoint, 4.9f);
                SpeakNative("Перезарядка!", NotifyHudType.Neutral);
                return;
            }

            // Dynamic weapon switch: fall back to melee if out of ammo or enemy forces point-blank brawl
            bool useMelee = !canShoot || (dist < 2.3f && Profile.AmmoCount <= 3);
            if (useMelee && !_usingMeleeFallback && IsRangedWeapon(Profile.WeaponId))
            {
                _usingMeleeFallback = true;
                SpeakNative("В рукопашную!", NotifyHudType.Bad);
            }
            else if (!useMelee && _usingMeleeFallback)
            {
                _usingMeleeFallback = false;
            }

            if (!useMelee)
            {
                if (!isZombie) State = BotTacticalState.EngageRanged;
                ExecuteRangedKite(botPos, targetPos, dist);
                if (dist <= 11.5f && Time.time - _lastAttackTime >= GetRangedCooldown(Profile.WeaponId))
                {
                    _lastAttackTime = Time.time;
                    Profile.AmmoCount = Math.Max(0, Profile.AmmoCount - 1);
                    _shotsInMag = Math.Max(0, _shotsInMag - 1);
                    int dmg = GetWeaponDamage(Profile.WeaponId, isZombie);
                    DealDamageToTarget(target, dmg, isZombie);
                }
            }
            else
            {
                if (!isZombie) State = BotTacticalState.EngageMelee;
                ExecuteMeleeFlank(botPos, targetPos, dist);
                if (dist <= 2.4f && Time.time - _lastAttackTime >= 1.15f)
                {
                    _lastAttackTime = Time.time;
                    string meleeId = !string.IsNullOrEmpty(Profile.SecondaryWeaponId) ? Profile.SecondaryWeaponId : Profile.WeaponId;
                    int dmg = GetWeaponDamage(meleeId, isZombie);
                    DealDamageToTarget(target, dmg, isZombie);
                }
            }
        }

        private void DealDamageToTarget(CharacterModel target, int dmg, bool isZombie)
        {
            if (target == null || target.IsDead || dmg <= 0) return;
            try
            {
                bool wasAlive = !target.IsDead;
                target.StraightHit(dmg, HitSource.None);
                if (isZombie && wasAlive && target.IsDead && _battle?.Character != null)
                {
                    float distToPlayer = Vector3.Distance(target.Position, _battle.Character.Position);
                    if (distToPlayer <= 8.0f && !IsHostileToPlayer())
                    {
                        BotSimService.AdjustBotReputation(_runtime.Session.Meta, Profile.BotId, +5);
                        SpeakNative("Прикрыл! Держись.", NotifyHudType.Good);
                        _runtime.Session.SaveMeta();
                    }
                }
            }
            catch { }
        }

        private void LaunchTelegraphedGrenade(Vector3 targetPos)
        {
            Profile.GrenadesCount = Math.Max(0, Profile.GrenadesCount - 1);
            _lastGrenadeTime = Time.time;
            _grenadeActive = true;
            _grenadeLandingPos = targetPos;
            _grenadeExplodeTime = Time.time + 2.2f;
            SpeakNative("Лови гранату!", NotifyHudType.Bad);
            _runtime.ShowNativeNotification($"{Profile.DisplayName} бросил гранату — отбегайте!", OpenWorldToastKind.Raid);

            try
            {
                CleanupGrenadeTelegraph();
                _grenadeTelegraphGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                _grenadeTelegraphGo.name = "OWBotGrenadeTelegraph";
                Collider col = _grenadeTelegraphGo.GetComponent<Collider>();
                if (col != null) Destroy(col);
                _grenadeTelegraphGo.transform.position = new Vector3(targetPos.x, targetPos.y + 0.08f, targetPos.z);
                _grenadeTelegraphGo.transform.localScale = new Vector3(6.4f, 0.03f, 6.4f);
                Shader sh = Shader.Find("Sprites/Default") ?? Shader.Find("Hidden/Internal-Colored");
                if (sh != null)
                {
                    _grenadeTelegraphMat = new Material(sh);
                    _grenadeTelegraphMat.color = new Color(0.95f, 0.18f, 0.12f, 0.42f);
                    Renderer r = _grenadeTelegraphGo.GetComponent<Renderer>();
                    if (r != null) r.sharedMaterial = _grenadeTelegraphMat;
                }
            }
            catch { }
        }

        private void UpdatePendingGrenade()
        {
            if (!_grenadeActive) return;

            if (_grenadeTelegraphMat != null)
            {
                float pulse = 0.28f + 0.30f * Mathf.Abs(Mathf.Sin(Time.time * 10f));
                _grenadeTelegraphMat.color = new Color(0.98f, 0.18f, 0.10f, pulse);
            }

            if (Time.time < _grenadeExplodeTime) return;

            _grenadeActive = false;
            Vector3 blastPos = _grenadeLandingPos;
            CleanupGrenadeTelegraph();

            try { _runtime.Manager?.SoundManager?.PlaySound("sounds_explosion"); } catch { }

            if (_battle?.Character != null && !_battle.Character.IsDead)
            {
                float d = Vector3.Distance(_battle.Character.Position, blastPos);
                if (d <= 3.2f)
                {
                    int dmg = Mathf.RoundToInt(Mathf.Lerp(38f, 16f, d / 3.2f));
                    _battle.Character.StraightHit(dmg, HitSource.None);
                }
            }

            if (_battle?.Location?.Characters != null)
            {
                foreach (CharacterModel c in _battle.Location.Characters)
                {
                    if (c == null || c == _battle.Character || c == _botModel || c.IsDead) continue;
                    if (Vector3.Distance(c.Position, blastPos) <= 3.4f)
                    {
                        c.StraightHit(45, HitSource.None);
                    }
                }
            }
        }

        private void CleanupGrenadeTelegraph()
        {
            if (_grenadeTelegraphGo != null)
            {
                Destroy(_grenadeTelegraphGo);
                _grenadeTelegraphGo = null;
            }
            if (_grenadeTelegraphMat != null)
            {
                Destroy(_grenadeTelegraphMat);
                _grenadeTelegraphMat = null;
            }
        }

        private void HandleFieldBarterInput()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null || !kb.tKey.wasPressedThisFrame) return;
            bool anyDialog = _runtime.Manager?.ModelView?.DialogsModel != null
                && _runtime.Manager.ModelView.DialogsModel.IsAnyDialogOpened;
            if (anyDialog) return;

            ExecuteFieldBarter();
        }

        public bool ExecuteFieldBarter()
        {
            if (_runtime?.Session == null || _battle?.Character == null || IsHostileToPlayer()) return false;

            if (_runtime.Session.Meta.WorldTimeSec - Profile.LastBarterTimeSec < 1800.0)
            {
                SpeakNative("Недавно менялись, зайди позже.", NotifyHudType.Neutral);
                return false;
            }

            TryGetBarterOffer(out string needLabel, out BotItemStack need, out string giveLabel, out BotItemStack offer);
            var playerInvs = _battle.Character.Inventories;
            if (playerInvs == null || !playerInvs.CheckStackAmount(need.ItemId, need.Amount))
            {
                SpeakNative($"Мне нужно: {needLabel}!", NotifyHudType.Neutral);
                _runtime.ShowNativeNotification($"Для обмена с {Profile.DisplayName} нужно: {needLabel} -> получите {giveLabel}", OpenWorldToastKind.Info);
                return false;
            }

            if (!_battle.Manager.References.InventoryStacks.ContainsKey(offer.ItemId))
            {
                return false;
            }

            IInventoryStack rewardStack = _battle.Manager.References.BuildInventoryStack(
                offer.ItemId, new Dictionary<string, object> { ["id"] = offer.ItemId, ["amount"] = offer.Amount });
            if (rewardStack == null || !playerInvs.CanPlace(rewardStack))
            {
                _runtime.ShowNativeNotification("Нет места в рюкзаке для обмена!", OpenWorldToastKind.Barrier);
                return false;
            }

            playerInvs.RemoveStackAmount(need.ItemId, need.Amount);
            playerInvs.Add(rewardStack);
            RaidResolver.AddOrMergeStack(Profile.CarriedLoot, need.ItemId, need.Amount);
            BotSimService.RecordBotBarter(_runtime.Session.Meta, Profile.BotId);
            _runtime.Session.SaveMeta();

            try { _runtime.Manager?.SoundManager?.PlaySound("sounds_interface_main_click"); } catch { }
            SpeakNative("Отличная сделка, удачи!", NotifyHudType.Good);
            _runtime.ShowNativeNotification(
                $"Обмен с {Profile.DisplayName}: -{needLabel}, +{giveLabel} (репутация: {Profile.ReputationWithPlayer:+0;-0;0})",
                OpenWorldToastKind.Discovery,
                alsoFollowPopup: true);
            return true;
        }

        private void TryGetBarterOffer(out string needLabel, out BotItemStack need, out string giveLabel, out BotItemStack offer)
        {
            if (Profile.Archetype == BotArchetype.Builder)
            {
                need = new BotItemStack("wood", 5);
                needLabel = "5× бревно";
                offer = new BotItemStack("screws", 4);
                giveLabel = "4× болты";
            }
            else if (Profile.Archetype == BotArchetype.BunkerHunter)
            {
                need = new BotItemStack("bandage", 2);
                needLabel = "2× бинт";
                offer = Profile.GearTier >= 3 ? new BotItemStack("engine_parts", 1) : new BotItemStack("wire", 4);
                giveLabel = Profile.GearTier >= 3 ? "1× деталь двигателя" : "4× провода";
            }
            else
            {
                need = new BotItemStack("stone", 5);
                needLabel = "5× известняк";
                offer = Profile.GearTier >= 2 ? new BotItemStack("aid_kit", 1) : new BotItemStack("duct_tape", 3);
                giveLabel = Profile.GearTier >= 2 ? "1× аптечка" : "3× изолента";
            }
        }

        private CharacterModel FindNearestHostileZombie(Vector3 botPos, float maxDist)
        {
            if (_battle?.Location?.Characters == null) return null;
            CharacterModel best = null;
            float bestD = maxDist;
            foreach (CharacterModel c in _battle.Location.Characters)
            {
                if (c == null || c == _battle.Character || c == _botModel || c.IsDead) continue;
                if (c.Attitude != Attitude.Aggressive) continue;
                if (IsOtherPersistentBot(c)) continue;
                float d = Vector3.Distance(botPos, c.Position);
                if (d < bestD)
                {
                    bestD = d;
                    best = c;
                }
            }
            return best;
        }

        private bool IsOtherPersistentBot(CharacterModel ch)
        {
            if (_runtime?.ActiveBotBridge == null || ch == null) return false;
            var list = _runtime.ActiveBotBridge.ActiveBotControllers;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null && list[i]._botModel == ch) return true;
            }
            return false;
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

        private void ExecuteRangedKite(Vector3 botPos, Vector3 targetPos, float dist)
        {
            if (Time.time >= _nextStrafeFlip)
            {
                _strafeSign = -_strafeSign;
                _nextStrafeFlip = Time.time + 2.4f;
            }

            Vector3 toTarget = targetPos - botPos;
            toTarget.y = 0f;
            Vector3 fwd = toTarget.sqrMagnitude > 0.01f ? toTarget.normalized : Vector3.forward;
            Vector3 right = new Vector3(-fwd.z, 0f, fwd.x) * _strafeSign;

            Vector3 desired;
            if (dist < 5.5f)
            {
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

        private void ExecuteMeleeFlank(Vector3 botPos, Vector3 targetPos, float dist)
        {
            Vector3 toTarget = targetPos - botPos;
            toTarget.y = 0f;
            Vector3 fwd = toTarget.sqrMagnitude > 0.01f ? toTarget.normalized : Vector3.forward;
            Vector3 flank = Quaternion.Euler(0f, 30f * _strafeSign, 0f) * fwd;

            Vector3 target = dist > 2.2f ? (targetPos - flank * 1.4f) : targetPos;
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
                float healAmt;
                if (Profile.MedkitsCount > 0 && GetHp() / maxHp < 0.40f)
                {
                    Profile.MedkitsCount = Math.Max(0, Profile.MedkitsCount - 1);
                    healAmt = 75f;
                }
                else
                {
                    Profile.BandagesCount = Math.Max(0, Profile.BandagesCount - 1);
                    healAmt = 35f;
                }
                float healed = Mathf.Min(maxHp, GetHp() + healAmt);
                SetHp(healed);
                Profile.CurrentHp = healed;
                _lastObservedHp = healed;
                _lastHealTime = Time.time;
                State = IsHostileToPlayer()
                    ? (IsRangedWeapon(Profile.WeaponId) && Profile.AmmoCount > 0 ? BotTacticalState.EngageRanged : BotTacticalState.EngageMelee)
                    : BotTacticalState.PatrolOrLoot;
                Debug.Log($"[OpenWorldBotAI] {Profile.DisplayName} healed to {healed:F0}/{maxHp:F0} HP");
            }
        }

        private void ExecuteCoverAndReload(Vector3 botPos)
        {
            if (Vector3.Distance(botPos, _coverPoint) > 1.8f && Time.time < _reloadFinishTime - 0.5f)
            {
                MoveAgentTo(_coverPoint, 4.9f);
                return;
            }

            if (Time.time >= _reloadFinishTime)
            {
                _shotsInMag = Math.Min(Profile.AmmoCount, GetMagSize(Profile.WeaponId));
                State = BotTacticalState.EngageRanged;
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
                CleanupGrenadeTelegraph();
                Profile.CurrentHp = GetHp();
                BotSimService.OnBotFledToNeighbor(_runtime.Session.World, _runtime.Session.Meta, Profile.BotId, _fleeDir);
                _runtime.Session.EmitNotification($"Выживший {Profile.DisplayName} сбежал в соседнюю ячейку (сохранив лут)!");
                _runtime.Session.SaveMeta();
                _battle.Location?.Actions?.ForceDisposeActionsByOwnerTarget(_botModel);
                _battle.CharacterLeaveLocation(_botModel);
            }
        }

        private void ExecutePatrolOrGather(Vector3 botPos)
        {
            if (_gatherTarget == null || _gatherTarget.Amount <= 0)
            {
                _gatherTarget = FindNearestResourceNode(botPos);
                _gatherFinishTime = 0f;
            }

            if (_gatherTarget != null && _gatherTarget.Amount > 0)
            {
                float d = Vector3.Distance(botPos, _gatherTarget.Position);
                if (d > 2.4f)
                {
                    MoveAgentTo(_gatherTarget.Position, 3.4f);
                    return;
                }

                FaceTarget(_gatherTarget.Position - botPos);
                if (_gatherFinishTime <= 0f)
                {
                    _gatherFinishTime = Time.time + 2.6f;
                    return;
                }
                if (Time.time >= _gatherFinishTime)
                {
                    string rid = _gatherTarget.Id ?? string.Empty;
                    string itemId = rid.Contains("stone") || rid.Contains("limestone") ? "stone"
                        : (rid.Contains("iron") ? "resource_ore_1"
                            : (rid.Contains("oak") ? "resource_wood_2" : "wood"));
                    RaidResolver.AddOrMergeStack(Profile.CarriedLoot, itemId, 3);
                    _gatherTarget.Amount = Math.Max(0, _gatherTarget.Amount - 1);
                    _gatherTarget = null;
                    _gatherFinishTime = 0f;
                }
                return;
            }

            if (_agent != null && _agent.enabled && !_agent.pathPending && _agent.remainingDistance < 1.5f)
            {
                float ang = (Time.time * 0.7f + Profile.BotId.GetHashCode()) % (Mathf.PI * 2f);
                Vector3 wp = botPos + new Vector3(Mathf.Cos(ang) * 7f, 0f, Mathf.Sin(ang) * 7f);
                wp.x = Mathf.Clamp(wp.x, _cellCenter.x - 28f, _cellCenter.x + 28f);
                wp.z = Mathf.Clamp(wp.z, _cellCenter.z - 28f, _cellCenter.z + 28f);
                MoveAgentTo(wp, 3.2f);
            }
        }

        private ResourceObjectModel FindNearestResourceNode(Vector3 botPos)
        {
            if (_battle?.Location?.ResourceObjects == null) return null;
            ResourceObjectModel best = null;
            float bestD = 20f;
            foreach (ResourceObjectModel ro in _battle.Location.ResourceObjects)
            {
                if (ro == null || ro.Amount <= 0) continue;
                float d = Vector3.Distance(botPos, ro.Position);
                if (d < bestD)
                {
                    bestD = d;
                    best = ro;
                }
            }
            return best;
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

        private Vector3 FindCoverPoint(Vector3 botPos, Vector3 threatPos)
        {
            Vector3 away = botPos - threatPos;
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
                    float dThreat = Vector3.Distance(threatPos, ro.Position);
                    if (dThreat <= Vector3.Distance(threatPos, botPos)) continue;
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
            TravelCapabilities caps = new TravelCapabilities { HasChopper = Profile.HasChopper, HasBoat = Profile.HasBoat, HasAtv = Profile.HasAtv };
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
            fwd.y = 0f;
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

        public static bool IsRangedWeapon(string weaponId)
        {
            if (string.IsNullOrEmpty(weaponId)) return false;
            return weaponId == "glock" || weaponId == "shotgun" || weaponId == "rifle_m16"
                || weaponId == "rifle_ak47" || weaponId == "rifle_svd" || weaponId == "vss_vintorez"
                || weaponId == "deagle" || weaponId == "m16" || weaponId == "ak47";
        }

        private static int GetMagSize(string weaponId)
        {
            switch (weaponId)
            {
                case "shotgun": return 5;
                case "rifle_svd": return 6;
                case "rifle_m16":
                case "rifle_ak47": return 10;
                default: return 8;
            }
        }

        private static float GetRangedCooldown(string weaponId)
        {
            switch (weaponId)
            {
                case "shotgun": return 1.45f;
                case "rifle_svd": return 1.65f;
                case "rifle_ak47":
                case "rifle_m16": return 0.95f;
                default: return 1.15f;
            }
        }

        private static int GetWeaponDamage(string weaponId, bool vsZombie)
        {
            int baseDmg;
            switch (weaponId)
            {
                case "rifle_ak47": baseDmg = 14; break;
                case "rifle_svd": baseDmg = 20; break;
                case "rifle_m16": baseDmg = 12; break;
                case "shotgun": baseDmg = 18; break;
                case "glock": baseDmg = 9; break;
                case "sawblade": baseDmg = 14; break;
                case "machete": baseDmg = 11; break;
                case "lead_pipe": baseDmg = 9; break;
                default: baseDmg = 7; break;
            }
            return vsZombie ? (baseDmg + 6) : baseDmg;
        }
    }
}
