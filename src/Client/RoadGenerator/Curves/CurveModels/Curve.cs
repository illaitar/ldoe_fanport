// PORTED_CLASS: RoadGenerator.Curves.CurveModels.Curve
using System.Collections.Generic;
using UnityEngine;

namespace RoadGenerator.Curves.CurveModels
{
    public abstract class Curve
    {
        public int Density;
        public bool IsLeft;
        protected List<Vector3> _controlPoints;
        protected List<Vector3> _curvePoints;
        protected List<float> _distances;

        public List<Vector3> ControlPoints
        {
            // PORTED_RVA: 0x544c404
            get => _controlPoints;
        }

        public List<Vector3> Points
        {
            // PORTED_RVA: 0x544c40c
            get => _curvePoints;
        }

        public float Length
        {
            // PORTED_RVA: 0x543e110
            get => _distances[_distances.Count - 1];
        }

        public float DistancesSize
        {
            // PORTED_RVA: 0x544c478
            get => _distances.Count;
        }

        // PORTED_RVA: 0x54418f4
        public float GetDistance(int index)
        {
            return _distances[index];
        }

        // PORTED_RVA: 0x544c414
        public float GetLength()
        {
            return _distances[_distances.Count - 2];
        }

        // PORTED_RVA: 0x5444e30
        protected Curve(List<Vector3> controlPoints, int density)
        {
            _controlPoints = controlPoints;
            Density = density;
            int capacity = controlPoints.Count * density;
            _curvePoints = new List<Vector3>(capacity);
            _distances = new List<float>(capacity);
            if (controlPoints.Count == 2)
            {
                GenerateLinearPoints(controlPoints[0], controlPoints[1]);
            }
        }

        protected abstract void GenerateCurve(List<Vector3> controlPoints);

        // PORTED_RVA: 0x544c4c4
        protected void GenerateLinearPoints(Vector3 start, Vector3 end)
        {
            for (int i = 1; i <= Density; i++)
            {
                float t = (float)i / (float)Density;
                AddCurvePoints(Vector3.Lerp(start, end, t));
            }
        }

        // PORTED_RVA: 0x544c57c
        public float GetAllDistances()
        {
            float num = 0f;
            foreach (float distance in _distances)
            {
                num += distance;
            }
            return num;
        }

        // PORTED_RVA: 0x544c6a8
        public virtual List<Vector3> StripPoints()
        {
            return _curvePoints;
        }

        // PORTED_RVA: 0x544bf7c
        protected void AddCurvePoints(Vector3 position)
        {
            float item = (_curvePoints.Count > 0)
                ? (_distances[_distances.Count - 1] + Vector3.Distance(_curvePoints[_curvePoints.Count - 1], position))
                : 0f;
            _distances.Add(item);
            _curvePoints.Add(position);
        }

        // PORTED_RVA: 0x544c6b0
        protected Vector3[] GenerateLinearSegment(Vector3 start, Vector3 end)
        {
            Vector3[] array = new Vector3[Density];
            for (int i = 0; i < Density; i++)
            {
                float t = (float)(i + 1) / (float)Density;
                array[i] = Vector3.Lerp(start, end, t);
            }
            return array;
        }
    }
}
