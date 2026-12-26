// PORTED_CLASS: Assets.Core.Models.Companions.CompanionAnalytics
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionAnalytics
    {
        public const string Category = "new_mercenary";
        public const string EventStripesSource = "event";
        private const string GetCompanionAction = "get_companion";
        private const string TakeCompanionAction = "take_companion";
        private const string AbilityUseAction = "ability_use";
        private const string RestoreEnergyAction = "restore_energy";
        private const string EnergyEndedAction = "energy_ended";
        private const string LeaveCompanionAction = "leave_companion";
        private const string BehaviorSwitchAction = "behavior_switch";
        private const string UpgradeRankAction = "upgrade_rank";
        private const string LevelUpAction = "level_up";
        private const string WindowOpenAction = "window_open";
        private const string StripeGetAction = "companion_stripe_get";
        private const string Sublabel2 = "sublabel_2";
        private const string Sublabel3 = "sublabel_3";
        private const string Value1 = "value_1";
        private const string Value2 = "value_2";
        private const string ItemAnalyticsArgument = "item_analytics";
        private const string SpendSublabelArgument = "reward_count";

        private readonly EntityContext _context;
        private readonly CompanionService _service;

        // PORTED_RVA: 0x608b1d0
        public CompanionAnalytics(EntityContext context, CompanionService service)
        {
            _context = context;
            _service = service;
        }

        // PORTED_RVA: 0x608b214
        public void GetCompanion(string companionId, string source)
        {
            _context.AnalyticsManager?.CustomTrack(true, true, Category, GetCompanionAction, companionId, 1, source ?? string.Empty);
        }

        // PORTED_RVA: 0x608b338
        public void TakeCompanion(string companionId)
        {
            TrackState(TakeCompanionAction, companionId, string.Empty, string.Empty, _service.GetStamina(companionId));
        }

        // PORTED_RVA: 0x608b62c
        public void UseAbility(string companionId, string abilityId, double energyBefore)
        {
            TrackState(AbilityUseAction, companionId, abilityId, GetLocationId(), energyBefore);
        }

        // PORTED_RVA: 0x608b6f0
        public void RestoreEnergy(string companionId, string reason, double energyBefore)
        {
            double current = _service.GetStamina(companionId);
            double restored = Math.Max(0.0, current - energyBefore);
            TrackState(RestoreEnergyAction, companionId, reason, GetLocationId(), energyBefore, restored);
        }

        // PORTED_RVA: 0x608b800
        public void EnergyEnded(string companionId)
        {
            TrackState(EnergyEndedAction, companionId, string.Empty, GetLocationId(), 0.0);
        }

        // PORTED_RVA: 0x608b888
        public void LeaveCompanion(string companionId)
        {
            TrackState(LeaveCompanionAction, companionId, string.Empty, GetLocationId(), _service.GetStamina(companionId));
        }

        // PORTED_RVA: 0x608b928
        public void SwitchBehavior(string companionId, string mode)
        {
            TrackState(BehaviorSwitchAction, companionId, mode, GetLocationId(), _service.GetStamina(companionId));
        }

        // PORTED_RVA: 0x608b9b8
        public void UpgradeRank(string companionId, double energyBefore)
        {
            TrackState(UpgradeRankAction, companionId, string.Empty, GetLocationId(), energyBefore);
        }

        // PORTED_RVA: 0x608ba4c
        public void LevelUp(string companionId, double energyBefore)
        {
            TrackState(LevelUpAction, companionId, string.Empty, GetLocationId(), energyBefore);
        }

        // PORTED_RVA: 0x608bae0
        public void OpenWindow(string windowId)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                [Sublabel2] = GetLocationId()
            };
            Track(WindowOpenAction, windowId, string.Empty, 1, fields);
        }

        // PORTED_RVA: 0x608bbe0
        public void GetStripes(string resourceId, string source, double amount)
        {
            HashSet<string> stripes = _context.References.Analytics?.CompanionStripes;
            if (stripes == null || amount <= 0.0 || !stripes.Contains(resourceId))
            {
                return;
            }
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                [Sublabel2] = GetLocationId()
            };
            Track(StripeGetAction, resourceId, source ?? string.Empty, ToInt(amount), fields);
        }

        // PORTED_RVA: 0x608be00
        public IArguments CreateCoinsSpendArguments(string companionId)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString(ItemAnalyticsArgument, companionId);
            arguments.AddString(SpendSublabelArgument, GetLocationId());
            return arguments;
        }

        // PORTED_RVA: 0x608bec4
        public void SpendEnergy(string companionId, double amount, bool onAbility)
        {
            if (amount > 0.0)
            {
                _context.AnalyticsManager.LocationComplete?.AddCompanionEnergy(companionId, amount, onAbility);
            }
        }

        // PORTED_RVA: 0x608befc
        public static string GetRestoreItemId(IPrice price)
        {
            if (price is IInventoryStacksPrice stacksPrice)
            {
                string first = stacksPrice.Stacks.Select(stack => stack.Key).FirstOrDefault();
                if (first != null)
                {
                    return first;
                }
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x608b404
        private void TrackState(string action, string companionId, string sublabel, string locationId, double energy, double? restored = null)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                [Sublabel2] = locationId,
                [Sublabel3] = _service.GetRank(companionId).ToString(),
                [Value1] = ToInt(energy)
            };
            if (restored.HasValue)
            {
                fields[Value2] = ToInt(restored.Value);
            }
            Track(action, companionId, sublabel, _service.GetLevel(companionId), fields);
        }

        // PORTED_RVA: 0x608b27c
        private void Track(string action, string label, string sublabel, int value, IDictionary<string, object> fields)
        {
            _context.AnalyticsManager?.CustomTrack(true, true, Category, action, label, value, sublabel ?? string.Empty, fields);
        }

        // PORTED_RVA: 0x608b6b0
        private string GetLocationId()
        {
            return _context.Location?.Id ?? string.Empty;
        }

        // PORTED_RVA: 0x608bd4c
        private static int ToInt(double value)
        {
            double rounded = Math.Round(value, 0, MidpointRounding.AwayFromZero);
            return double.IsInfinity(rounded) ? int.MinValue : (int)rounded;
        }
    }
}
