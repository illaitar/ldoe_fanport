// PORTED_CLASS: Assets.Core.Manager.ModelViews.AtvTurretButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;
using Client.Manager.ModelViews;
using I2.Loc;

namespace Assets.Core.Manager.ModelViews
{
    internal class AtvTurretButtonStateController : SwitchableTransportModuleButtonStateController<AtvTurretButtonModelState>
    {
        // PORTED_RVA: 0x5835658
        public AtvTurretButtonStateController(AtvTurretButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject character, BattleController battleController)
            : base(state, container, context, character, battleController)
        {
        }

        // PORTED_RVA: 0x58356e0
        protected override void OnInit()
        {
            base.OnInit();
            _container.ButtonText.text = GetButtonText();
        }

        // PORTED_RVA: 0x5835754
        protected string GetButtonText()
        {
            return LocalizationManager.GetTermTranslation(State.ButtonTerm.GetLabel(_character, _character.Context.Arguments));
        }
    }
}
