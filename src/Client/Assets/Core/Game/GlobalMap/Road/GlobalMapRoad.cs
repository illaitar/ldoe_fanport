// PORTED_CLASS: Assets.Core.Game.GlobalMap.Road.GlobalMapRoad
namespace Assets.Core.Game.GlobalMap.Road
{
    public class GlobalMapRoad
    {
        private global::System.Collections.Generic.List<global::UnityEngine.Vector3> _positions;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.GlobalMap.Road.RoadSegment> _roadSegments = new global::System.Collections.Generic.List<global::Assets.Core.Game.GlobalMap.Road.RoadSegment>();
        private global::Assets.Core.Game.GlobalMap.Road.RoadSegment _currentSegment;

        // PORTED_RVA: 0x483d59c
        // PORTED_RVA: 0x483d5a4
        public float Distance { get; private set; }

        // PORTED_RVA: 0x483d5ac
        public GlobalMapRoad(global::UnityEngine.Vector3[] positions)
        {
            _positions = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(positions);
            Distance = 0f;
            for (int i = 0; i < _positions.Count - 1; i++)
            {
                global::Assets.Core.Game.GlobalMap.Road.RoadSegment segment = new global::Assets.Core.Game.GlobalMap.Road.RoadSegment(_positions[i], _positions[i + 1]);
                _roadSegments.Add(segment);
                Distance += segment.Distance;
            }
            float normalizedStart = 0f;
            global::Assets.Core.Game.GlobalMap.Road.RoadSegment prev = null;
            for (int i = 0; i < _roadSegments.Count; i++)
            {
                global::Assets.Core.Game.GlobalMap.Road.RoadSegment segment = _roadSegments[i];
                float normalizedEnd = i == _roadSegments.Count - 1 ? 1f : normalizedStart + segment.Distance / Distance;
                segment.PrevSegment = prev;
                segment.SetNormalized(normalizedStart, normalizedEnd);
                if (prev != null)
                {
                    prev.NextSegment = segment;
                }
                prev = segment;
                normalizedStart = normalizedEnd;
            }
        }

        // PORTED_RVA: 0x483da40
        public void SetCurrentSegment(float normilazedPosition)
        {
            foreach (global::Assets.Core.Game.GlobalMap.Road.RoadSegment segment in _roadSegments)
            {
                if (segment.Contains(normilazedPosition))
                {
                    _currentSegment = segment;
                }
            }
        }

        // PORTED_RVA: 0x483dbc4
        public global::UnityEngine.Vector3 GetNextPosition(float normilazedPosition)
        {
            while (!_currentSegment.Contains(normilazedPosition) && _currentSegment.NextSegment != null)
            {
                _currentSegment = _currentSegment.NextSegment;
            }
            if (_currentSegment.Contains(normilazedPosition))
            {
                return _currentSegment.GetPosition(normilazedPosition);
            }
            return _currentSegment.GetLastPosition();
        }
    }
}
