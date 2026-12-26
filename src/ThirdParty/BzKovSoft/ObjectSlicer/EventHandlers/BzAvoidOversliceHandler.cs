// PORTED_CLASS: BzKovSoft.ObjectSlicer.EventHandlers.BzAvoidOversliceHandler
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.EventHandlers
{
    [DisallowMultipleComponent]
    public class BzAvoidOversliceHandler : MonoBehaviour, IBzObjectSlicedEvent
    {
        [HideInInspector]
        [SerializeField]
        private float _lastSliceTime = float.MinValue;
        [SerializeField]
        private int _maxSliceCount = 3;
        public float delayBetweenSlices = 1f;

        // PORTED_RVA: 0x95a92c4
        public bool OnSlice(IBzMeshSlicer meshSlicer, Plane plane, object sliceData)
        {
            if (_maxSliceCount == 0)
            {
                return false;
            }
            float currentTime = Time.time;
            if (_lastSliceTime + delayBetweenSlices > currentTime)
            {
                return false;
            }
            _lastSliceTime = currentTime;
            return true;
        }

        // PORTED_RVA: 0x95a9310
        public void ObjectSliced(GameObject original, GameObject[] resultObjects, BzSliceTryResult result, object sliceData)
        {
            _maxSliceCount--;
            for (int i = 0; i < result.resultObjects.Length; i++)
            {
                result.resultObjects[i].gameObject.GetComponent<BzAvoidOversliceHandler>()._maxSliceCount = _maxSliceCount;
            }
        }

        // PORTED_RVA: 0x95a93cc
        public BzAvoidOversliceHandler()
        {
        }
    }
}
