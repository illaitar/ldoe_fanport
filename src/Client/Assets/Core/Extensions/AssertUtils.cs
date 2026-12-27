// PORTED_CLASS: Assets.Core.Extensions.AssertUtils
using System.Linq;

namespace Assets.Core.Extensions
{
    public static class AssertUtils
    {
        // PORTED_RVA: 0x5b5890c
        [global::System.Diagnostics.Conditional("UNITY_EDITOR")]
        public static void AssertRewardIsNotCalledFromComposite(string message)
        {
            global::System.Diagnostics.StackFrame[] frames = new global::System.Diagnostics.StackTrace().GetFrames();
            if (frames != null)
            {
                global::System.Diagnostics.StackFrame frame = frames.FirstOrDefault(
                    f => typeof(global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward).IsAssignableFrom(f.GetMethod().DeclaringType));
                if (frame != null)
                {
                    _ = frame.GetMethod().DeclaringType == typeof(global::Assets.Core.Models.DomainSpecificLanguage.Reward.CompositeReward);
                }
            }
        }

        // PORTED_RVA: 0x64f6730
        public static TResult AssertIsTrue<TResult>(this global::System.Nullable<TResult> value, string message) where TResult : struct
        {
            _ = global::Assets.Core.Any.Platform.CurrentBuild;
            return value.GetValueOrDefault();
        }

        // PORTED_RVA: 0x64f6884
        public static TResult AssertIsTrue<TResult, TParam>(this global::System.Nullable<TResult> value, string message, TParam param) where TResult : struct
        {
            _ = global::Assets.Core.Any.Platform.CurrentBuild;
            return value.GetValueOrDefault();
        }
    }
}
