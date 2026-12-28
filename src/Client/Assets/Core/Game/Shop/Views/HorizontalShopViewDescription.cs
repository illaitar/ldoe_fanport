// PORTED_CLASS: Assets.Core.Game.Shop.Views.HorizontalShopViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Preinitialized;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Shop.Views
{
    public class HorizontalShopViewDescription : ShopViewDescription
    {
        // PORTED_RVA: 0x488c4d4
        public HorizontalShopViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x488cd4c
        public override IPreinitializedDialogController CreateShopDialogController(GameManager manager, RectTransform canvasTransform)
        {
            return new HorizontalShopDialogController(manager, _dialogId, canvasTransform);
        }
    }
}
