// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.ProducerEntityEventTaskDescription
using System.Collections.Generic;
using System.Reflection;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public abstract class ProducerEntityEventTaskDescription : ProducerEventTaskDescription
    {
        // PORTED_RVA: 0x4615be8
        public static readonly FlowPort UidOutputPort = new FlowPort("uid");
        public static readonly FlowPort EntityOutputPort = new FlowPort("entity");
        public static readonly FlowPort SpawnGroupOutputPort = new FlowPort("spawn_group");

        // PORTED_RVA: 0x4615910
        [FieldLabel("Spawn Group")]
        [FieldPlaceholder("любая")]
        [GraphValueSuggestions]
        public string Group { get; }

        // PORTED_RVA: 0x4615918
        [FieldLabel("Tracking Key")]
        [TrackingKey(AnyLabel = "любой", ExcludeOwner = true)]
        public virtual ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x4615924
        [FieldLabel("Entity Id")]
        [FieldPlaceholder("любой")]
        public ProducerInput<string> EntityId { get; }

        // PORTED_RVA: 0x4615930
        [FieldExclude]
        [ValueOutput("Uid")]
        public string Uid => null;

        // PORTED_RVA: 0x4615938
        [FieldExclude]
        [ValueOutput("Entity Id")]
        public string Entity => null;

        // PORTED_RVA: 0x4615940
        [FieldExclude]
        [ValueOutput("Group")]
        public string SpawnGroup => null;

        // PORTED_RVA: 0x4615948
        protected ProducerEntityEventTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Group = descrNode.GetString("group", string.Empty);
            TrackingKey = StringInput(descrNode, "tracking_key", string.Empty);
            EntityId = StringInput(descrNode, "entity_id", string.Empty);
        }

        // PORTED_RVA: 0x4615a80
        public override void Validate(IProducerNodeValidationContext context)
        {
            TrackingKeyAttribute attr = GetType().GetProperty("TrackingKey")?.GetCustomAttribute<TrackingKeyAttribute>();
            bool ownerAllowed = !(attr?.ExcludeOwner ?? false);
            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, ownerAllowed);
        }
    }
}
