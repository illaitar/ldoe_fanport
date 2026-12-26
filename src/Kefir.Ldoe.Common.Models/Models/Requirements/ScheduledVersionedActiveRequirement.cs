// PORTED_CLASS: Models.Requirements.ScheduledVersionedActiveRequirement
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Resource;
using Models.Resources;
using Models.Rewards;

namespace Models.Requirements
{
    public class ScheduledVersionedActiveRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8af9684
        public string ResourceId { get; }

        // PORTED_RVA: 0x8ad4b04
        public ScheduledVersionedActiveRequirement(IDescriptionReader reader)
            : base(reader)
        {
            ResourceId = reader.GetNode("resource").AsString();
        }

        // PORTED_RVA: 0x8af968c
        public override bool Check(IEntityContext context)
        {
            if (context.Entity.Get<ICollectionModel<IResource>>("resources").TryGetValue(ResourceId, out IResource resource))
            {
                return resource is IScheduledVersionedResource scheduled && scheduled.IsActive;
            }
            context.Entity.Context.Loggers.Get("ScheduledVersionedActiveRequirement").Warning("Resource '" + ResourceId + "' is not exist");
            return false;
        }
    }
}
