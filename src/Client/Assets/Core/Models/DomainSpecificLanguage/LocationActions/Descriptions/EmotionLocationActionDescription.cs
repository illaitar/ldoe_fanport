// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.EmotionLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class EmotionLocationActionDescription : DelayLocationActionDescription
    {
        public string EmotionStateId
        {
            // PORTED_RVA: 0x45dbf08
            get;
            // PORTED_RVA: 0x45dbf10
            private set;
        }

        public string TargetEmotionStateId
        {
            // PORTED_RVA: 0x45dbf18
            get;
            // PORTED_RVA: 0x45dbf20
            private set;
        }

        public float FirstPhaseDelay
        {
            // PORTED_RVA: 0x45dbf28
            get;
            // PORTED_RVA: 0x45dbf30
            private set;
        }

        public IRequirement UpdateRequirement
        {
            // PORTED_RVA: 0x45dbf38
            get;
            // PORTED_RVA: 0x45dbf40
            private set;
        }

        // PORTED_RVA: 0x45dbf48
        public EmotionLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FirstPhaseDelay = descrNode.GetFloat("first_phase_delay");
            EmotionStateId = descrNode.GetString("emotion_state_id", string.Empty);
            TargetEmotionStateId = descrNode.GetString("target_emotion_state_id", string.Empty);
            UpdateRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("update_requirement"));
        }
    }
}
