// PORTED_CLASS: Assets.Core.Models.GlobalMapMovementModel.RoadPart
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.GlobalMapMovementModel
{
    public class RoadPart : ISerializableObject
    {
        public float Distanse;
        public float Speed;
        public bool IsRide;

        // PORTED_RVA: 0x5dd1220
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5dd1228
        // PORTED_RVA: 0x5dd1230
        public double TsStart { get; private set; }

        // PORTED_RVA: 0x5dd1238
        // PORTED_RVA: 0x5dd1240
        public double TsEnd { get; private set; }

        // PORTED_RVA: 0x5dd1248
        public RoadPart(IDictionary<string, object> initNode, double tsStart)
        {
            Distanse = initNode.GetFloat("distance");
            Speed = initNode.GetFloat("speed");
            IsRide = initNode.GetBool("is_ride", false);
            TsStart = tsStart;
            TsEnd = Distanse / Speed + tsStart;
        }

        // PORTED_RVA: 0x5dd133c
        public RoadPart(float distanse, float speed, bool isRide, double tsStart)
        {
            Distanse = distanse;
            Speed = speed;
            IsRide = isRide;
            TsStart = tsStart;
            TsEnd = distanse / speed + tsStart;
        }

        // PORTED_RVA: 0x5dd1394
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("distance", Distanse);
            writer.NextValue();
            writer.WriteKeyValue("speed", Speed);
            writer.NextValue();
            writer.WriteKeyValue("is_ride", IsRide);
            writer.WriteDictionaryEnd();
        }
    }
}
