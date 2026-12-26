// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.CatchPlayerCharacterComponentController
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class CatchPlayerCharacterComponentController : LocationObjectModelComponentController<CatchPlayerCharacterComponentDescription>
    {
        private readonly IPlayerCharacterPlacerContainer _payerCharacterContainer;
        private BattleController _battleController;
        private CharacterController _playerCharacter;

        // PORTED_RVA: 0x4b08314
        public CatchPlayerCharacterComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, CatchPlayerCharacterComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _payerCharacterContainer = (IPlayerCharacterPlacerContainer)container;
        }

        // PORTED_RVA: 0x4b083f4
        protected override void OnInit()
        {
            _battleController = _context.Player.Context.ModelView.ViewContext.SceneController as BattleController;
            if (!TryToReplacePlayerCharacter())
            {
                _battleController.LocationCharactersController.CharacterAdded += OnCharacterAdded;
            }
            _context.ManagerModelView.SecondsRate.OnTick += OnUpdate;
        }

        // PORTED_RVA: 0x4b08718
        private void OnUpdate()
        {
            if (_playerCharacter != null)
            {
                _playerCharacter.Model.SetPosition(_payerCharacterContainer.CharacterPlacer.position, true, true, true);
                _playerCharacter.CharacterContainer.Transfrom.localPosition = ComponentDescription.LocalPosition;
            }
        }

        // PORTED_RVA: 0x4b08864
        private void OnCharacterAdded(CharacterController character)
        {
            if (TryToReplacePlayerCharacter())
            {
                _battleController.LocationCharactersController.CharacterAdded -= OnCharacterAdded;
            }
        }

        // PORTED_RVA: 0x4b0862c
        private bool TryToReplacePlayerCharacter()
        {
            if (_battleController.Characters.TryGetValue(_context.Player.Character, out _playerCharacter))
            {
                ReplacePlayerCharacter(_playerCharacter);
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x4b0890c
        private void ReplacePlayerCharacter(CharacterController playerCharacter)
        {
            playerCharacter.CharacterContainer.Transfrom.SetParent(_payerCharacterContainer.CharacterPlacer, true);
            playerCharacter.CharacterContainer.Transfrom.localPosition = ComponentDescription.LocalPosition;
            playerCharacter.CharacterContainer.Transfrom.localRotation = Quaternion.Euler(ComponentDescription.LocalPosition);
        }

        // PORTED_RVA: 0x4b08a70
        protected override void OnDispose()
        {
            _context.ManagerModelView.SecondsRate.OnTick -= OnUpdate;
            _battleController.LocationCharactersController.CharacterAdded -= OnCharacterAdded;
        }
    }
}
