// PORTED_CLASS: Assets.Core.Models.Builder.Building.TrapFurnitureBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.Builder.Building
{
    public class TrapFurnitureBuilding : FurnitureBuilding<TrapFurnitureBuildingDescription>
    {
        // PORTED_RVA: 0x5ef51f0
        public TrapFurnitureBuilding(string id, EntityContext context, TrapFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
        }

        // PORTED_RVA: 0x5ef5268
        public override void CreationInit()
        {
        }

        // PORTED_RVA: 0x5ef526c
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
