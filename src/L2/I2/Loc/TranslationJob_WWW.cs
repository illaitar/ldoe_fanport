// PORTED_CLASS: I2.Loc.TranslationJob_WWW

using UnityEngine.Networking;

namespace I2.Loc
{
    public class TranslationJob_WWW : TranslationJob
    {
        public UnityWebRequest www;

        // PORTED_RVA: 0x8c77cd4
        public override void Dispose()
        {
            if (www != null)
            {
                www.Dispose();
            }
            www = null;
        }

        // PORTED_RVA: 0x8c77d00
        public TranslationJob_WWW()
        {
        }
    }
}
