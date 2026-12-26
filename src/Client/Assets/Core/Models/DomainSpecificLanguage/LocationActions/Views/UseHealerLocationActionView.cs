// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseHealerLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseHealerLocationActionView : UseCharacterLocationActionView
    {
        // PORTED_RVA: 0x465f680
        public UseHealerLocationActionView(GameManager manager, BattleController battleController, UseCharacterLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x465f684
        protected override void OnActionComplete(ILocationAction action)
        {
            Manager.ModelView.DialogsModel.OverlayDialogs.Get("healer").Show();
        }
    }
}
