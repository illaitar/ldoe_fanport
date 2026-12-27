// PORTED_CLASS: Assets.Core.Game.Dialogs.BirthdayWindow.BirthdayDialogRandomSelector
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Extensions;

namespace Assets.Core.Game.Dialogs.BirthdayWindow
{
    public class BirthdayDialogRandomSelector
    {
        private class RandomRewardItem : Description
        {
            public IRequirement Requirement { get; }
            public string PanelRewardId { get; }
            public IAmount Weight { get; }

            // PORTED_RVA: 0x52a51b0
            public RandomRewardItem(IDictionary<string, object> descrNode) : base(null, descrNode)
            {
                Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
                PanelRewardId = descrNode.GetString("panel_reward_id", string.Empty);
                Weight = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("weight", 0));
            }
        }

        private readonly IList<RandomRewardItem> _items;
        private readonly string _randomId;

        // PORTED_RVA: 0x52a0510
        public BirthdayDialogRandomSelector(IDictionary<string, object> descrNode)
        {
            _randomId = descrNode.GetString("random", "birthday_window_click_random");
            IList<IDictionary<string, object>> itemNodes = descrNode.GetNodeList("items");
            _items = new List<RandomRewardItem>(itemNodes.Count);
            foreach (IDictionary<string, object> itemNode in itemNodes)
            {
                _items.Add(new RandomRewardItem(itemNode));
            }
        }

        // PORTED_RVA: 0x52a2a48
        public string CalculateRandomRewardId(IEntity entity, IArguments arguments = default)
        {
            RandomRewardItem fallback = _items.FirstOrDefault(i => i.Requirement.Check(entity, arguments));
            List<RandomRewardItem> validItems = new List<RandomRewardItem>();
            float totalWeight = 0f;
            foreach (RandomRewardItem item in _items)
            {
                if (item.Requirement.Check(entity, arguments))
                {
                    validItems.Add(item);
                    totalWeight += (float)item.Weight.Generate(entity, arguments);
                }
            }

            RandomModels randoms = entity.Context.Player.Get<RandomModels>("randoms");
            float roll = randoms[_randomId].FromRange(0f, 1f);
            float currentWeight = 0f;
            for (int i = 0; i < validItems.Count; i++)
            {
                currentWeight += (float)validItems[i].Weight.Generate(entity, arguments);
                if (i == validItems.Count - 1 || currentWeight / totalWeight >= roll)
                {
                    return validItems[i].PanelRewardId;
                }
            }

            return fallback?.PanelRewardId;
        }
    }
}
