// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.BaitObject
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class BaitObject
    {
        public int Rate;
        public int Amount;
        public readonly global::System.Collections.Generic.List<global::System.ValueTuple<global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.BaitAvatar, int>> BaitAvatars;

        // PORTED_RVA: 0x4b0593c
        public BaitObject()
        {
            BaitAvatars = new global::System.Collections.Generic.List<global::System.ValueTuple<global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.BaitAvatar, int>>();
        }
    }
}
