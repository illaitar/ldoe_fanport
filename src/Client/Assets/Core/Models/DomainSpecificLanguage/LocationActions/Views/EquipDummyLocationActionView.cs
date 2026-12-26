// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.EquipDummyLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class EquipDummyLocationActionView : LocationActionView<SimpleCharacterLocationAction, SimpleLocationActionViewDescription>
    {
        private GameManager _gameManager;

        // PORTED_RVA: 0x46073d8
        public EquipDummyLocationActionView(GameManager manager, BattleController battleController, SimpleCharacterLocationAction action)
            : base(manager, battleController, action)
        {
            _gameManager = manager;
        }

        // PORTED_RVA: 0x4607458
        protected override void OnActionComplete(ILocationAction action)
        {
            DummyBuilding building = (DummyBuilding)Action.Target;
            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "building", building }
            };
            _gameManager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("equip_dummy", data));
        }
    }
}
