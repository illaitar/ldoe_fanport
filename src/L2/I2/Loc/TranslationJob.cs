// PORTED_CLASS: I2.Loc.TranslationJob

using System;

namespace I2.Loc
{
    public class TranslationJob : IDisposable
    {
        public enum eJobState
        {
            Running = 0,
            Succeeded = 1,
            Failed = 2
        }

        public eJobState mJobState;

        // PORTED_RVA: 0x8c77cc0
        public virtual eJobState GetState()
        {
            return mJobState;
        }

        // PORTED_RVA: 0x8c77cc8
        public virtual void Dispose()
        {
        }

        // PORTED_RVA: 0x8c77ccc
        public TranslationJob()
        {
        }
    }
}
