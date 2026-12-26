// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.FishGroupInfoDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class FishGroupInfoDescription : Description
    {
        public string FishPreview;
        public IDictionary<string, int> Items;

        // PORTED_RVA: 0x5165d38
        public FishGroupInfoDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FishPreview = descrNode.GetString("fish_preview", string.Empty);
            Items = descrNode.GetDictionaryStringInt("items");
        }

        // PORTED_RVA: 0x5165e0c
        public FishGroupInfo GetFishGroupInfo(References references)
        {
            FishGroupInfo info = new FishGroupInfo();
            info.FishPreview = FishPreview;
            InventoryStackView view = references.InventoryStackViews[FishPreview];
            info.SpriteId = view.Sprite;
            info.Title = view.Name;

            foreach (KeyValuePair<string, int> pair in Items)
            {
                FishInventoryStackDescription fishDesc = references.InventoryStacks.Get<FishInventoryStackDescription>(pair.Key);
                int grade = fishDesc.Grade;
                if (grade == 0)
                {
                    info.BronzePoints = pair.Value;
                }
                else if (grade == 1)
                {
                    info.SilverPoints = pair.Value;
                }
                else if (grade == 2)
                {
                    info.GoldPoints = pair.Value;
                }
            }

            return info;
        }
    }
}
