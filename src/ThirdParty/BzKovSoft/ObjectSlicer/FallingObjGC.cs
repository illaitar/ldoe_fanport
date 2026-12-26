// PORTED_CLASS: BzKovSoft.ObjectSlicer.FallingObjGC
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public class FallingObjGC : MonoBehaviour
    {
        [SerializeField]
        private bool _enableLog = true;

        [SerializeField]
        private int _delaySec = 10;

        [SerializeField]
        private float _minPosY = -10f;

        private float _nextTime;

        // PORTED_RVA: 0x959fb74
        private void Update()
        {
            if (Time.time < _nextTime)
            {
                return;
            }
            _nextTime = Time.time + (float)_delaySec;
            Object[] array = Resources.FindObjectsOfTypeAll(typeof(BzSliceableBase));
            for (int i = 0; i < array.Length; i++)
            {
                GameObject gameObject = ((BzSliceableBase)array[i]).gameObject;
                if (gameObject.transform.position.y < _minPosY)
                {
                    if (_enableLog)
                    {
                        Debug.Log("Destroyed by GC: " + gameObject.name);
                    }
                    Object.Destroy(gameObject);
                }
            }
        }

        // PORTED_RVA: 0x959fd84
        public FallingObjGC()
        {
        }
    }
}
