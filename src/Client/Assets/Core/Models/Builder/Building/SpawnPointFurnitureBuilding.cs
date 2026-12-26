// PORTED_CLASS: Assets.Core.Models.Builder.Building.SpawnPointFurnitureBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.Builder.Building
{
    public class SpawnPointFurnitureBuilding : FurnitureBuilding<SpawnPointFurnitureBuildingDescription>
    {
        // PORTED_RVA: 0x5ef4eb4
        public SpawnPointFurnitureBuilding(string id, EntityContext context, SpawnPointFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
        }

        // PORTED_RVA: 0x5ef4f2c
        public override void CreationInit()
        {
        }

        // PORTED_RVA: 0x5ef4f30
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
