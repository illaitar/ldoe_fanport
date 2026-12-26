// PORTED_CLASS: UnityEngine.UI.Extensions.ColorSurrogate
using System.Runtime.Serialization;

namespace UnityEngine.UI.Extensions
{
    public sealed class ColorSurrogate : ISerializationSurrogate
    {
        // PORTED_RVA: 0x957eb24
        public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
        {
            Color color = (Color)obj;
            info.AddValue("r", color.r);
            info.AddValue("g", color.g);
            info.AddValue("b", color.b);
            info.AddValue("a", color.a);
        }

        // PORTED_RVA: 0x957ec50
        public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
        {
            Color color = (Color)obj;
            color.r = (float)info.GetValue("r", typeof(float));
            color.g = (float)info.GetValue("g", typeof(float));
            color.b = (float)info.GetValue("b", typeof(float));
            color.a = (float)info.GetValue("a", typeof(float));
            obj = color;
            return obj;
        }

        // PORTED_RVA: 0x957c198
        public ColorSurrogate()
        {
        }
    }
}
