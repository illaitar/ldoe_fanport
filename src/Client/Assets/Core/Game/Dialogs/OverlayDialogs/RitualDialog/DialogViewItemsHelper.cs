// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.DialogViewItemsHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public static class DialogViewItemsHelper
    {
        // PORTED_RVA: 0x4f371f0
        public static void SetViewForReward(GameManager manager, IEnumerable<SingleRewardInfo> infos, string viewId, IInteractiveDialogItem item)
        {
            item.Dispose();
            foreach (SingleRewardInfo info in infos)
            {
                if (manager.References.InventoryStacks.ContainsKey(info.Id))
                {
                    item.Init(manager, viewId, info.InventoryStack);
                }
                else if (manager.Player.Resources.TryGetValue(info.Id, out IResource _))
                {
                    item.Init(manager, viewId, info);
                }
                else
                {
                    item.Init(manager, "empty", Array.Empty<object>());
                }
            }
        }
    }
}
