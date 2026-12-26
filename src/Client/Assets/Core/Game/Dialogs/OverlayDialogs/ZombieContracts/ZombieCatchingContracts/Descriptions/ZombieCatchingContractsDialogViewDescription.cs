// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts.Descriptions.ZombieCatchingContractsDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts.Descriptions
{
    public class ZombieCatchingContractsDialogViewDescription
    {
        private readonly List<(int, string)> _reputations = new List<(int, string)>();

        // PORTED_RVA: 0x4f26e94
        public string ResourceId { get; }

        // PORTED_RVA: 0x4f26e9c
        public string PriceActionId { get; }

        // PORTED_RVA: 0x4f26ea4
        public string CountResourceId { get; }

        // PORTED_RVA: 0x4f26eac
        public string BattlePathPointsCaption { get; }

        // PORTED_RVA: 0x4f26eb4
        public string BattlePathPointsDescription { get; }

        // PORTED_RVA: 0x4f26ebc
        public string ReputationPointsCaption { get; }

        // PORTED_RVA: 0x4f26ec4
        public string ReputationPointsDescription { get; }

        // PORTED_RVA: 0x4f249c0
        public ZombieCatchingContractsDialogViewDescription(IDictionary<string, object> descrNode)
        {
            ResourceId = descrNode.GetString("resource_id", string.Empty);
            PriceActionId = descrNode.GetString("price_action_id", string.Empty);
            CountResourceId = descrNode.GetString("count_resource_id", string.Empty);
            BattlePathPointsCaption = descrNode.GetString("battle_path_points_caption", string.Empty);
            BattlePathPointsDescription = descrNode.GetString("battle_path_points_description", string.Empty);
            ReputationPointsCaption = descrNode.GetString("reputation_points_caption", string.Empty);
            ReputationPointsDescription = descrNode.GetString("reputation_points_description", string.Empty);
            foreach (object item in descrNode.GetObjectList("reputations"))
            {
                IList<object> pair = (IList<object>)item;
                _reputations.Add((Convert.ToInt32(pair[0]), pair[1].ToString()));
            }
        }

        // PORTED_RVA: 0x4f205b4
        public ZombieContractsReputation GetReputation(int value)
        {
            int lastValue = _reputations.Last().Item1;
            if (value >= lastValue)
            {
                (int prevValue, string prevLabel) = _reputations[_reputations.Count - 2];
                return new ZombieContractsReputation
                {
                    LastMax = prevValue,
                    CurrentMax = lastValue,
                    Complete = true,
                    ReputationLabel = prevLabel,
                };
            }

            for (int i = 1; i < _reputations.Count; i++)
            {
                (int minValue, string label) = _reputations[i - 1];
                int maxValue = _reputations[i].Item1;
                if (value <= maxValue)
                {
                    return new ZombieContractsReputation
                    {
                        LastMax = minValue,
                        CurrentMax = maxValue,
                        Complete = false,
                        ReputationLabel = label,
                    };
                }
            }

            return default;
        }
    }
}
