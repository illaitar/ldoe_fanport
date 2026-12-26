// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.MusiciansSpawnerController
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;

namespace Assets.Core.Game.Battle.Location.Generation.FairStageConcerto
{
    public class MusiciansSpawnerController
    {
        private readonly global::Assets.Core.Manager.GameManager _gameManager;
        private readonly global::Assets.Core.Models.Users.LocationModel _location;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoDecorViewDescription _viewDescription;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer _container;
        private global::Assets.Core.Models.Arguments.Arguments _args = new global::Assets.Core.Models.Arguments.Arguments();
        private global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoPlayerDescription _currentPlayerDescription;
        private global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorObjectController _stageController;
        private global::Assets.Core.Models.Users.LocationObject.BattleContext _context;
        private bool _inited;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.MultiObjectCameraAnimationController _cameraController;

        // PORTED_RVA: 0x4b6ba88
        public MusiciansSpawnerController(global::Assets.Core.Manager.GameManager gameManager, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoDecorViewDescription viewDescription, global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer container)
        {
            _gameManager = gameManager;
            _location = location;
            _viewDescription = viewDescription;
            _container = container;
            _cameraController = new MultiObjectCameraAnimationController(_container, _gameManager.ModelView.CameraModelView);
        }

        // PORTED_RVA: 0x4b6bbb4
        public void Init(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorObjectController stageController)
        {
            _context = context;
            _stageController = stageController;
            _args.Clear();
            _args.AddEntity("player", _gameManager.Player);
            _args.AddEntity("character", _gameManager.Player.Character);
            _args.AddEntity("location", _location);
            _inited = true;
        }

        // PORTED_RVA: 0x4b6c224
        public void Update(float playerDistance)
        {
            if (!_inited)
            {
                return;
            }
            FairStageConcertoPlayerDescription playerDescription = GetPlayerDescription();
            if (_currentPlayerDescription != playerDescription)
            {
                TryToSpawn(playerDescription, playerDistance);
            }
        }

        // PORTED_RVA: 0x4b6ce20
        private void TryToSpawn(global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoPlayerDescription description, float playerDistance)
        {
            if (!description.NeedToReload)
            {
                return;
            }
            if (playerDistance >= description.SpawnDistance)
            {
                _stageController.SetPlayerController(BuildPlayerControllerByDescription(description));
            }
            else if (CheckPlayerForTeleport(playerDistance, description))
            {
                LocationActionDescriptionBase locationActionDescription = _gameManager.References.LocationActions[description.TeleportLocationActionId];
                ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(locationActionDescription.Type, locationActionDescription, _context, _gameManager.Player.Character, _gameManager.Player.Character);
                _location.Actions.AddAction(action);
            }
        }

        // PORTED_RVA: 0x4b6d1bc
        private bool CheckPlayerForTeleport(float playerDistance, global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoPlayerDescription description)
        {
            if (playerDistance > description.MinTeleportDistance)
            {
                return false;
            }
            CharacterModel character = _gameManager.Player.Character;
            if (character.States["busy"].Activated)
            {
                return false;
            }
            if (!character.States["default"].Activated)
            {
                return false;
            }
            if (character.States["manual_move"].Activated)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(_gameManager.ModelView.DialogsModel.CurrentDialogId))
            {
                return false;
            }
            if (!string.IsNullOrEmpty(_gameManager.ModelView.DialogsModel.CurrentOverlayDialogId))
            {
                return false;
            }
            if (!string.IsNullOrEmpty(_gameManager.ModelView.ModalDialogModelView.CurrentDialogId))
            {
                return false;
            }
            return string.IsNullOrEmpty(_gameManager.ModelView.ModalDialogModelView.CurrentOverlayDialogId);
        }

        // PORTED_RVA: 0x4b6ca5c
        public global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoPlayerDescription GetPlayerDescription()
        {
            foreach (FairStageConcertoPlayerDescription playerDescription in _viewDescription.Players)
            {
                if (playerDescription.Requirement.Check(_gameManager.Player, _args))
                {
                    return playerDescription;
                }
            }
            return _viewDescription.Players.Last();
        }

        // PORTED_RVA: 0x4b6bce0
        public global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoPlayerControllerBase BuildPlayerController()
        {
            return BuildPlayerControllerByDescription(GetPlayerDescription());
        }

        // PORTED_RVA: 0x4b6d0cc
        private global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoPlayerControllerBase BuildPlayerControllerByDescription(global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoPlayerDescription playerDescription)
        {
            _currentPlayerDescription = playerDescription;
            if (playerDescription.Type == "empty")
            {
                return new EmptyFairStageConcertoPlayerController(_gameManager, _container, playerDescription);
            }
            return new PlayableFairStageConcertoPlayerController(_gameManager, _container, _cameraController, playerDescription);
        }

        // PORTED_RVA: 0x4b6c38c
        public void Dispose()
        {
            _inited = false;
            _args.Clear();
            _stageController = null;
        }
    }
}
