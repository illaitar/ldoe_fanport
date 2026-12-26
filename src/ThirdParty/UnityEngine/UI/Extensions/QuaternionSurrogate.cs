// PORTED_CLASS: UnityEngine.UI.Extensions.QuaternionSurrogate
using System.Runtime.Serialization;

namespace UnityEngine.UI.Extensions
{
    public sealed class QuaternionSurrogate : ISerializationSurrogate
    {
        // PORTED_RVA: 0x957ee84
        public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
        {
            Quaternion quaternion = (Quaternion)obj;
            info.AddValue("x", quaternion.x);
            info.AddValue("y", quaternion.y);
            info.AddValue("z", quaternion.z);
            info.AddValue("w", quaternion.w);
        }

        // PORTED_RVA: 0x957efb0
        public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
        {
            Quaternion quaternion = (Quaternion)obj;
            quaternion.x = (float)info.GetValue("x", typeof(float));
            quaternion.y = (float)info.GetValue("y", typeof(float));
            quaternion.z = (float)info.GetValue("z", typeof(float));
            quaternion.w = (float)info.GetValue("w", typeof(float));
            obj = quaternion;
            return obj;
        }

        // PORTED_RVA: 0x957c1a0
        public QuaternionSurrogate()
        {
        }
    }
}
