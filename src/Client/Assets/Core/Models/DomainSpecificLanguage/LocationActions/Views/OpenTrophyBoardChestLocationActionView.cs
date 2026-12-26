// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OpenTrophyBoardChestLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class OpenTrophyBoardChestLocationActionView : UnlockChestLocationActionView
    {
        // PORTED_RVA: 0x463c030
        public OpenTrophyBoardChestLocationActionView(GameManager manager, BattleController battleController, UnlockLootObjectLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x463c038
        protected override void ShowDialog()
        {
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("trophy_board_id", _structureController.Building.Description.Id);
            dialogParams.Add("inventories", GetInventories());
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("trophy_board_dialog", dialogParams));
            if (!string.IsNullOrEmpty(_structureView.LootSound))
            {
                Manager.SoundManager.PlaySound(_structureView.LootSound);
            }
        }
    }
}
