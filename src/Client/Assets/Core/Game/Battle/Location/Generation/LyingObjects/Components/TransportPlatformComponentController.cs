// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.TransportPlatformComponentController
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class TransportPlatformComponentController : LocationObjectModelComponentController<TransportPlatformObjectComponentDescription>
    {
        private readonly Dictionary<CharacterModel, ValueTuple<CharacterController, Transform>> _partyCharacters =
            new Dictionary<CharacterModel, ValueTuple<CharacterController, Transform>>();

        private readonly Transform _transportPlatformTransform;
        private string _triggerId;
        private bool _triggerValue;
        private LocationCharactersController _locationCharactersController;

        // PORTED_RVA: 0x4b1ed08
        public TransportPlatformComponentController(
            BattleContext context,
            ILocationObjectContainer container,
            LocationObjectModel locationObject,
            TransportPlatformObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _transportPlatformTransform = ((ITransformPlatformLocationObjectContainer)container).GetTransportPlatformTransform();
        }

        // PORTED_RVA: 0x4b1ee7c
        protected override void OnInit()
        {
            _triggerId = ComponentDescription.GetTriggerId(_context.LocationModel, _locationObject);
            _locationCharactersController = (_context.Player.Context.ModelView.ViewContext.SceneController as BattleController)?.LocationCharactersController;
            if (ComponentDescription.CheckTrigger(_context.LocationModel, _locationObject))
            {
                _triggerValue = true;
                StartLiftingCharacters();
            }

            _context.LocationModel.TriggerChanged += OnLocationTriggerChanged;
        }

        // PORTED_RVA: 0x4b1f060
        private async void StartLiftingCharacters()
        {
            CharacterModel[] partyCharacters = _context.LocationModel
                .GetParty(ComponentDescription.PartyId)
                .Where(ElevationCheck)
                .ToArray();

            for (int i = 0; i < partyCharacters.Length; i++)
            {
                CharacterModel character = partyCharacters[i];
                ValueTuple<bool, CharacterController> result = await _locationCharactersController.TryGetCharacterControllerAsync(character);
                if (result.Item1)
                {
                    CharacterController controller = result.Item2;
                    Transform transform = controller.CharacterContainer.Transfrom;
                    Transform parent = transform.parent;
                    transform.SetParent(_transportPlatformTransform, false);
                    controller.InstantSetRotation(Quaternion.Euler(character.Rotation));
                    character.SetRotation(transform.rotation.eulerAngles, true);
                    _partyCharacters.Add(character, new ValueTuple<CharacterController, Transform>(controller, parent));
                }
            }
        }

        // PORTED_RVA: 0x4b1f108
        private void OnLocationTriggerChanged(string triggerId, bool value)
        {
            if (_triggerId != triggerId || _triggerValue == value)
            {
                return;
            }

            _triggerValue = value;
            if (value)
            {
                StartLiftingCharacters();
            }
            else
            {
                StopLiftingCharacters();
            }
        }

        // PORTED_RVA: 0x4b1f168
        private void StopLiftingCharacters()
        {
            Arguments arguments = Arguments.GetFromPool();
            arguments.AddEntity("location", _context.LocationModel);
            foreach (KeyValuePair<CharacterModel, ValueTuple<CharacterController, Transform>> pair in _partyCharacters)
            {
                Transform transform = pair.Value.Item1.CharacterContainer.Transfrom;
                transform.SetParent(pair.Value.Item2, true);
                pair.Key.SetRotation(transform.localRotation.eulerAngles, true);
                pair.Value.Item1.InstantSetRotation(Quaternion.Euler(pair.Key.Rotation));
                arguments.Set("character", pair.Key);
                ComponentDescription.StopReward.Award(pair.Key, arguments);
            }
            arguments.Release();
            ClearData();
        }

        // PORTED_RVA: 0x4b1f560
        private void ClearData()
        {
            _partyCharacters.Clear();
        }

        // PORTED_RVA: 0x4b1f5b0
        private static bool ElevationCheck(CharacterModel characterModel)
        {
            return !characterModel.IsDead;
        }

        // PORTED_RVA: 0x4b1f5dc
        protected override void OnDispose()
        {
            _context.LocationModel.TriggerChanged -= OnLocationTriggerChanged;
            ClearData();
        }
    }
}
