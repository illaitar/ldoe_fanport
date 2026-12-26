// PORTED_CLASS: Assets.Core.Models.Builder.Building.BushFurnitureBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.Builder.Building
{
    public class BushFurnitureBuilding : FurnitureBuilding<BushBuildingDescription>
    {
        // PORTED_RVA: 0x5ee850c
        public BushFurnitureBuilding(string id, EntityContext context, BushBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
        }

        // PORTED_RVA: 0x5ee8584
        public override void CreationInit()
        {
        }

        // PORTED_RVA: 0x5ee8588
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
