// PORTED_CLASS: Assets.Core.Models.Builder.Building.DecorationFurnitureBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.Builder.Building
{
    public class DecorationFurnitureBuilding : FurnitureBuilding<DecorationFurnitureBuildingDescription>
    {
        // PORTED_RVA: 0x5eea648
        public DecorationFurnitureBuilding(string id, EntityContext context, DecorationFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
        }

        // PORTED_RVA: 0x5eea6c0
        public override void CreationInit()
        {
        }

        // PORTED_RVA: 0x5eea6c4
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
