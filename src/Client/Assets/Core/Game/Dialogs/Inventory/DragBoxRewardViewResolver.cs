// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DragBoxRewardViewResolver
using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.StackToResourceConverters;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class DragBoxRewardViewResolver
    {
        private readonly GameManager _manager;
        private readonly DragBoxRewardViewSettings _settings;

        // PORTED_RVA: 0x5037d5c
        public DragBoxRewardViewResolver(GameManager manager, DragBoxRewardViewSettings settings)
        {
            _manager = manager;
            _settings = settings ?? DragBoxRewardViewSettings.Empty;
        }

        // PORTED_RVA: 0x5037df4
        public DragBoxRewardViewData Resolve(IInventoryStack stack)
        {
            if (stack == null)
            {
                return DragBoxRewardViewData.Hidden;
            }
            InventoryStackDescription description = stack.GetDescription();
            return Resolve(stack.Id, description != null ? description.Tags : null);
        }

        // PORTED_RVA: 0x5038058
        public DragBoxRewardViewData Resolve(string stackId)
        {
            if (string.IsNullOrEmpty(stackId) || !_manager.References.InventoryStacks.TryGetValue(stackId, out InventoryStackDescription description))
            {
                return DragBoxRewardViewData.Hidden;
            }
            return Resolve(stackId, description.Tags, description.Reputation);
        }

        // PORTED_RVA: 0x5037f90
        private DragBoxRewardViewData Resolve(string stackId, HashSet<string> tags)
        {
            _manager.References.InventoryStacks.TryGetValue(stackId, out InventoryStackDescription description);
            return Resolve(stackId, tags, description != null ? description.Reputation : null);
        }

        // PORTED_RVA: 0x5038164
        private DragBoxRewardViewData Resolve(string stackId, HashSet<string> tags, IList<InventoryStackReputationDescription> reputationDescriptions)
        {
            bool showGrade = TryGetGradeStateByTags(tags, out int gradeState);
            bool showTimeLimit = tags.Contains("expiring") && !showGrade;
            if (showTimeLimit && _settings.StarState >= 0)
            {
                gradeState = _settings.StarState;
            }
            IStackToResourceExchange exchange = ResolveReputationExchange(stackId, reputationDescriptions);
            if (exchange == null)
            {
                return new DragBoxRewardViewData(false, 0, showGrade, gradeState, showTimeLimit, null, _settings.ReputationState);
            }
            int reputationPoints = (int)Math.Round((float)exchange.StackCost.GetAmount(_manager.Player, 1));
            string reputationIconId = ResolveReputationIconId(exchange);
            return new DragBoxRewardViewData(true, reputationPoints, showGrade, gradeState, showTimeLimit, reputationIconId, _settings.ReputationState);
        }

        // PORTED_RVA: 0x503867c
        private IStackToResourceExchange ResolveReputationExchange(string stackId, IList<InventoryStackReputationDescription> reputationDescriptions)
        {
            if (reputationDescriptions == null || reputationDescriptions.Count == 0)
            {
                return null;
            }
            foreach (InventoryStackReputationDescription reputationDescription in reputationDescriptions)
            {
                if (!reputationDescription.Requirement.Check(_manager.Player))
                {
                    continue;
                }
                if (_manager.References.StackToResourceExchanges.TryGetValue(reputationDescription.Id, out Descriptions<IStackToResourceExchange> exchanges)
                    && exchanges.TryGetValue(stackId, out IStackToResourceExchange exchange))
                {
                    return exchange;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5038b10
        private string ResolveReputationIconId(IStackToResourceExchange exchange)
        {
            if (!string.IsNullOrEmpty(_settings.ReputationIconId))
            {
                return _settings.ReputationIconId;
            }
            string resource = exchange.Resource;
            if (string.IsNullOrEmpty(resource))
            {
                return null;
            }
            if (!_manager.References.ResourceViewDescriptions.TryGetValue(resource, out ResourceViewDescription viewDescription))
            {
                return null;
            }
            return string.IsNullOrEmpty(viewDescription.IconSmall) ? viewDescription.Icon : viewDescription.IconSmall;
        }

        // PORTED_RVA: 0x50384ac
        private static bool TryGetGradeStateByTags(HashSet<string> tags, out int gradeState)
        {
            if (tags == null || tags.Count == 0)
            {
                gradeState = 0;
                return false;
            }
            if (tags.Contains("icon_rank_8") || tags.Contains("icon_rank_7") || tags.Contains("icon_rank_6") || tags.Contains("icon_rank_5"))
            {
                gradeState = 2;
                return true;
            }
            if (tags.Contains("icon_rank_4") || tags.Contains("icon_rank_3"))
            {
                gradeState = 1;
                return true;
            }
            if (tags.Contains("icon_rank_2"))
            {
                gradeState = 0;
                return true;
            }
            gradeState = 0;
            return tags.Contains("icon_rank_1");
        }
    }
}
