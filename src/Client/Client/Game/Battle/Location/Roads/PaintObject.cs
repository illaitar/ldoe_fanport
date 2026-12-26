using Assets.Core.Manager;
using Assets.Core.Models.Avatar;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads
{
    public class PaintObject : MonoBehaviour
    {
        public Vector2 BrushScale = new Vector2(0.1f, 0.35f);
        public Vector2 BrushStrength = new Vector2(0.4f, 0.5f);
        private GameManager _gameManager;
        private IRoadsController _roadsController;
        private TraceDescription _defaultTraceDescription;
        private TraceDescription _currentTraceDescription;
        private Vector3 _previousPosition;
        private float _repaintTrashHoldSqrDistance;
        private Vector2 _currentBrushScale;
        private Vector2 _currentBrushStrength;
        private const float _repaintTrashHoldCoef = 0.0075f;

        public void Init(IRoadsController roadsController, TraceDescription traceDescription)
        {
            _roadsController = roadsController;
            _defaultTraceDescription = traceDescription;
            _currentTraceDescription = traceDescription;
            CalcBrushParams();
        }

        public void UpdatePaintTexture()
        {
            if ((_previousPosition - transform.position).sqrMagnitude < _repaintTrashHoldSqrDistance)
            {
                return;
            }
            _previousPosition = transform.position;
            Vector3 position = transform.position + transform.forward * 0.1f;
            float brushScale = Random.Range(_currentBrushScale.x, _currentBrushScale.y);
            float brushStrength = Random.Range(_currentBrushStrength.x, _currentBrushStrength.y);
            _repaintTrashHoldSqrDistance = brushScale * brushScale * 0.0075f;
            _roadsController.DrawBrush(
                position,
                brushScale,
                brushStrength,
                _currentTraceDescription.ColorChannel,
                _currentTraceDescription.IntId,
                _currentTraceDescription.IsDestructible,
                -1d,
                _currentTraceDescription.IsCustomTextureTrace,
                _currentTraceDescription.TextureTraceIntId);
        }

        public void SetTemporaryTrace(TraceDescription newTrace)
        {
            _currentTraceDescription = newTrace;
            CalcBrushParams();
        }

        public void RestoreDefaultTrace()
        {
            _currentTraceDescription = _defaultTraceDescription;
            CalcBrushParams();
        }

        private void CalcBrushParams()
        {
            _currentBrushScale = _currentTraceDescription.GetBrushScale(BrushScale);
            _currentBrushStrength = _currentTraceDescription.GetBrushStrength(BrushStrength);
        }

        public PaintObject()
        {
        }
    }
}
