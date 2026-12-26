// PORTED_CLASS: I2.Loc.LanguageData
using System;

namespace I2.Loc
{
    [Serializable]
    public class LanguageData
    {
        public string Name;
        public string Code;
        public byte Flags;

        [NonSerialized]
        public bool Compressed;

        // PORTED_RVA: 0x8c7969c
        public bool IsEnabled()
        {
            return (Flags & (byte)eLanguageDataFlags.DISABLED) == 0;
        }

        // PORTED_RVA: 0x8c796ac
        public void SetEnabled(bool bEnabled)
        {
            if (bEnabled)
            {
                Flags = (byte)(Flags & ~(byte)eLanguageDataFlags.DISABLED);
            }
            else
            {
                Flags = (byte)(Flags | (byte)eLanguageDataFlags.DISABLED);
            }
        }

        // PORTED_RVA: 0x8c68368
        public bool IsLoaded()
        {
            return (Flags & (byte)eLanguageDataFlags.NOT_LOADED) == 0;
        }

        // PORTED_RVA: 0x8c796c4
        public bool CanBeUnloaded()
        {
            return (Flags & (byte)eLanguageDataFlags.KEEP_LOADED) == 0;
        }

        // PORTED_RVA: 0x8c796d4
        public void SetLoaded(bool loaded)
        {
            if (loaded)
            {
                Flags = (byte)(Flags & ~(byte)eLanguageDataFlags.NOT_LOADED);
            }
            else
            {
                Flags = (byte)(Flags | (byte)eLanguageDataFlags.NOT_LOADED);
            }
        }

        // PORTED_RVA: 0x8c796f4
        public void SetCanBeUnLoaded(bool allowUnloading)
        {
            if (allowUnloading)
            {
                Flags = (byte)(Flags & ~(byte)eLanguageDataFlags.KEEP_LOADED);
            }
            else
            {
                Flags = (byte)(Flags | (byte)eLanguageDataFlags.KEEP_LOADED);
            }
        }

        // PORTED_RVA: 0x8c79714
        public LanguageData()
        {
        }
    }
}
