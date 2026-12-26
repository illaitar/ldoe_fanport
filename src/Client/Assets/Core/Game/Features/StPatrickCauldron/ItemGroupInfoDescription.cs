// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.ItemGroupInfoDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public class ItemGroupInfoDescription : Description
    {
        public string Preview;
        public IDictionary<string, int> Items;

        // PORTED_RVA: 0x485f934
        public ItemGroupInfoDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Preview = descrNode.GetString("group_preview", string.Empty);
            Items = descrNode.GetDictionaryStringInt("items");
        }

        // PORTED_RVA: 0x485fa08
        public ItemGroupInfo GetItemGroupInfo(References references)
        {
            ItemGroupInfo info = new ItemGroupInfo();
            string previewId = string.IsNullOrEmpty(Preview) ? Items.First().Key : Preview;
            info.Preview = previewId;
            InventoryStackView stackView = references.InventoryStackViews[previewId];
            info.SpriteId = stackView.Sprite;
            info.Title = stackView.Name;

            if (Items.Count < 2)
            {
                info.SimplePoints = Items.First().Value;
                return info;
            }

            info.SimplePoints = -1;
            foreach (KeyValuePair<string, int> item in Items)
            {
                FishInventoryStackDescription fishDesc = references.InventoryStacks.Get<FishInventoryStackDescription>(item.Key);
                if (fishDesc.Grade == 0)
                {
                    info.BronzePoints = item.Value;
                }
                else if (fishDesc.Grade == 1)
                {
                    info.SilverPoints = item.Value;
                }
                else if (fishDesc.Grade == 2)
                {
                    info.GoldPoints = item.Value;
                }
            }

            return info;
        }
    }
}
