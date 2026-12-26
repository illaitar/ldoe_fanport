// PORTED_CLASS: Assets.Core.Game.Features.InfoView.InfoDialogHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Dialogs;
using Client.Manager.ModelViews;

namespace Assets.Core.Game.Features.InfoView
{
    public static class InfoDialogHelper
    {
        // PORTED_RVA: 0x4866124
        public static ValueTuple<bool, IShowDialogIntention> OpenInfoForDialog(string dialogId, GameManager gameManager, string inventoryId = null)
        {
            if (!gameManager.References.Dialogs.TryGetValue(dialogId, out DialogDescription dialogDesc))
            {
                return new ValueTuple<bool, IShowDialogIntention>(false, null);
            }

            return OpenInfoByDescription(gameManager.References.GetInfoDialogDescription(dialogDesc.InfoDialogId), gameManager, inventoryId);
        }

        // PORTED_RVA: 0x486621c
        public static ValueTuple<bool, IShowDialogIntention> OpenInfoByDescription(InfoDialogDescription description, GameManager gameManager, string inventoryId = null)
        {
            if (description == null || !description.IsEnabled)
            {
                return new ValueTuple<bool, IShowDialogIntention>(false, null);
            }

            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "infoDialogDescription", description },
                { "inventories_id", inventoryId }
            };

            return gameManager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(description.TargetDialogId, param));
        }
    }
}
