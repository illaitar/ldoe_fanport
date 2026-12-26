// PORTED_CLASS: Models.RewardResult.EmptyRewardResult
namespace Models.RewardResult
{
    public class EmptyRewardResult : IRewardResult
    {
        // PORTED_RVA: 0x8af3d7c
        // PORTED_RVA: 0x8af3e5c
        public static EmptyRewardResult Successul { get; } = new EmptyRewardResult(true);

        // PORTED_RVA: 0x8af3dd4
        public static EmptyRewardResult Unsuccessful { get; } = new EmptyRewardResult(false);

        // PORTED_RVA: 0x8af3e2c
        public bool Success { get; }

        // PORTED_RVA: 0x8af3e34
        private EmptyRewardResult(bool success)
        {
            Success = success;
        }
    }
}
