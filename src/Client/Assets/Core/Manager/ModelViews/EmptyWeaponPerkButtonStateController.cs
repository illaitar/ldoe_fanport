// PORTED_CLASS: Assets.Core.Manager.ModelViews.EmptyWeaponPerkButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class EmptyWeaponPerkButtonStateController : ButtonStateController<EmptyWeaponPerkButtonModelState>
    {
        // PORTED_RVA: 0x583ee88
        public EmptyWeaponPerkButtonStateController(EmptyWeaponPerkButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            Container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x583ef38
        protected override void OnPush()
        {
        }

        // PORTED_RVA: 0x583ef3c
        protected override void OnUp()
        {
        }

        // PORTED_RVA: 0x583ef40
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x583ef44
        protected override void OnDispose()
        {
        }
    }
}
