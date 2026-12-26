// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers.CornersAnimatorComponent
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers
{
    public class CornersAnimatorComponent : MonoBehaviour
    {
        [Serializable]
        public struct Settings
        {
            public string Id;
            public PipeTypes PipeTypes;
        }

        public Transform Transform;
        [Space]
        public GameObject CornersContainer;
        public List<Transform> Corners = new List<Transform>();
        public List<Transform> CornersMeshes = new List<Transform>();
        [Space]
        public Vector2 Size;
        public float CornerMeshesAmplitude = 1f;
        public float CornerMeshesSpeed = 1f;
        [Space]
        public List<Settings> PipesSettings;
        private bool _shown;
        private float _timer;
        private Vector2 _sizeOld;
        private IDictionary<string, PipeTypes> _pipesSettings = new Dictionary<string, PipeTypes>();

        // PORTED_RVA: 0x5d2a574
        private void Start()
        {
            foreach (Settings settings in PipesSettings)
            {
                _pipesSettings.Add(settings.Id, settings.PipeTypes);
            }
        }

        // PORTED_RVA: 0x5d2a728
        public void Show(Vector3 position, PipeType pipeType, string pipesViewSupplyId)
        {
            if (_pipesSettings.TryGetValue(pipesViewSupplyId, out PipeTypes pipeTypes))
            {
                PipeSettings settings = pipeTypes.GetPipeSettings(pipeType);
                Size = settings.SelectorSize;
                CornersContainer.SetActive(true);
                Transform.position = position + settings.SelectorOffset;
                _shown = true;
            }
        }

        // PORTED_RVA: 0x5d2a878
        public void Hide()
        {
            CornersContainer.SetActive(false);
            _shown = false;
        }

        // PORTED_RVA: 0x5d2a8a4
        private void Update()
        {
            if (!_shown)
            {
                return;
            }

            _timer += Time.deltaTime * CornerMeshesSpeed;
            if (_timer >= Mathf.PI * 2f)
            {
                _timer -= Mathf.PI * 2f;
            }

            float sin = Mathf.Sin(_timer);
            foreach (Transform mesh in CornersMeshes)
            {
                mesh.localPosition = new Vector3(sin, 0f, sin) * CornerMeshesAmplitude;
            }

            if (Size == _sizeOld)
            {
                return;
            }

            _sizeOld = Size;
            Corners[0].position = GetPosition(new Vector3(-0.5f * Size.x, 0f, -0.5f * Size.y));
            Corners[0].rotation = GetRotation(Quaternion.Euler(new Vector3(0f, 0f, 0f)));
            Corners[1].position = GetPosition(new Vector3(0.5f * Size.x, 0f, -0.5f * Size.y));
            Corners[1].rotation = GetRotation(Quaternion.Euler(new Vector3(0f, -90f, 0f)));
            Corners[2].position = GetPosition(new Vector3(-0.5f * Size.x, 0f, 0.5f * Size.y));
            Corners[2].rotation = GetRotation(Quaternion.Euler(new Vector3(0f, 90f, 0f)));
            Corners[3].position = GetPosition(new Vector3(0.5f * Size.x, 0f, 0.5f * Size.y));
            Corners[3].rotation = GetRotation(Quaternion.Euler(new Vector3(0f, 180f, 0f)));
        }

        // PORTED_RVA: 0x5d2acd4
        private Vector3 GetPosition(Vector3 position)
        {
            return Transform.position + Transform.rotation * position;
        }

        // PORTED_RVA: 0x5d2ad58
        private Quaternion GetRotation(Quaternion rotation)
        {
            return Transform.rotation * rotation;
        }

        // PORTED_RVA: 0x5d2ae08
        public CornersAnimatorComponent()
        {
        }
    }
}
