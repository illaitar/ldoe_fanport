// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderSelectorController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    [global::UnityEngine.ExecuteInEditMode]
    public class BuilderSelectorController : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.Transform BuilderContainer;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject CornersContainer;
        public global::System.Collections.Generic.List<global::UnityEngine.Transform> Corners = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
        public global::System.Collections.Generic.List<global::UnityEngine.Transform> CornersMeshes = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Vector2 Size;
        public float CornerMeshesAmplitude = 1f;
        public float CornerMeshesSpeed = 1f;
        private bool _shown;
        private float _timer;
        private global::UnityEngine.Vector2 _sizeOld;

        // PORTED_RVA: 0x4c19218
        public void Show(global::UnityEngine.Transform parent, global::UnityEngine.Vector3 offset, global::UnityEngine.Vector2 size)
        {
            CornersContainer.SetActive(true);
            Transform.SetParent(parent, false);
            Transform.localPosition = offset;
            Size = size;
            _shown = true;
        }

        // PORTED_RVA: 0x4c192b8
        public void Hide()
        {
            Transform.SetParent(BuilderContainer, false);
            CornersContainer.SetActive(false);
            _shown = false;
        }

        // PORTED_RVA: 0x4c192fc
        private void Update()
        {
            if (!_shown)
            {
                return;
            }

            _timer += global::UnityEngine.Time.deltaTime * CornerMeshesSpeed;
            if (_timer >= global::UnityEngine.Mathf.PI * 2f)
            {
                _timer -= global::UnityEngine.Mathf.PI * 2f;
            }

            float sin = global::UnityEngine.Mathf.Sin(_timer);
            foreach (global::UnityEngine.Transform cornerMesh in CornersMeshes)
            {
                cornerMesh.localPosition = new global::UnityEngine.Vector3(sin * CornerMeshesAmplitude, CornerMeshesAmplitude * 0f, sin * CornerMeshesAmplitude);
            }

            if (Size == _sizeOld)
            {
                return;
            }

            _sizeOld = Size;
            Corners[0].position = GetPosition(new global::UnityEngine.Vector3(-Size.x * 0.5f, 0f, -Size.y * 0.5f));
            Corners[0].rotation = GetRotation(global::UnityEngine.Quaternion.Euler(0f, 0f, 0f));
            Corners[1].position = GetPosition(new global::UnityEngine.Vector3(Size.x * 0.5f, 0f, -Size.y * 0.5f));
            Corners[1].rotation = GetRotation(global::UnityEngine.Quaternion.Euler(0f, -90f, 0f));
            Corners[2].position = GetPosition(new global::UnityEngine.Vector3(-Size.x * 0.5f, 0f, Size.y * 0.5f));
            Corners[2].rotation = GetRotation(global::UnityEngine.Quaternion.Euler(0f, 90f, 0f));
            Corners[3].position = GetPosition(new global::UnityEngine.Vector3(Size.x * 0.5f, 0f, Size.y * 0.5f));
            Corners[3].rotation = GetRotation(global::UnityEngine.Quaternion.Euler(0f, 180f, 0f));
        }

        // PORTED_RVA: 0x4c1972c
        private global::UnityEngine.Vector3 GetPosition(global::UnityEngine.Vector3 position)
        {
            return Transform.position + Transform.rotation * position;
        }

        // PORTED_RVA: 0x4c197b0
        private global::UnityEngine.Quaternion GetRotation(global::UnityEngine.Quaternion rotation)
        {
            return Transform.rotation * rotation;
        }

        // PORTED_RVA: 0x4c19860
        public BuilderSelectorController()
        {
        }
    }
}
