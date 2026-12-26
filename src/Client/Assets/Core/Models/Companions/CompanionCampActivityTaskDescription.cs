// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCampActivityTaskDescription
using System.Collections.Generic;
using System.Linq;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionCampActivityTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "companion_camp_activity";

        // PORTED_RVA: 0x44fbebc
        public static readonly FlowPort AnimationPort = new FlowPort("animation");
        public static readonly FlowPort AnimationIndexPort = new FlowPort("animation_index");
        public static readonly FlowPort DurationPort = new FlowPort("duration");
        public static readonly FlowPort HasPhrasePort = new FlowPort("has_phrase");
        public static readonly FlowPort PhrasePort = new FlowPort("phrase");
        public static readonly FlowPort SeatedPort = new FlowPort("seated");
        public static readonly FlowPort SpotRadiusPort = new FlowPort("spot_radius");

        // PORTED_RVA: 0x44fbaa4
        public string Animation => string.Empty;

        // PORTED_RVA: 0x44fbabc
        public int AnimationIndex => 0;

        // PORTED_RVA: 0x44fbac4
        public float Duration => 0f;

        // PORTED_RVA: 0x44fbacc
        public bool HasPhrase => false;

        // PORTED_RVA: 0x44fbad4
        public string Phrase => string.Empty;

        // PORTED_RVA: 0x44fbaec
        public bool Seated => false;

        // PORTED_RVA: 0x44fbaf4
        public float SpotRadius => 0f;

        // PORTED_RVA: 0x44fbafc
        public CompanionCampActivityTaskDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x44fbb64
        public override bool TryGetIsInstantForValidation(out bool isInstant)
        {
            isInstant = true;
            return true;
        }

        // PORTED_RVA: 0x44fbb74
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (context.Producer?.Tasks?.Any(t => t is CompanionCampPickTaskDescription) != true)
            {
                context.Error("camp-activities", "Current Camp Activity берёт занятия у Camp Pick Activity, а её в графе нет");
            }
        }
    }
}
