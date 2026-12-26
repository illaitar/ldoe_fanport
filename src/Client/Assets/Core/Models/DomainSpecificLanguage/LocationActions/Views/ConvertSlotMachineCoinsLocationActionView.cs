// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ConvertSlotMachineCoinsLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ConvertSlotMachineCoinsLocationActionView : LocationActionView<ConvertSlotMachineCoinsLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45fa49c
        public ConvertSlotMachineCoinsLocationActionView(GameManager manager, BattleController battleController, ConvertSlotMachineCoinsLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45fa50c
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Action.CoinsDifference > 0)
            {
                string message = LocalizationManager.GetTermTranslation("slot_machine_caps") + string.Format(" +{0}", Action.CoinsDifference);
                BattleController.UiController.FollowNotify(message, NotifyHudType.Neutral);
            }
        }
    }
}
