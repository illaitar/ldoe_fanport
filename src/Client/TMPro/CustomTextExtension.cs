// PORTED_CLASS: TMPro.CustomTextExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace TMPro
{
    public static class CustomTextExtension
    {
        // PORTED_RVA: 0x44ccb5c
        public static void PrepareIfNotNull(this CustomText text)
        {
            if (text != null)
            {
                text.Prepare();
            }
        }

        // PORTED_RVA: 0x44ccbd8
        public static void ReleaseIfNotNull(this CustomText text)
        {
            if (text != null)
            {
                text.Release();
            }
        }
    }
}
