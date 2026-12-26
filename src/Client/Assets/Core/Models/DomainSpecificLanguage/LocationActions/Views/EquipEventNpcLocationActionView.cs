// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.EquipEventNpcLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class EquipEventNpcLocationActionView : LocationActionView<SimpleCharacterLocationAction, SimpleLocationActionViewDescription>
    {
        private GameManager _gameManager;

        // PORTED_RVA: 0x4607604
        public EquipEventNpcLocationActionView(GameManager manager, BattleController battleController, SimpleCharacterLocationAction action)
            : base(manager, battleController, action)
        {
            _gameManager = manager;
        }

        // PORTED_RVA: 0x4607684
        protected override void OnActionComplete(ILocationAction action)
        {
            CharacterController characterController = BattleController.Characters[(CharacterModel)Action.Target];
            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "character_controller", characterController }
            };
            _gameManager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("equip_npc", data));
        }
    }
}
