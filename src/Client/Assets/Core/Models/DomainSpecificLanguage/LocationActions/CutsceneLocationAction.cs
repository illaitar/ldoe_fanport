// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CutsceneLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public sealed class CutsceneLocationAction : LocationActionBase<CutsceneLocationActionDescription>
    {
        private readonly LocationModel _location;
        private ActualStatesBehaviour _statesBehaviour;

        // PORTED_RVA: 0x45445ac
        public event Action<(bool isCutsceneActive, bool isResponseAvailable)> CutsceneActivationChanged = delegate { };

        public CharacterModel TargetCharacter
        {
            // PORTED_RVA: 0x454470c
            get;
        }

        // PORTED_RVA: 0x4544714
        public CutsceneLocationAction(CutsceneLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            TargetCharacter = context.Player.Character;
            _location = context.LocationModel;
        }

        // PORTED_RVA: 0x454487c
        protected override void OnInit()
        {
            _statesBehaviour = new ActualStatesBehaviour(TargetCharacter, new StatesBehaviour.ConfigInfo(revertDelay: Description.RevertDelay, trappedEnabled: true));
            _location.TriggerChanged += OnLocationTriggerChanged;
        }

        // PORTED_RVA: 0x4544a44
        protected override async void OnStart()
        {
            await _statesBehaviour.Apply();
            await CallCutsceneActivationChanged(true);
        }

        // PORTED_RVA: 0x4544aec
        private async void OnLocationTriggerChanged(string triggerId, bool value)
        {
            if (triggerId != Description.ListenableCompletionTrigger)
            {
                return;
            }

            await CallCutsceneActivationChanged(false);
            await _statesBehaviour.Revert();
            Complete();
        }

        // PORTED_RVA: 0x4544bac
        private async IAwaiter<Unit> CallCutsceneActivationChanged(bool isActive)
        {
            _location.SetTrigger(Description.ControllableActivationTrigger, isActive, true);
            bool hasResponse = await _statesBehaviour.HasResponse;
            CutsceneActivationChanged.Invoke((isActive, hasResponse));
            return Unit.unit;
        }

        // PORTED_RVA: 0x4544c8c
        public override void Update(double deltaTime)
        {
            foreach (CharacterModel character in _location.Characters)
            {
                if (character.Attitude == Attitude.Aggressive && character.TargetPlayer)
                {
                    character.States.Activate("cancel_action");
                    character.ClearTarget();
                }
            }
        }

        // PORTED_RVA: 0x4544fbc
        protected override void Disposed()
        {
            _location.TriggerChanged -= OnLocationTriggerChanged;
            _statesBehaviour.Dispose();
        }
    }
}
