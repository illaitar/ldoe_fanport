// PORTED_CLASS: Assets.Core.Manager.Payments.IBehaviourCompleteData`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Manager.Payments
{
    public interface IBehaviourCompleteData<T> where T : global::System.Enum
    {
        (bool completed, T nextStateId) CompleteData { get; }
    }
}
