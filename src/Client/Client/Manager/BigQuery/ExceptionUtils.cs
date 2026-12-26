// PORTED_CLASS: Client.Manager.BigQuery.ExceptionUtils
using System;

namespace Client.Manager.BigQuery
{
    public static class ExceptionUtils
    {
        // PORTED_RVA: 0x4ea9bcc
        public static CompactException ExtractExceptionCompact(this Exception exception)
        {
            if (exception == null)
            {
                return new CompactException(string.Empty, string.Empty);
            }

            return new CompactException(exception.TargetSite?.Name ?? string.Empty, exception.GetType().Name);
        }
    }
}
