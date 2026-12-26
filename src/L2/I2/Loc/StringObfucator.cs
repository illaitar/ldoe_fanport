// PORTED_CLASS: I2.Loc.StringObfucator
using System;
using System.Text;

namespace I2.Loc
{
    public class StringObfucator
    {
        public static char[] StringObfuscatorPassword = "\u00dd\u00fabUu\u00b8C\u00c1\u00c2\u00a7*4P\u00da\u00a9-\u00e1\u00a9\u00be@T6Dl\u00b1\u00d2W\u00e2uz\u00c5m4G\u00d0\u00f3\u00d8$=\u00cdg,\u00a5Q\u00eb\u00aeiKE\u00dfr\u00a1\u00d760\u00cdt4\u00f6\u00c3~^\u00aby:\u00c8d1<Q\u00db\u00dd\u00fabUu\u00b8C\u00c1\u00c2\u00a7*4P\u00da\u00a9-\u00e1\u00a9\u00be@T6Dl\u00b1\u00d2W\u00e2uz\u00c5m4G\u00d0\u00f3\u00d8$=\u00cdg,\u00a5Q\u00eb\u00aeiKE\u00dfr\u00a1\u00d760\u00cdt4\u00f6\u00c3~^\u00aby:\u00c8d".ToCharArray();

        // PORTED_RVA: 0x8c97b6c
        static StringObfucator()
        {
        }

        // PORTED_RVA: 0x8c97710
        public static string Encode(string NormalString)
        {
            return ToBase64(XoREncode(NormalString));
        }

        // PORTED_RVA: 0x8c97a00
        public static string Decode(string ObfucatedString)
        {
            return XoREncode(FromBase64(ObfucatedString));
        }

        // PORTED_RVA: 0x8c9797c
        private static string ToBase64(string regularString)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(regularString));
        }

        // PORTED_RVA: 0x8c97ad8
        private static string FromBase64(string base64string)
        {
            byte[] array = Convert.FromBase64String(base64string);
            return Encoding.UTF8.GetString(array, 0, array.Length);
        }

        // PORTED_RVA: 0x8c977e8
        private static string XoREncode(string NormalString)
        {
            char[] password = StringObfuscatorPassword;
            char[] array = NormalString.ToCharArray();
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = (char)(array[i] ^ password[i % password.Length] ^ (((i & 1) == 0 ? 23 : 205) * i & 0xFF));
            }
            return new string(array);
        }

        // PORTED_RVA: 0x8c97b64
        public StringObfucator()
        {
        }
    }
}
