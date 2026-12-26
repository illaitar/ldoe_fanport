// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ChestViewStateSlot
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    [global::System.Serializable]
    public class ChestViewStateSlot
    {
        private global::Assets.Core.Game.Battle.Builder.RenderersContainer _renderersContainer;
        private string _poolObjectId;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Vector3 _position;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Vector3 _rotation;

        // PORTED_RVA: 0x4c232c8
        public bool IsEmpty => _renderersContainer == null && string.IsNullOrEmpty(_poolObjectId);

        // PORTED_RVA: 0x4c23784
        public global::Assets.Core.Game.Battle.Builder.RenderersContainer RenderersContainer => _renderersContainer;

        // PORTED_RVA: 0x4c2378c
        public string PoolObjectId => _poolObjectId;

        // PORTED_RVA: 0x4c23794
        public global::System.Collections.Generic.List<global::UnityEngine.Renderer> Renderers => _renderersContainer.Renderers;

        // PORTED_RVA: 0x4c2316c
        public void SetPrefab(global::Assets.Core.Game.Battle.Builder.RenderersContainer renderersContainer, string poolObjectId)
        {
            _renderersContainer = renderersContainer;
            _poolObjectId = poolObjectId;
            _renderersContainer.transform.localPosition = _position;
            _renderersContainer.transform.localRotation = global::UnityEngine.Quaternion.Euler(_rotation);
        }

        // PORTED_RVA: 0x4c23348
        public void Clear()
        {
            _renderersContainer = null;
            _poolObjectId = string.Empty;
        }

        // PORTED_RVA: 0x4c237ac
        public ChestViewStateSlot()
        {
        }
    }
}
