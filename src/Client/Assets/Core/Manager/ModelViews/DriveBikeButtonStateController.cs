// PORTED_CLASS: Assets.Core.Manager.ModelViews.DriveBikeButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class DriveBikeButtonStateController : UseButtonStateControllerBase<ButtonModelState>
    {
        // PORTED_RVA: 0x583e3d0
        public DriveBikeButtonStateController(ButtonModelState state, UseContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
        }

        // PORTED_RVA: 0x583e458
        protected override bool GetAvailable(ILocationObject newitem)
        {
            return _characterModel.States["drive"].Activated;
        }

        // PORTED_RVA: 0x583e598
        protected override Sprite GetIcon(ILocationObject locationObject)
        {
            var icon = Context.References.LocationObjectsViews["motorcycle"].GetUseIcon(Context, locationObject);
            return _battleController.Manager.LoadManager.GetSprite(icon);
        }
    }
}
