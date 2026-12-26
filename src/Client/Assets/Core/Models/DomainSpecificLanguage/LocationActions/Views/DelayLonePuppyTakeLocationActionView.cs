// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DelayLonePuppyTakeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using I2.Loc;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DelayLonePuppyTakeLocationActionView : LocationActionView<DelayLocationAction<DelayLonePuppyLocationActionDescription>, DelayLonePuppyTakeLocationActionViewDescription>
    {
        private readonly CharacterController _characterController;
        private readonly IActionDescription _actionDescription;
        private readonly global::Assets.Core.Models.Arguments.Arguments _arguments;
        private readonly CharacterModel _targetCharacter;

        // PORTED_RVA: 0x45fe450
        public DelayLonePuppyTakeLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLonePuppyLocationActionDescription> action)
            : base(manager, battleController, action)
        {
            _characterController = battleController.Characters[action.Character];
            _actionDescription = manager.References.Actions[action.Description.TakePuppyActionId];
            _targetCharacter = (CharacterModel)action.Target;
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("location", battleController.Location);
            _arguments.AddEntity("character", _targetCharacter);
            _arguments.AddString("color", _targetCharacter.Stats["dog_color"].GetAmount().ToString());
            _arguments.AddDouble("rank", _targetCharacter.Stats["dog_rank"].GetAmount());
            _arguments.AddDouble("max_rank", _targetCharacter.Stats["dog_max_rank"].GetAmount());
            _arguments.AddDouble("gender", _targetCharacter.Stats["dog_gender"].GetAmount());
            _arguments.AddDouble("breed", _targetCharacter.Stats["breed"].GetAmount());
            _characterController.CharacterContainer.AnimatorController.GatherHands();
        }

        // PORTED_RVA: 0x45fecac
        protected override void OnActionComplete(ILocationAction action)
        {
            if (!_actionDescription.Check(Manager.Player, _arguments))
            {
                FullInventoryNotify();
            }
            else
            {
                _targetCharacter.Stats["can_use"].SetAmount(0.0);
                _actionDescription.Make(Manager.Player, _arguments);
                BattleController.BattleUiController.FollowNotify("+ " + LocalizationManager.GetTermTranslation(ViewDescription.TakePuppyString), NotifyHudType.Neutral);
            }

            _characterController.UpdateCurrentWeapon();
        }

        // PORTED_RVA: 0x45feffc
        private void FullInventoryNotify()
        {
            BattleController.BattleUiController.FollowNotify(new Notify
            {
                Text = LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full"),
                HudType = NotifyHudType.Bad,
                IconColor = Color.white
            }, true);
        }
    }
}
