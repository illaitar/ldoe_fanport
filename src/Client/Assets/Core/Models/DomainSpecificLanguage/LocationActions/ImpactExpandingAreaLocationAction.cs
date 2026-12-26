// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ImpactExpandingAreaLocationAction
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.CharacterImpacts;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ImpactExpandingAreaLocationAction : TickLocationAction<ImpactExpandingAreaLocationActionDescription>
    {
        private readonly Descriptions<CharacterImpactDescription> _impactsDescription;
        private readonly IRequirementObserver _growthRequirementObserver;
        private float _currentSqrRadius;
        private bool _isGrowthPhase;
        private bool _isGrowing;
        private bool _isCollapsing;
        private bool _isSwitchStateChecked;
        private double _elapsedTimeSincePhaseSwitch;

        public float CurrentRadius
        {
            // PORTED_RVA: 0x4567b30
            get;
            // PORTED_RVA: 0x4567b38
            private set;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4567b40
            get;
        }

        // PORTED_RVA: 0x4567b48
        public ImpactExpandingAreaLocationAction(ImpactExpandingAreaLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = (CharacterModel)owner;
            _impactsDescription = _context.References.CharacterImpacts.Impacts;
            _growthRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(
                Description.GrowthRequirement.Type,
                new object[] { Character, Description.GrowthRequirement });
            _growthRequirementObserver.Attach();
            _growthRequirementObserver.Changed += OnGrowthRequirementChanged;
        }

        // PORTED_RVA: 0x4567f18
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);

            float targetDuration;
            if (!_isGrowthPhase)
            {
                float t = Mathf.Clamp01((float)_elapsedTimeSincePhaseSwitch / Description.CollapseTime);
                CurrentRadius = Mathf.Lerp(Description.MaxRadius, Description.MinRadius, t);
                if (_isSwitchStateChecked)
                {
                    goto EndUpdate;
                }
                targetDuration = Description.CollapseTime;
            }
            else
            {
                float t = Mathf.Clamp01((float)_elapsedTimeSincePhaseSwitch / Description.GrowthTime);
                CurrentRadius = Mathf.Lerp(Description.MinRadius, Description.MaxRadius, t);
                if (_isSwitchStateChecked)
                {
                    goto EndUpdate;
                }
                targetDuration = Description.GrowthTime + Description.CollapseDelay;
            }

            if (_elapsedTimeSincePhaseSwitch >= targetDuration)
            {
                _isGrowing = false;
                _isCollapsing = false;
                _isSwitchStateChecked = true;
                TrySwitchGrowState();
            }

        EndUpdate:
            _elapsedTimeSincePhaseSwitch += deltaTime;
            _currentSqrRadius = CurrentRadius * CurrentRadius;
        }

        // PORTED_RVA: 0x45681d0
        protected override void Tick()
        {
            foreach (CharacterModel character in GetCharactersForImpact())
            {
                foreach (string impactId in Description.Impacts)
                {
                    _impactsDescription[impactId].Apply(character, Character);
                }
            }
        }

        // PORTED_RVA: 0x45686b8
        private void OnGrowthRequirementChanged(IRequirementObserver observer)
        {
            TrySwitchGrowState();
        }

        // PORTED_RVA: 0x456806c
        private void TrySwitchGrowState()
        {
            bool shouldGrow = Description.GrowthRequirement.Check(Character, _context.StandardArguments);
            if (_isGrowthPhase != shouldGrow)
            {
                _isSwitchStateChecked = false;
                if (!_isGrowing && !_isCollapsing)
                {
                    _isGrowthPhase = shouldGrow;
                    _isGrowing = shouldGrow;
                    _isCollapsing = !shouldGrow;
                    _elapsedTimeSincePhaseSwitch = shouldGrow
                        ? CurrentRadius / Description.MaxRadius * Description.GrowthTime
                        : Description.CollapseTime * (1f - (CurrentRadius - Description.MinRadius) / (Description.MaxRadius - Description.MinRadius));
                }
            }
        }

        // PORTED_RVA: 0x4568600
        private IEnumerable<CharacterModel> GetCharactersForImpact()
        {
            return AttackHelper.GetAllCharacters(_context.LocationModel).Where(CheckTarget);
        }

        // PORTED_RVA: 0x45686bc
        private bool CheckTarget(CharacterModel character)
        {
            if (character.IsDead)
            {
                return false;
            }

            return (Character.Position - character.Position).sqrMagnitude <= _currentSqrRadius;
        }

        // PORTED_RVA: 0x4568774
        protected override bool CheckComplete()
        {
            if (Character.IsDead)
            {
                return CurrentRadius <= Description.MinRadius;
            }

            return false;
        }

        // PORTED_RVA: 0x45687ec
        protected override void Disposed()
        {
            _growthRequirementObserver.Changed -= OnGrowthRequirementChanged;
            _growthRequirementObserver.Detach();
        }
    }
}
