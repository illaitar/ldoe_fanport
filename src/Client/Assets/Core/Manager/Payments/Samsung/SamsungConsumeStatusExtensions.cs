// PORTED_CLASS: Assets.Core.Manager.Payments.Samsung.SamsungConsumeStatusExtensions
namespace Assets.Core.Manager.Payments.Samsung
{
    public static class SamsungConsumeStatusExtensions
    {
        // PORTED_RVA: 0x580d18c
        public static SamsungConsumeStatus ToSamsungConsumeStatus(this int statusCode)
        {
            return (SamsungConsumeStatus)statusCode;
        }

        // PORTED_RVA: 0x580d190
        public static bool IsConsumed(this SamsungConsumeStatus status)
        {
            return status == SamsungConsumeStatus.Success || status == SamsungConsumeStatus.AlreadyConsumed;
        }
    }
}
