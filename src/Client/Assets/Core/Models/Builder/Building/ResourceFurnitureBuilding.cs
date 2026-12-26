// PORTED_CLASS: Assets.Core.Models.Builder.Building.ResourceFurnitureBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.Builder.Building
{
    public sealed class ResourceFurnitureBuilding : FurnitureBuilding<ResourceBuildingDescription>
    {
        // PORTED_RVA: 0x5ef3db8
        public ResourceFurnitureBuilding(string id, EntityContext context, ResourceBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
        }

        // PORTED_RVA: 0x5ef3e30
        public override void CreationInit()
        {
        }

        // PORTED_RVA: 0x5ef3e34
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeRotation(writer);
            writer.NextValue();
            SerializeCoords(writer);
            writer.WriteDictionaryEnd();
        }
    }
}
