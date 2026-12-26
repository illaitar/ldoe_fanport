// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.DestroyableByTransportLyingObjectContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class DestroyableByTransportLyingObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Client.Game.Battle.Location.Generation.LyingObjects.Destruction.IDestroyableByTransport, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationIntDataItemObjectContainer
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Events.UnityEvent<global::Client.Game.Battle.Location.Generation.LyingObjects.Destruction.DestructionData> _destructionEvent;

        // PORTED_RVA: 0x4aee630
        [field: global::UnityEngine.SerializeField]
        public global::Client.Game.Battle.Location.Generation.LyingObjects.Destruction.TransportDestructionControllerBase DestructionController { get; private set; }

        // PORTED_RVA: 0x4aee640
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateElementBase InitState { get; private set; }

        // PORTED_RVA: 0x4aee650
        public void InitLocationIntDataItem(int hp)
        {
            if (InitState != null)
            {
                InitState.State = hp < 1 ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4aee6f4
        public void UpdateLocationIntDataItem(int oldValue, int newValue, float delay)
        {
        }

        // PORTED_RVA: 0x4aee6f8
        public global::UnityEngine.Events.UnityEvent<global::Client.Game.Battle.Location.Generation.LyingObjects.Destruction.DestructionData> GetDestructionEvent()
        {
            return _destructionEvent;
        }

        // PORTED_RVA: 0x4aee700
        public DestroyableByTransportLyingObjectContainer()
        {
        }
    }
}
