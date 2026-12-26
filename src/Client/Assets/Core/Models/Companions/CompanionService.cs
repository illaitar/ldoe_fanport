// PORTED_CLASS: Assets.Core.Models.Companions.CompanionService
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionService
    {
        private const double SecondsInHour = 3600d;
        public const string AggressiveMode = "aggressive";
        public const string PassiveMode = "passive";
        public const string DamageStat = "damage";
        public const string CombatMoveSpeedStat = "combat_move_speed";
        public const string MaxStaminaStat = "max_stamina";
        public const string StaminaRegenPerHourStat = "stamina_regen_per_hour";
        public const string StaminaRestoreAmountStat = "stamina_restore_amount";
        public const string SpawnDistanceStat = "spawn_distance";
        public const string HandoverTimeStat = "handover_time";

        private readonly EntityContext _context;
        private readonly CompanionsModel _model;
        private readonly List<ICompanionOccupationSource> _occupationSources = new List<ICompanionOccupationSource>();

        // PORTED_RVA: 0x608db1c
        // PORTED_RVA: 0x6092918
        public event Action<string> Changed;

        // PORTED_RVA: 0x60929c8
        public CompanionsDescription Description { get; }

        // PORTED_RVA: 0x60929d0
        public CompanionSpawner Spawner { get; }

        // PORTED_RVA: 0x60929d8
        public CompanionBrains Brains { get; }

        // PORTED_RVA: 0x60929e0
        public CompanionCommands Commands { get; }

        // PORTED_RVA: 0x60929e8
        public CompanionAnalytics Analytics { get; }

        // PORTED_RVA: 0x60912e4
        public Dictionary<string, CompanionDescription>.ValueCollection All => ((Dictionary<string, CompanionDescription>)Description.Companions).Values;

        // PORTED_RVA: 0x60929f0
        private double Now => _context.Player.TsNow.Now;

        // PORTED_RVA: 0x6092aa4
        public CompanionService(EntityContext context, CompanionsModel model)
        {
            _context = context;
            _model = model;
            Description = context.References.Companions;
            Analytics = new CompanionAnalytics(context, this);
            foreach (CompanionDescription description in Description.All)
            {
                RestoreState(description);
            }
            Spawner = new CompanionSpawner(context, this);
            Brains = new CompanionBrains(context, this, Spawner);
            Commands = new CompanionCommands(this, Spawner, Brains);
        }

        // PORTED_RVA: 0x609041c
        public bool TryGetDescription(string companionId, out CompanionDescription description)
        {
            description = null;
            return !string.IsNullOrEmpty(companionId) && Description.Companions.TryGetValue(companionId, out description);
        }

        // PORTED_RVA: 0x6092ee0
        public bool TryResolveId(string companionId, IEntity entity, out string resolvedId)
        {
            resolvedId = companionId;
            if (!string.IsNullOrEmpty(companionId) || TryGetByAvatar(entity, out resolvedId))
            {
                return true;
            }
            return TryGetFieldCompanion(out resolvedId);
        }

        // PORTED_RVA: 0x6089804
        public bool TryGetFieldCompanion(out string companionId)
        {
            foreach (CompanionDescription description in Description.All)
            {
                if (IsOnField(description.Id))
                {
                    companionId = description.Id;
                    return true;
                }
            }
            companionId = null;
            return false;
        }

        // PORTED_RVA: 0x609301c
        public bool IsOnField(string companionId)
        {
            return IsInParty(companionId) && Spawner.TryGetBody(companionId, out _);
        }

        // PORTED_RVA: 0x608b188
        public bool IsInParty(string companionId)
        {
            return TryGetState(companionId, out _, out CompanionState state) && state.InParty;
        }

        // PORTED_RVA: 0x6093140
        public bool IsUnlocked(string companionId)
        {
            return TryGetState(companionId, out _, out _);
        }

        // PORTED_RVA: 0x6093168
        public bool Unlock(string companionId, string analyticsSource = "")
        {
            if (!TryGetDescription(companionId, out CompanionDescription description))
            {
                return false;
            }
            CompanionState state = new CompanionState(
                1,
                1,
                description.GetStat(MaxStaminaStat, 1),
                Now,
                description.DefaultMode);
            if (!_model.TryAdd(companionId, state))
            {
                return false;
            }
            Commit(companionId);
            Analytics.GetCompanion(companionId, analyticsSource);
            return true;
        }

        // PORTED_RVA: 0x608c194
        public int GetLevel(string companionId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                return 1;
            }
            return Math.Clamp(state.Level, 1, Math.Max(1, description.MaxLevel));
        }

        // PORTED_RVA: 0x608c0c0
        public int GetRank(string companionId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                return 1;
            }
            return Math.Clamp(state.Rank, 1, Math.Max(1, description.MaxRank));
        }

        // PORTED_RVA: 0x60932f4
        public int GetMaxLevel(string companionId)
        {
            return TryGetDescription(companionId, out CompanionDescription description)
                ? description.GetMaxLevel(GetRank(companionId))
                : 1;
        }

        // PORTED_RVA: 0x6093358
        public bool IsAtMaxLevel(string companionId)
        {
            return TryGetState(companionId, out _, out _) && GetLevel(companionId) >= GetMaxLevel(companionId);
        }

        // PORTED_RVA: 0x60933bc
        public CompanionOccupation GetOccupation(string companionId)
        {
            if (!TryGetState(companionId, out _, out CompanionState state))
            {
                return CompanionOccupation.None;
            }
            if (state.InParty)
            {
                return new CompanionOccupation(CompanionOccupationKind.Party, string.Empty);
            }
            foreach (ICompanionOccupationSource source in _occupationSources)
            {
                if (source.TryGetOccupation(companionId, out CompanionOccupation occupation) && occupation.IsBusy)
                {
                    return occupation;
                }
            }
            return CompanionOccupation.None;
        }

        // PORTED_RVA: 0x6093678
        public void AddOccupationSource(ICompanionOccupationSource source)
        {
            if (!_occupationSources.Contains(source))
            {
                _occupationSources.Add(source);
            }
        }

        // PORTED_RVA: 0x609375c
        public void RemoveOccupationSource(ICompanionOccupationSource source)
        {
            _occupationSources.Remove(source);
        }

        // PORTED_RVA: 0x60937b4
        public void OnOccupationChanged(string companionId)
        {
            if (TryGetDescription(companionId, out _))
            {
                Changed?.Invoke(companionId);
            }
        }

        // PORTED_RVA: 0x60912fc
        public string GetMode(string companionId)
        {
            return TryGetState(companionId, out _, out CompanionState state) ? state.Mode : string.Empty;
        }

        // PORTED_RVA: 0x608e724
        public bool IsExhausted(string companionId)
        {
            return TryGetState(companionId, out _, out CompanionState state) && state.Exhausted;
        }

        // PORTED_RVA: 0x60937fc
        public double GetMaxStamina(string companionId)
        {
            return TryGetDescription(companionId, out CompanionDescription description)
                ? description.GetStat(MaxStaminaStat, GetLevel(companionId), GetRank(companionId))
                : 0.0;
        }

        // PORTED_RVA: 0x608b3c8
        public double GetStamina(string companionId)
        {
            return TryGetState(companionId, out CompanionDescription description, out CompanionState state)
                ? GetStamina(description, state)
                : 0.0;
        }

        // PORTED_RVA: 0x60938c0
        public double GetSecondsToFullStamina(string companionId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                return 0.0;
            }
            double regen = GetRegenPerSecond(description, state);
            if (regen <= 0.0)
            {
                return 0.0;
            }
            double missing = Math.Max(0.0, GetMaxStamina(description, state) - GetStamina(description, state));
            return missing / regen;
        }

        // PORTED_RVA: 0x6093ab4
        public double GetMissingStamina(string companionId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                return 0.0;
            }
            return Math.Max(0.0, GetMaxStamina(description, state) - GetStamina(description, state));
        }

        // PORTED_RVA: 0x6093b64
        public double GetSecondsToRegenerate(string companionId, double stamina)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                return 0.0;
            }
            double regen = GetRegenPerSecond(description, state);
            return regen > 0.0 ? stamina / regen : 0.0;
        }

        // PORTED_RVA: 0x609134c
        public bool IsSkillUnlocked(string companionId, string skillId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out _))
            {
                return false;
            }
            return description.Skills.TryGetValue(skillId, out CompanionSkillDescription skill) && GetRank(companionId) >= skill.UnlockRank;
        }

        // PORTED_RVA: 0x6093bb8
        public bool IsSkillNew(string companionId, string skillId)
        {
            return TryGetState(companionId, out _, out CompanionState state) && state.NewSkillIds.Contains(skillId);
        }

        // PORTED_RVA: 0x6093c58
        public void MarkSkillSeen(string companionId, string skillId)
        {
            if (TryGetState(companionId, out _, out CompanionState state) && state.MarkSkillSeen(skillId))
            {
                Commit(companionId);
            }
        }

        // PORTED_RVA: 0x608f4b0
        public string GetPartyWeapon(string companionId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out _))
            {
                return null;
            }
            int rank = GetRank(companionId);
            CompanionSkillDescription bestSkill = null;
            foreach (CompanionSkillDescription skill in description.Skills.Values)
            {
                if (!string.IsNullOrEmpty(skill.Weapon)
                    && skill.UnlockRank <= rank
                    && (bestSkill == null || bestSkill.UnlockRank <= skill.UnlockRank))
                {
                    bestSkill = skill;
                }
            }
            return bestSkill != null && !string.IsNullOrEmpty(bestSkill.Weapon)
                ? bestSkill.Weapon
                : _context.References.Avatars[description.AvatarId].DefaultWeapon.Id;
        }

        // PORTED_RVA: 0x6093cbc
        public string PickAttackWeapon(string companionId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out _))
            {
                return null;
            }
            int rank = GetRank(companionId);
            double roll = UnityEngine.Random.value * 100.0;
            foreach (CompanionSkillDescription skill in description.Skills.Values)
            {
                if (!string.IsNullOrEmpty(skill.SpecialAttackWeapon) && skill.UnlockRank <= rank)
                {
                    roll -= GetLevelStat(companionId, skill.SpecialAttackChanceStat);
                    if (roll < 0.0)
                    {
                        return skill.SpecialAttackWeapon;
                    }
                }
            }
            return GetPartyWeapon(companionId);
        }

        // PORTED_RVA: 0x608ff94
        public double GetLevelStat(string companionId, string statId)
        {
            return TryGetDescription(companionId, out CompanionDescription description)
                ? description.GetStat(statId, GetLevel(companionId), GetRank(companionId))
                : 0.0;
        }

        // PORTED_RVA: 0x60940b8
        public double GetSkillStat(string companionId, string skillId, string statId)
        {
            if (!TryGetDescription(companionId, out CompanionDescription description)
                || !description.Skills.TryGetValue(skillId, out CompanionSkillDescription skill))
            {
                return 0.0;
            }
            int rank = Math.Max(GetRank(companionId), skill.UnlockRank);
            int level = Math.Max(GetLevel(companionId), description.GetFirstLevel(rank));
            return description.GetStat(statId, level, rank);
        }

        // PORTED_RVA: 0x609426c
        public double GetCommandCooldown(string companionId, string commandId)
        {
            return TryGetCommand(companionId, commandId, out CompanionCommandDescription command)
                ? GetLevelStat(companionId, command.CooldownStat)
                : 0.0;
        }

        // PORTED_RVA: 0x608e694
        public float GetCommandRange(string companionId, string commandId)
        {
            return TryGetCommand(companionId, commandId, out CompanionCommandDescription command)
                ? (float)GetLevelStat(companionId, command.RangeStat)
                : 0f;
        }

        // PORTED_RVA: 0x60943c0
        public bool TryGetObjectTarget(string companionId, string commandId, ILocationObject target, out CompanionCommand order)
        {
            order = default;
            LocationModel location = _context.Location;
            if (location == null || !(target is LocationObjectModel model))
            {
                return false;
            }
            if (!TryGetCommand(companionId, commandId, out CompanionCommandDescription command))
            {
                return false;
            }
            if (!command.Targets.Contains(model.Id))
            {
                return false;
            }
            return CompanionCommand.TryOnObject(commandId, location, model, out order);
        }

        // PORTED_RVA: 0x608e6e4
        public string GetCommandProducer(string companionId, string commandId)
        {
            return TryGetCommand(companionId, commandId, out CompanionCommandDescription command)
                ? command.ProducerId ?? string.Empty
                : string.Empty;
        }

        // PORTED_RVA: 0x60944e0
        public float GetBaseDamage(string companionId)
        {
            return (float)GetLevelStat(companionId, DamageStat);
        }

        // PORTED_RVA: 0x6094540
        public double GetCooldownLeft(string companionId, string commandId)
        {
            if (!TryGetState(companionId, out _, out CompanionState state))
            {
                return 0.0;
            }
            if (!state.CooldownEnds.TryGetValue(commandId, out double end))
            {
                return 0.0;
            }
            return Math.Max(0.0, end - Now);
        }

        // PORTED_RVA: 0x609468c
        public CompanionAvailability GetAvailability(string companionId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                return CompanionAvailability.Locked;
            }
            if (GetOccupation(companionId).IsBusy)
            {
                return CompanionAvailability.Busy;
            }
            return GetStamina(description, state) >= CompanionState.MinStamina
                ? CompanionAvailability.Available
                : CompanionAvailability.Resting;
        }

        // PORTED_RVA: 0x6094750
        public bool CanTake(string companionId)
        {
            return GetAvailability(companionId) == CompanionAvailability.Available
                && !IsPartyFull()
                && CanManageAtCamp(companionId);
        }

        // PORTED_RVA: 0x609479c
        public bool IsPartyFull()
        {
            return Description.All.Count(description => IsInParty(description.Id)) >= Description.MaxPartySize;
        }

        // PORTED_RVA: 0x60948e0
        public bool IsAtHome()
        {
            return _context.Player.GlobalMapMovement.InsideHomeLocation;
        }

        // PORTED_RVA: 0x6094868
        public bool CanManageAtCamp(string companionId)
        {
            return IsAtHome()
                || (TryGetLocationCamp(companionId, _context.Location, out _) && GetPendingCampPurchase(companionId) == null);
        }

        // PORTED_RVA: 0x6094910
        public bool TryGetLocationCamp(string companionId, LocationModel location, out LocationObjectModel camp)
        {
            camp = null;
            if (location == null || !TryGetDescription(companionId, out CompanionDescription description))
            {
                return false;
            }
            camp = location.LocationObjects.FirstOrDefault(item => description.Camp.Locations.ContainsKey(item.Description.Id));
            return camp != null;
        }

        // PORTED_RVA: 0x6090c50
        public CompanionLocationCampDescription GetLocationCampDescription(string companionId)
        {
            if (!TryGetLocationCamp(companionId, _context.Location, out LocationObjectModel camp))
            {
                return null;
            }
            return Description.Companions[companionId].Camp.Locations[camp.Description.Id];
        }

        // PORTED_RVA: 0x6094a40
        public IActionDescription GetPendingCampPurchase(string companionId)
        {
            string actionId = GetLocationCampDescription(companionId)?.PurchaseActionId;
            if (string.IsNullOrEmpty(actionId))
            {
                return null;
            }
            IActionDescription action = _context.References.Actions[actionId];
            return !action.Requirement.Check(_context.Player) ? action : null;
        }

        // PORTED_RVA: 0x6094bf0
        public bool CanPurchaseCamp(string companionId)
        {
            IActionDescription action = GetPendingCampPurchase(companionId);
            return action != null && action.Price.Check(_context.Player);
        }

        // PORTED_RVA: 0x6094d4c
        public bool PurchaseCamp(string companionId)
        {
            if (!CanPurchaseCamp(companionId))
            {
                return false;
            }
            GetPendingCampPurchase(companionId).Make(_context.Player);
            return true;
        }

        // PORTED_RVA: 0x6094e3c
        public bool TakeToParty(string companionId)
        {
            if (!CanTake(companionId) || !TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                return false;
            }
            state.JoinParty(GetMaxStamina(description, state), GetRegenPerSecond(description, state), Now);
            Commit(companionId);
            Analytics.TakeCompanion(companionId);
            return true;
        }

        // PORTED_RVA: 0x6094ef8
        public bool CanRelease(string companionId)
        {
            return IsInParty(companionId) && CanManageAtCamp(companionId);
        }

        // PORTED_RVA: 0x6094f34
        public bool Release(string companionId)
        {
            if (!CanRelease(companionId))
            {
                return false;
            }
            LeaveParty(companionId);
            Analytics.LeaveCompanion(companionId);
            return true;
        }

        // PORTED_RVA: 0x6095010
        public void ReleaseByRequirement()
        {
            foreach (CompanionDescription description in Description.All)
            {
                if (IsInParty(description.Id) && description.LeavePartyRequirement.Check(_context.Player))
                {
                    LeaveParty(description.Id);
                    Analytics.LeaveCompanion(description.Id);
                }
            }
        }

        // PORTED_RVA: 0x609524c
        public CompanionUpgrade GetUpgrade(string companionId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out _))
            {
                return CompanionUpgrade.None;
            }
            if (!IsAtMaxLevel(companionId))
            {
                return CompanionUpgrade.Level;
            }
            return GetRank(companionId) < description.MaxRank ? CompanionUpgrade.Rank : CompanionUpgrade.Max;
        }

        // PORTED_RVA: 0x60952d8
        public IPrice GetUpgradePrice(string companionId)
        {
            switch (GetUpgrade(companionId))
            {
                case CompanionUpgrade.Level:
                    return GetNextLevelPrice(companionId);
                case CompanionUpgrade.Rank:
                    return GetNextRankPrice(companionId);
                default:
                    return null;
            }
        }

        // PORTED_RVA: 0x6095458
        public bool CanUpgrade(string companionId)
        {
            return CanLevelUp(companionId) || CanRankUp(companionId);
        }

        // PORTED_RVA: 0x6095334
        public IPrice GetNextLevelPrice(string companionId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state) || IsAtMaxLevel(companionId))
            {
                return null;
            }
            return description.GetLevel(state.Level + 1).Price;
        }

        // PORTED_RVA: 0x6095494
        public bool CanLevelUp(string companionId)
        {
            IPrice price = GetNextLevelPrice(companionId);
            return price != null && price.Check(_context.Player);
        }

        // PORTED_RVA: 0x6095668
        public bool LevelUp(string companionId)
        {
            if (!CanLevelUp(companionId) || !TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                return false;
            }
            GetNextLevelPrice(companionId).Pay(_context.Player);
            double prevMax = GetMaxStamina(description, state);
            state.LevelUp(prevMax, GetRegenPerSecond(description, state), Now);
            double energyBefore = state.Stamina;
            GrantMaxStaminaIncrease(description, state, prevMax);
            Commit(companionId);
            Analytics.LevelUp(companionId, energyBefore);
            return true;
        }

        // PORTED_RVA: 0x60953c0
        public IPrice GetNextRankPrice(string companionId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state) || state.Rank >= description.MaxRank)
            {
                return null;
            }
            return description.GetRank(state.Rank + 1).Price;
        }

        // PORTED_RVA: 0x6095574
        public bool CanRankUp(string companionId)
        {
            IPrice price = GetNextRankPrice(companionId);
            return price != null && IsAtMaxLevel(companionId) && price.Check(_context.Player);
        }

        // PORTED_RVA: 0x60958ec
        public bool RankUp(string companionId)
        {
            if (!CanRankUp(companionId) || !TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                return false;
            }
            GetNextRankPrice(companionId).Pay(_context.Player);
            double prevMax = GetMaxStamina(description, state);
            CompanionRankDescription nextRank = description.GetRank(state.Rank + 1);
            state.RankUp(prevMax, GetRegenPerSecond(description, state), Now, nextRank.SkillIds);
            double energyBefore = state.Stamina;
            GrantMaxStaminaIncrease(description, state, prevMax);
            Commit(companionId);
            Analytics.UpgradeRank(companionId, energyBefore);
            return true;
        }

        // PORTED_RVA: 0x6095ad0
        public bool SetMode(string companionId, string mode)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state)
                || !description.HasMode(mode)
                || state.Mode == mode)
            {
                return false;
            }
            state.SetMode(mode);
            Commit(companionId);
            Analytics.SwitchBehavior(companionId, mode);
            return true;
        }

        // PORTED_RVA: 0x6095b84
        public string GetNextMode(string companionId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state) || description.Modes.Count == 0)
            {
                return string.Empty;
            }
            int nextIndex = 0;
            for (int i = 0; i < description.Modes.Count; i++)
            {
                if (description.Modes[i] == state.Mode)
                {
                    nextIndex = i + 1;
                }
            }
            return description.Modes[nextIndex % description.Modes.Count];
        }

        // PORTED_RVA: 0x6095e68
        public bool CanRestoreStamina(string companionId)
        {
            return TryGetState(companionId, out _, out _) && GetStamina(companionId) < GetMaxStamina(companionId);
        }

        // PORTED_RVA: 0x6095ed4
        public bool CanRestoreWithItem(string companionId)
        {
            if (!TryGetDescription(companionId, out CompanionDescription description) || !CanRestoreStamina(companionId))
            {
                return false;
            }
            return description.StaminaRestorePrice.Check(_context.Player);
        }

        // PORTED_RVA: 0x6095fe4
        public bool RestoreWithItem(string companionId)
        {
            if (!CanRestoreWithItem(companionId) || !TryGetDescription(companionId, out CompanionDescription description))
            {
                return false;
            }
            description.StaminaRestorePrice.Pay(_context.Player);
            double amount = GetLevelStat(companionId, StaminaRestoreAmountStat);
            RestoreStamina(companionId, amount, CompanionAnalytics.GetRestoreItemId(description.StaminaRestorePrice));
            return true;
        }

        // PORTED_RVA: 0x6096238
        public bool TryGetStaminaRestoreAction(string companionId, out ISyncPriceAction action)
        {
            action = null;
            if (!TryGetDescription(companionId, out CompanionDescription description)
                || string.IsNullOrEmpty(description.StaminaRestoreActionId)
                || description.StaminaRestorePrice.Check(_context.Player))
            {
                return false;
            }
            return _context.References.SyncActions.TryGetValue(description.StaminaRestoreActionId, out action);
        }

        // PORTED_RVA: 0x60963ac
        public bool IsRestoreWithActionAvailable(string companionId)
        {
            return TryGetAvailableStaminaRestoreAction(companionId, out _);
        }

        // PORTED_RVA: 0x60965f0
        public bool CanRestoreWithAction(string companionId)
        {
            return TryGetAvailableStaminaRestoreAction(companionId, out ISyncPriceAction action)
                && action.CheckPrice(_context.Player);
        }

        // PORTED_RVA: 0x60966e4
        public bool RestoreWithAction(string companionId, string placeAnalytics, Action executed, Action failed)
        {
            if (!TryGetAvailableStaminaRestoreAction(companionId, out ISyncPriceAction action)
                || !action.CheckPrice(_context.Player))
            {
                return false;
            }
            return action.Make(placeAnalytics, _context.Player, executed, failed, Analytics.CreateCoinsSpendArguments(companionId));
        }

        // PORTED_RVA: 0x60963c4
        private bool TryGetAvailableStaminaRestoreAction(string companionId, out ISyncPriceAction action)
        {
            action = null;
            if (!CanRestoreStamina(companionId) || !_context.Player.ServerCommandModel.IsEmpty)
            {
                return false;
            }
            if (!TryGetStaminaRestoreAction(companionId, out action))
            {
                return false;
            }
            return action.CheckClientPrice(_context.Player) && action.CheckRequirement(_context.Player);
        }

        // PORTED_RVA: 0x6096150
        public void RestoreStamina(string companionId, double amount, string analyticsReason)
        {
            if (amount > 0.0 && TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                double energyBefore = GetStamina(description, state);
                state.RestoreStamina(GetMaxStamina(description, state), GetRegenPerSecond(description, state), amount, Now);
                Commit(companionId);
                Analytics.RestoreEnergy(companionId, analyticsReason, energyBefore);
            }
        }

        // PORTED_RVA: 0x609689c
        public void SpendStamina(string companionId, string costStat)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                return;
            }
            double cost = description.GetStat(costStat, state.Level, state.Rank);
            if (TrySpendStamina(companionId, state, cost, out double spent))
            {
                Analytics.SpendEnergy(companionId, spent, false);
                Commit(companionId);
            }
        }

        // PORTED_RVA: 0x6096a24
        public void Exhaust(string companionId)
        {
            if (TryGetState(companionId, out _, out CompanionState state) && state.InParty && !state.Exhausted)
            {
                state.Exhaust();
                Analytics.EnergyEnded(companionId);
                Commit(companionId);
            }
        }

        // PORTED_RVA: 0x6091f44
        public CompanionCommandResult CheckCommandRules(string companionId, string commandId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                return CompanionCommandResult.UnknownCommand;
            }
            if (!description.Commands.TryGetValue(commandId, out CompanionCommandDescription command))
            {
                return CompanionCommandResult.UnknownCommand;
            }
            if (!state.InParty)
            {
                return CompanionCommandResult.NotInParty;
            }
            if (!string.IsNullOrEmpty(command.SkillId) && !IsSkillUnlocked(companionId, command.SkillId))
            {
                return CompanionCommandResult.SkillLocked;
            }
            if (state.Exhausted)
            {
                return CompanionCommandResult.Exhausted;
            }
            if (GetCooldownLeft(companionId, commandId) > 0.0)
            {
                return CompanionCommandResult.Cooldown;
            }
            return HasStaminaFor(description, state, command)
                ? CompanionCommandResult.Accepted
                : CompanionCommandResult.NotEnoughStamina;
        }

        // PORTED_RVA: 0x6096b28
        public bool HasStaminaForCommand(string companionId, string commandId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                return false;
            }
            return description.Commands.TryGetValue(commandId, out CompanionCommandDescription command)
                && !state.Exhausted
                && HasStaminaFor(description, state, command);
        }

        // PORTED_RVA: 0x6092404
        public void PayForCommand(string companionId, string commandId)
        {
            if (!TryGetState(companionId, out CompanionDescription description, out CompanionState state)
                || !description.Commands.TryGetValue(commandId, out CompanionCommandDescription command))
            {
                return;
            }
            double cooldown = description.GetStat(command.CooldownStat, state.Level, state.Rank);
            if (cooldown > 0.0)
            {
                state.StartCooldown(commandId, Now + cooldown);
            }
            bool isAbility = commandId == description.AbilityCommand;
            if (isAbility)
            {
                string abilityLabel = string.IsNullOrEmpty(command.SkillId) ? commandId : command.SkillId;
                Analytics.UseAbility(companionId, abilityLabel, state.Stamina);
            }
            double cost = description.GetStat(command.CostStat, state.Level, state.Rank);
            if (TrySpendStamina(companionId, state, cost, out double spent) && isAbility)
            {
                Analytics.SpendEnergy(companionId, spent, true);
            }
            Commit(companionId);
        }

        // PORTED_RVA: 0x6096c48
        public void ResetCooldown(string companionId, string commandId)
        {
            if (TryGetState(companionId, out _, out CompanionState state) && state.ResetCooldown(commandId))
            {
                Commit(companionId);
            }
        }

        // PORTED_RVA: 0x6094f80
        private void LeaveParty(string companionId)
        {
            if (TryGetState(companionId, out CompanionDescription description, out CompanionState state))
            {
                state.Release(GetMaxStamina(description, state), GetRegenPerSecond(description, state), Now);
                Commit(companionId);
            }
        }

        // PORTED_RVA: 0x6092d9c
        private void RestoreState(CompanionDescription description)
        {
            if (!_model.TryGet(description.Id, out CompanionState state))
            {
                return;
            }
            if (!description.HasMode(state.Mode))
            {
                state.SetMode(description.DefaultMode);
            }
            state.RemoveNewSkillsWhere(skillId => !description.Skills.TryGetValue(skillId, out CompanionSkillDescription skill) || skill.UnlockRank > state.Rank);
        }

        // PORTED_RVA: 0x609306c
        private bool TryGetState(string companionId, out CompanionDescription description, out CompanionState state)
        {
            state = null;
            if (!TryGetDescription(companionId, out description))
            {
                return false;
            }
            if (!_model.TryGet(companionId, out state))
            {
                return false;
            }
            if (state.InParty)
            {
                state.MaterializeStamina(GetMaxStamina(description, state), GetRegenPerSecond(description, state), Now);
            }
            return true;
        }

        // PORTED_RVA: 0x6092f58
        private bool TryGetByAvatar(IEntity entity, out string companionId)
        {
            companionId = null;
            if (!(entity is CharacterModel character) || character.AvatarDescription == null)
            {
                return false;
            }
            if (!Description.TryGetByAvatar(character.AvatarDescription.Id, out CompanionDescription description))
            {
                return false;
            }
            companionId = description.Id;
            return true;
        }

        // PORTED_RVA: 0x60942b8
        private bool TryGetCommand(string companionId, string commandId, out CompanionCommandDescription command)
        {
            command = null;
            return TryGetDescription(companionId, out CompanionDescription description)
                && description.Commands.TryGetValue(commandId, out command);
        }

        // PORTED_RVA: 0x6093854
        private double GetStamina(CompanionDescription description, CompanionState state)
        {
            return state.GetStamina(GetMaxStamina(description, state), GetRegenPerSecond(description, state), Now);
        }

        // PORTED_RVA: 0x609581c
        private void GrantMaxStaminaIncrease(CompanionDescription description, CompanionState state, double previousMaxStamina)
        {
            double newMax = GetMaxStamina(description, state);
            double delta = Math.Max(0.0, newMax - previousMaxStamina);
            state.RestoreStamina(newMax, GetRegenPerSecond(description, state), delta, Now);
        }

        // PORTED_RVA: 0x6093a34
        private static double GetMaxStamina(CompanionDescription description, CompanionState state)
        {
            return description.TryGetStat(MaxStaminaStat, state.Level, state.Rank, out double value) ? value : 0.0;
        }

        // PORTED_RVA: 0x60939a4
        private static double GetRegenPerSecond(CompanionDescription description, CompanionState state)
        {
            return description.GetStat(StaminaRegenPerHourStat, state.Level, state.Rank) / SecondsInHour;
        }

        // PORTED_RVA: 0x6096aa8
        private static bool HasStaminaFor(CompanionDescription description, CompanionState state, CompanionCommandDescription command)
        {
            return state.Stamina >= description.GetStat(command.CostStat, state.Level, state.Rank);
        }

        // PORTED_RVA: 0x6096974
        private bool TrySpendStamina(string companionId, CompanionState state, double amount, out double spent)
        {
            spent = 0.0;
            if (amount <= 0.0 || !state.InParty || state.Exhausted)
            {
                return false;
            }
            double before = state.Stamina;
            state.SpendStamina(amount);
            spent = before - state.Stamina;
            if (state.Exhausted)
            {
                Analytics.EnergyEnded(companionId);
            }
            return true;
        }

        // PORTED_RVA: 0x60932a0
        private void Commit(string companionId)
        {
            _model.MarkChanged();
            Changed?.Invoke(companionId);
        }
    }
}
