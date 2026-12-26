// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.LadderClimbingLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class LadderClimbingLocationAction : LocationActionBase<LadderClimbingLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly CharacterAndLocationObjectInteraction _characterAndLocationObjectInteraction;
        private readonly ActionSequenceExecutor _actionSequenceExecutor;
        private double _elapsedTime;

        // PORTED_RVA: 0x456dd7c
        // PORTED_RVA: 0x456de18
        public event Action Climbed = () => { };

        public bool IsClimbed
        {
            // PORTED_RVA: 0x456deb4
            get;
            // PORTED_RVA: 0x456debc
            private set;
        }

        public bool IsCancelled
        {
            // PORTED_RVA: 0x456dec4
            get => _characterAndLocationObjectInteraction.IsCancelled;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x456dedc
            get => _characterAndLocationObjectInteraction.TargetLocationObject;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x456def4
            get => _characterAndLocationObjectInteraction.Character;
        }

        // PORTED_RVA: 0x456df0c
        public LadderClimbingLocationAction(LadderClimbingLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _characterAndLocationObjectInteraction = new CharacterAndLocationObjectInteraction((CharacterModel)owner, target, true);
            _actionSequenceExecutor = new ActionSequenceExecutor(new List<Func<bool>>
            {
                FinishClimb,
                CompleteEntireAction
            });
        }

        // PORTED_RVA: 0x456e28c
        protected override void OnInit()
        {
            _characterAndLocationObjectInteraction.Activate();
            _characterAndLocationObjectInteraction.Cancelled += OnInteractionCancelled;
        }

        // PORTED_RVA: 0x456e32c
        private void OnInteractionCancelled()
        {
            if (IsClimbed)
            {
                return;
            }

            Complete();
        }

        // PORTED_RVA: 0x456e388
        protected override void OnStart()
        {
            _characterAndLocationObjectInteraction.StartInteraction();
        }

        // PORTED_RVA: 0x456e3a0
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            _actionSequenceExecutor.Execute();
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x456e418
        private bool FinishClimb()
        {
            if (_elapsedTime < Description.ClimbDuration)
            {
                return false;
            }

            Description.ClimbReward.Award(_context.Player, _context.StandardArguments);
            IsClimbed = true;
            CallClimbed();
            return true;
        }

        // PORTED_RVA: 0x456e560
        private bool CompleteEntireAction()
        {
            if (_elapsedTime < Description.Duration)
            {
                return false;
            }

            Description.CompleteReward.Award(_context.Player, _context.StandardArguments);
            Complete();
            return true;
        }

        // PORTED_RVA: 0x456e540
        private void CallClimbed()
        {
            Climbed();
        }

        // PORTED_RVA: 0x456e688
        protected override void Completed()
        {
            _characterAndLocationObjectInteraction.StopInteraction();
            base.Completed();
        }

        // PORTED_RVA: 0x456e6e4
        protected override void Disposed()
        {
            _characterAndLocationObjectInteraction.Cancelled -= OnInteractionCancelled;
            _characterAndLocationObjectInteraction.Deactivate();
        }
    }
}
