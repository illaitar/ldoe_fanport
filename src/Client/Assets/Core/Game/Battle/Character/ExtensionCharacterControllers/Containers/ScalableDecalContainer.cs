// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.ScalableDecalContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers
{
    public class ScalableDecalContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _transform;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Vector2 _scaleOffset;

        // PORTED_RVA: 0x4bdc19c
        public void SetRadius(float radius)
        {
            _transform.localScale = new global::UnityEngine.Vector3(_scaleOffset.x * radius, 1f, _scaleOffset.y * radius);
        }

        // PORTED_RVA: 0x4bdc1c8
        public ScalableDecalContainer()
        {
        }
    }
}
