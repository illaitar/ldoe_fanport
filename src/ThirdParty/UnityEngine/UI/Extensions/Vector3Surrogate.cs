// PORTED_CLASS: UnityEngine.UI.Extensions.Vector3Surrogate
using System.Runtime.Serialization;

namespace UnityEngine.UI.Extensions
{
    public sealed class Vector3Surrogate : ISerializationSurrogate
    {
        // PORTED_RVA: 0x957f41c
        public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
        {
            Vector3 vector = (Vector3)obj;
            info.AddValue("x", vector.x);
            info.AddValue("y", vector.y);
            info.AddValue("z", vector.z);
        }

        // PORTED_RVA: 0x957f510
        public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
        {
            Vector3 vector = (Vector3)obj;
            vector.x = (float)info.GetValue("x", typeof(float));
            vector.y = (float)info.GetValue("y", typeof(float));
            vector.z = (float)info.GetValue("z", typeof(float));
            obj = vector;
            return obj;
        }

        // PORTED_RVA: 0x957c188
        public Vector3Surrogate()
        {
        }
    }
}
