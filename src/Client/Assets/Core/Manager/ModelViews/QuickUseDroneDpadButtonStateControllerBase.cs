// PORTED_CLASS: Assets.Core.Manager.ModelViews.QuickUseDroneDpadButtonStateControllerBase
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Battle.Gui.MainUI.Dpad;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Models.Model.Drone.Description;

namespace Assets.Core.Manager.ModelViews
{
    public abstract class QuickUseDroneDpadButtonStateControllerBase : QuickUseDroneDefaultButtonStateController
    {
        protected readonly QuickButtonContainer _quickButtonContainer;
        private readonly DpadCancellationListener _dpadCancellationListener;
        private readonly IState _defaultState;

        // PORTED_RVA: 0x5846528
        protected QuickUseDroneDpadButtonStateControllerBase(QuickUseDroneActiveButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _quickButtonContainer = (QuickButtonContainer)container;
            _quickButtonContainer.SetDroneDurabilityVisibility(true);
            _dpadCancellationListener = new DpadCancellationListener(battleController);
            _dpadCancellationListener.Activate();
            _dpadCancellationListener.Cancelled += () => _quickButtonContainer.SetDpadControllerVisibility(false);
            _defaultState = context.Player.Character.States["default"];
        }

        // PORTED_RVA: 0x5846990
        protected override void OnUp()
        {
            _quickButtonContainer.SetDpadControllerVisibility(false);
            base.OnUp();
        }

        // PORTED_RVA: 0x58467e0
        protected override void OnPush()
        {
            if (!CheckPush())
            {
                return;
            }

            _quickButtonContainer.SetDpadControllerVisibility(true);
            base.OnPush();
        }

        // PORTED_RVA: 0x58468ec
        protected virtual bool CheckPush()
        {
            return _defaultState.Activated;
        }

        // PORTED_RVA: 0x58469bc
        protected override string GetIconId()
        {
            if (Context.Player.Drone.TryGetInstalledModule(out string moduleId, DroneModuleType.Active))
            {
                return Context.References.WeaponModuleView[moduleId].Icon;
            }

            return base.GetIconId();
        }

        // PORTED_RVA: 0x5846a68
        protected override void OnDispose()
        {
            _quickButtonContainer.SetDpadControllerVisibility(false);
            _quickButtonContainer.SetDroneDurabilityVisibility(false);
            _dpadCancellationListener.Deactivate();
            base.OnDispose();
        }
    }
}
