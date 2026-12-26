// PORTED_CLASS: Assets.Core.Any.BaseCurvedLineRenderer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Any
{
    public abstract class BaseCurvedLineRenderer : MonoBehaviour
    {
        [SerializeField]
        private LineRenderer _lineRenderer;
        [SerializeField]
        private List<Transform> _drawPoints;
        [SerializeField]
        private float _segmentLength;
        [SerializeField]
        private int _lineSortingOrder;

        // PORTED_RVA: 0x53173ec
        public void Generate()
        {
            List<Vector3> keyPoints = new List<Vector3>(_drawPoints.Count);
            foreach (Transform drawPoint in _drawPoints)
            {
                keyPoints.Add(drawPoint.position);
            }

            SmoothLine(keyPoints);
        }

        // PORTED_RVA: 0x5317604
        private void SmoothLine(List<Vector3> keyPoints)
        {
            List<Vector3> points = GeneratePoints(keyPoints, _segmentLength);
            _lineRenderer.positionCount = points.Count;
            _lineRenderer.SetPositions(points.ToArray());
            _lineRenderer.sortingOrder = _lineSortingOrder;
        }

        protected abstract List<Vector3> GeneratePoints(List<Vector3> keyPoints, float step);

        // PORTED_RVA: 0x53176c8
        protected BaseCurvedLineRenderer()
        {
        }
    }
}
