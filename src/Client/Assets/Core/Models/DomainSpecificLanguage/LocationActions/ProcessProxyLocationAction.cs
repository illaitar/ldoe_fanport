// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ProcessProxyLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ProcessProxyLocationAction : ProxyLocationActionBase<ProcessProxyLocationActionDescription>, ICharacterAndTargetLocationAction, ICharacterLocationAction, ILocationAction, Models.SerializableModels.ISerializableObject, ITargetLocationAction
    {
        private readonly CharacterAndLocationObjectInteraction _characterAndLocationObjectInteraction;
        private double _elapsedTime;

        public bool IsCanceled
        {
            // PORTED_RVA: 0x458fb64
            get => _characterAndLocationObjectInteraction.IsCancelled;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x458fb7c
            get => _characterAndLocationObjectInteraction.TargetLocationObject;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x458fb94
            get => _characterAndLocationObjectInteraction.Character;
        }

        // PORTED_RVA: 0x458fbac
        public ProcessProxyLocationAction(ProcessProxyLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _characterAndLocationObjectInteraction = new CharacterAndLocationObjectInteraction((CharacterModel)owner, target, !Description.IsSimple);
        }

        // PORTED_RVA: 0x458fcbc
        protected override void OnInit()
        {
            _characterAndLocationObjectInteraction.Activate();
            _characterAndLocationObjectInteraction.Cancelled += OnCancelInteraction;
        }

        // PORTED_RVA: 0x458fd5c
        protected override void OnStart()
        {
            _characterAndLocationObjectInteraction.StartInteraction();
        }

        // PORTED_RVA: 0x458fd74
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (_elapsedTime >= Description.Duration)
            {
                SuccessComplete();
            }

            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x458fe08
        private void SuccessComplete()
        {
            TryToSendAnalytics();
            DoAction();
            AwardSuccessCompleteReward();
            Complete();
        }

        // PORTED_RVA: 0x458fea0
        private void TryToSendAnalytics()
        {
            if (string.IsNullOrEmpty(Description.AnalyticsCategory))
            {
                return;
            }

            string targetId = _characterAndLocationObjectInteraction.TargetLocationObject is CharacterModel targetCharacter
                ? targetCharacter.AvatarDescription.Id
                : _characterAndLocationObjectInteraction.TargetLocationObject?.LocationObjectId;
            string category = Description.AnalyticsCategory;
            string action = Description.AnalyticsAction;
            string locationId = _context.LocationsManager.GetCurrentLocationId();
            string poiId = _context.AnalyticsManager.GetPointOfInterestId(_characterAndLocationObjectInteraction.TargetLocationObject as LocationObjectModel);
            Dictionary<string, object> fields = new Dictionary<string, object>();
            fields.Add("sublabel_2", poiId ?? string.Empty);
            _context.AnalyticsManager.CustomTrack(true, true, category, action ?? string.Empty, targetId ?? string.Empty, 1, locationId ?? string.Empty, fields);
        }

        // PORTED_RVA: 0x4590090
        private void OnCancelInteraction()
        {
            AwardCancelReward();
            Complete();
        }

        // PORTED_RVA: 0x4590100
        protected override void Completed()
        {
            _characterAndLocationObjectInteraction.StopInteraction();
            base.Completed();
        }

        // PORTED_RVA: 0x459015c
        protected override void Disposed()
        {
            _characterAndLocationObjectInteraction.Cancelled -= Complete;
            _characterAndLocationObjectInteraction.Deactivate();
        }
    }
}
