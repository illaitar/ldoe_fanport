// PORTED_CLASS: Assets.Core.Models.Builder.Building.JunkFurnitureBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.Builder.Building
{
    public class JunkFurnitureBuilding : FurnitureBuilding<JunkFurnitureBuildingDescription>
    {
        // PORTED_RVA: 0x5eeecb4
        public JunkFurnitureBuilding(string id, EntityContext context, JunkFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
        }

        // PORTED_RVA: 0x5eeed2c
        public override void CreationInit()
        {
        }

        // PORTED_RVA: 0x5eeed30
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
