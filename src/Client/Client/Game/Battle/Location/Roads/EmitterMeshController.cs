using Assets.Core.Any;
using Client.Game.Battle.Location.Roads.Grid;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads
{
    public class EmitterMeshController : BaseCoreController
    {
        private readonly RoadsGrid _roadsGrid;
        private readonly Camera _camera;
        private readonly GameObject _particleObject;
        private readonly byte _channelMask;
        private readonly Vector3 _offscreenPosition = new Vector3(0f, 1000f, 0f);
        private readonly int _channelMaskPropertyId = Shader.PropertyToID("_CoverageMask");
        private readonly Color32 _clearColor;
        private readonly Color32 _whiteColor;
        private Vector2Int _rectExtents;
        private Mesh _emitterMesh;
        private Vector3[] _vertices;
        private Color32[] _colors;

        public EmitterMeshController(RoadsGrid roadsGrid, Camera camera, GameObject particleObject, byte channelMask)
        {
            _roadsGrid = roadsGrid;
            _camera = camera;
            _particleObject = particleObject;
            _channelMask = channelMask;
            _clearColor = Color.clear;
            _whiteColor = Color.white;
            Shader.SetGlobalVector(_channelMaskPropertyId, new Vector4(
                (_channelMask & 1) != 0 ? 1f : 0f,
                (_channelMask & 2) != 0 ? 1f : 0f,
                (_channelMask & 4) != 0 ? 1f : 0f,
                (_channelMask & 8) != 0 ? 1f : 0f));
        }

        protected override void OnActivate()
        {
            _rectExtents = _roadsGrid.CalculateViewExtents(_camera, 1);
            GenerateMesh();
            PrepareParticleSystem(_particleObject);
        }

        public void UpdateTargetPosition(Vector3 position)
        {
            int index = _roadsGrid.GetNearestIndex1D(position);
            UpdateEmitterMeshVertices(index);
        }

        private void GenerateMesh()
        {
            Vector2Int size = _rectExtents * 2 + Vector2Int.one;
            int count = size.x * size.y;
            _vertices = new Vector3[count];
            _colors = new Color32[count];
            for (int i = 0; i < _vertices.Length; i++)
            {
                _vertices[i] = _offscreenPosition;
                _colors[i] = Color.clear;
            }
            _emitterMesh = new Mesh
            {
                name = "gridMesh",
                vertices = _vertices,
                colors32 = _colors
            };
        }

        private void PrepareParticleSystem(GameObject particleObject)
        {
            foreach (ParticleSystem ps in particleObject.GetComponentsInChildren<ParticleSystem>())
            {
                PrepareParticleSystem(ps);
            }
        }

        private void PrepareParticleSystem(ParticleSystem particleSystem)
        {
            ParticleSystem.ShapeModule shape = particleSystem.shape;
            shape.shapeType = ParticleSystemShapeType.Mesh;
            shape.mesh = _emitterMesh;
            shape.useMeshColors = true;
        }

        private void ReleaseParticleSystemMeshes(GameObject particleObject)
        {
            foreach (ParticleSystem ps in particleObject.GetComponentsInChildren<ParticleSystem>())
            {
                ParticleSystem.ShapeModule shape = ps.shape;
                if (shape.mesh == _emitterMesh)
                {
                    shape.mesh = null;
                }
            }
        }

        private void UpdateEmitterMeshVertices(int index)
        {
            int gridWidth = _roadsGrid.GridSize.x;
            int gridHeight = _roadsGrid.GridSize.y;
            int centerY = gridWidth != 0 ? index / gridWidth : 0;
            int centerX = index - centerY * gridWidth;
            int vertexIndex = 0;
            for (int dy = -_rectExtents.y; dy <= _rectExtents.y; dy++)
            {
                for (int dx = -_rectExtents.x; dx <= _rectExtents.x; dx++)
                {
                    if (vertexIndex < _vertices.Length)
                    {
                        int x = centerX + dx;
                        int y = centerY + dy;
                        if (x >= 0 && x < gridWidth && y >= 0 && y < gridHeight)
                        {
                            int cellIndex = y * gridWidth + x;
                            if (_roadsGrid[cellIndex].IsChannelsBusy(_channelMask))
                            {
                                _vertices[vertexIndex] = _roadsGrid[cellIndex].Position;
                                _colors[vertexIndex] = _whiteColor;
                            }
                            else
                            {
                                _vertices[vertexIndex] = _offscreenPosition;
                                _colors[vertexIndex] = _clearColor;
                            }
                        }
                        else
                        {
                            _vertices[vertexIndex] = _offscreenPosition;
                            _colors[vertexIndex] = _clearColor;
                        }
                    }
                    vertexIndex++;
                }
            }
            _emitterMesh.vertices = _vertices;
            _emitterMesh.colors32 = _colors;
        }

        protected override void OnDeactivate()
        {
            if (_particleObject != null)
            {
                ReleaseParticleSystemMeshes(_particleObject);
                Object.Destroy(_particleObject);
            }
            if (_emitterMesh != null)
            {
                Object.Destroy(_emitterMesh);
                _emitterMesh = null;
            }
        }
    }
}
