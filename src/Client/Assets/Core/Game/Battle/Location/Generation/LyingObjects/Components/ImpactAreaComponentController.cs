// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ImpactAreaComponentController
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.CharacterImpacts;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class ImpactAreaComponentController : LocationObjectModelComponentController<ImpactAreaComponentDescription>
    {
        private readonly Descriptions<CharacterImpactDescription> _impactsDescription;
        private readonly ImpactAreaTriggerObserver _areaTriggerObserver;
        private readonly HashSet<CharacterModel> _charactersInArea = new HashSet<CharacterModel>();
        private readonly List<CharacterModel> _deadCharacters = new List<CharacterModel>();

        // PORTED_RVA: 0x4b0d434
        public ImpactAreaComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, ImpactAreaComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _impactsDescription = _context.References.CharacterImpacts.Impacts;
            _areaTriggerObserver = ((ICharacterTriggerContainer)_locationObjectContainer).EnterExitTriggerObserver;
        }

        // PORTED_RVA: 0x4b0d64c
        protected override void OnInit()
        {
            _areaTriggerObserver.CharacterEntered += OnCharacterEntered;
            _areaTriggerObserver.CharacterExited += OnCharacterExited;
            _context.ManagerModelView.SecondsRate.OnTick += OnTick;
        }

        // PORTED_RVA: 0x4b0d8e8
        protected override void OnDispose()
        {
            _context.ManagerModelView.SecondsRate.OnTick -= OnTick;
            _areaTriggerObserver.CharacterEntered -= OnCharacterEntered;
            _areaTriggerObserver.CharacterExited -= OnCharacterExited;
            _charactersInArea.Clear();
            _deadCharacters.Clear();
        }

        // PORTED_RVA: 0x4b0dba8
        private void OnCharacterEntered(CharacterModel character)
        {
            if (!character.IsDead)
            {
                _charactersInArea.Add(character);
            }
        }

        // PORTED_RVA: 0x4b0dc28
        private void OnCharacterExited(CharacterModel character)
        {
            _charactersInArea.Remove(character);
        }

        // PORTED_RVA: 0x4b0dc80
        private void OnTick()
        {
            foreach (CharacterModel character in _charactersInArea)
            {
                if (character.IsDead)
                {
                    _deadCharacters.Add(character);
                    continue;
                }

                double modifier = ComponentDescription.DistanceFalloff
                    ? Math.Max(0.0, 1.0 - Vector3.Distance(_locationObject.Position, character.Position) / ComponentDescription.Distance)
                    : 1.0;

                foreach (string impactId in ComponentDescription.Impacts)
                {
                    _impactsDescription[impactId].Apply(character, null, modifier);
                }
            }

            if (_deadCharacters.Count > 0)
            {
                foreach (CharacterModel deadCharacter in _deadCharacters)
                {
                    _charactersInArea.Remove(deadCharacter);
                }

                _deadCharacters.Clear();
            }
        }
    }
}
