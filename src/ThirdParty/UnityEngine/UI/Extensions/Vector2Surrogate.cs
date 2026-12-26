// PORTED_CLASS: UnityEngine.UI.Extensions.Vector2Surrogate
using System.Runtime.Serialization;

namespace UnityEngine.UI.Extensions
{
    public sealed class Vector2Surrogate : ISerializationSurrogate
    {
        // PORTED_RVA: 0x957f1e4
        public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
        {
            Vector2 vector = (Vector2)obj;
            info.AddValue("x", vector.x);
            info.AddValue("y", vector.y);
        }

        // PORTED_RVA: 0x957f2ac
        public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
        {
            Vector2 vector = (Vector2)obj;
            vector.x = (float)info.GetValue("x", typeof(float));
            vector.y = (float)info.GetValue("y", typeof(float));
            obj = vector;
            return obj;
        }

        // PORTED_RVA: 0x957c180
        public Vector2Surrogate()
        {
        }
    }
}
