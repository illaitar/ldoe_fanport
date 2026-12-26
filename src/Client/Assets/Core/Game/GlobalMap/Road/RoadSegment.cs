// PORTED_CLASS: Assets.Core.Game.GlobalMap.Road.RoadSegment
namespace Assets.Core.Game.GlobalMap.Road
{
    public class RoadSegment
    {
        private float _startNormalized;
        private float _endNormalized;
        private float _distanceNormalized;
        private float _rate;
        private readonly global::UnityEngine.Vector3 _startPoint;
        private readonly global::UnityEngine.Vector3 _endPoint;
        private readonly global::UnityEngine.Vector3 _direction;

        // PORTED_RVA: 0x483e5f8
        // PORTED_RVA: 0x483e600
        public global::Assets.Core.Game.GlobalMap.Road.RoadSegment NextSegment { get; set; }

        // PORTED_RVA: 0x483e608
        // PORTED_RVA: 0x483e610
        public global::Assets.Core.Game.GlobalMap.Road.RoadSegment PrevSegment { get; set; }

        // PORTED_RVA: 0x483e618
        // PORTED_RVA: 0x483e620
        public float Distance { get; private set; }

        // PORTED_RVA: 0x483d8d8
        public RoadSegment(global::UnityEngine.Vector3 startPoint, global::UnityEngine.Vector3 endPoint)
        {
            _startPoint = startPoint;
            _endPoint = endPoint;
            global::UnityEngine.Vector3 delta = endPoint - startPoint;
            Distance = delta.magnitude;
            _direction = delta.normalized;
        }

        // PORTED_RVA: 0x483da28
        public void SetNormalized(float startNormalized, float endNormalized)
        {
            _startNormalized = startNormalized;
            _endNormalized = endNormalized;
            _distanceNormalized = endNormalized - startNormalized;
            _rate = Distance / _distanceNormalized;
        }

        // PORTED_RVA: 0x483dc5c
        public global::UnityEngine.Vector3 GetPosition(float normalizedPosition)
        {
            return _startPoint + _direction * ((normalizedPosition - _startNormalized) * _rate);
        }

        // PORTED_RVA: 0x483e628
        public global::UnityEngine.Vector3 GetLastPosition()
        {
            return _endPoint;
        }

        // PORTED_RVA: 0x483dba0
        public bool Contains(float normilazedPosition)
        {
            return normilazedPosition >= _startNormalized && normilazedPosition <= _endNormalized;
        }
    }
}
