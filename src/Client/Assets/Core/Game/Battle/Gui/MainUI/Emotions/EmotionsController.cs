// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Emotions.EmotionsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Game.Battle.Gui.MainUI.Emotions
{
    public class EmotionsController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Battle.Gui.MainUI.Emotions.EmotionsContainer Container;
        private global::Assets.Core.Game.Battle.Character.CharacterController _character;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        private global::Assets.Core.Models.State.IState _usePressedState;
        private global::Assets.Core.Models.State.IState _defaultState;

        // PORTED_RVA: 0x4ce0b6c
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController)
        {
            _manager = manager;
            _battleController = battleController;
            _character = _battleController.Characters[_battleController.Character];
            _usePressedState = _manager.Player.Character.States["pressed"];
            _defaultState = _manager.Player.Character.States["default"];
            Container.Button.Init(_manager, _battleController, _character.Model);
            Container.Button.OnSelect += OnEmotionSelected;
            _usePressedState.Changed += OnUsePressedStateChanged;
            _defaultState.Changed += OnDefaultStateChanged;
        }

        // PORTED_RVA: 0x4ce0fd0
        private void OnEmotionSelected(string emotionId)
        {
            if (!_character.Model.States["default"].Activated)
            {
                return;
            }

            _character.SetStealthState(false);

            var cancelDesc = _manager.References.LocationActions["cancel_character_action"];
            var cancelAction = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction>(
                cancelDesc.Type,
                new object[] { cancelDesc, _battleController.BattleContext, _character.Model, null });
            _battleController.Location.Actions.AddAction(cancelAction);

            _character.Model.States.Deactivate("auto");

            var emotionDesc = _manager.References.LocationActions[emotionId];
            var emotionAction = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction>(
                emotionDesc.Type,
                new object[] { emotionDesc, _battleController.BattleContext, _character.Model, GetTarget(emotionId) });
            _battleController.Location.Actions.AddAction(emotionAction);
        }

        // PORTED_RVA: 0x4ce1564
        private global::Assets.Core.Models.Characters.CharacterModel GetTarget(string emotionId)
        {
            if (emotionId == "dog_bark" || emotionId == "dog_lay" || emotionId == "dog_sit")
            {
                return GetDogWithPlayerModel();
            }
            if (emotionId == "cat_rollover")
            {
                return GetNearestCatModel();
            }
            if (emotionId == "robodog_signal")
            {
                return GetRobodogModel();
            }
            return null;
        }

        // PORTED_RVA: 0x4ce16a4
        private global::Assets.Core.Models.Characters.CharacterModel GetDogWithPlayerModel()
        {
            return _battleController.Location.Characters.FirstOrDefault(character => character.AvatarDescription.Id == "dog_player_slot0");
        }

        // PORTED_RVA: 0x4ce1b34
        private global::Assets.Core.Models.Characters.CharacterModel GetRobodogModel()
        {
            return _manager.Player.RobodogModel.CharacterModel;
        }

        // PORTED_RVA: 0x4ce17b4
        private global::Assets.Core.Models.Characters.CharacterModel GetNearestCatModel()
        {
            float minSqrDistance = float.MaxValue;
            global::Assets.Core.Models.Characters.CharacterModel nearest = null;
            foreach (var character in _battleController.Location.Characters)
            {
                if (character.AvatarDescription.Id != "cat_home_avatar")
                {
                    continue;
                }
                float sqrDistance = (character.Position - _manager.Player.Character.Position).sqrMagnitude;
                if (sqrDistance <= minSqrDistance)
                {
                    minSqrDistance = sqrDistance;
                    nearest = character;
                }
            }
            return nearest;
        }

        // PORTED_RVA: 0x4ce1b64
        private void OnDefaultStateChanged(global::Assets.Core.Models.State.IState defaultState)
        {
            if (Container.Root.activeSelf && !defaultState.Activated)
            {
                Container.Button.TurnOff();
            }
        }

        // PORTED_RVA: 0x4ce1c6c
        public override void Dispose()
        {
            _usePressedState.Changed -= OnUsePressedStateChanged;
            Container.Button.OnSelect -= OnEmotionSelected;
            _defaultState.Changed -= OnDefaultStateChanged;
            Container.Button.Dispose();
        }

        // PORTED_RVA: 0x4ce1e7c
        private void OnUsePressedStateChanged(global::Assets.Core.Models.State.IState state)
        {
            if (_usePressedState.Activated)
            {
                Container.Button.TurnOff();
            }
        }

        // PORTED_RVA: 0x4ce1f68
        public EmotionsController()
        {
        }
    }
}
