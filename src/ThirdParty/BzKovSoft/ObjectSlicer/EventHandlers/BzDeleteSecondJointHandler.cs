// PORTED_CLASS: BzKovSoft.ObjectSlicer.EventHandlers.BzDeleteSecondJointHandler
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.EventHandlers
{
    [DisallowMultipleComponent]
    public class BzDeleteSecondJointHandler : MonoBehaviour, IBzObjectSlicedEvent
    {
        // PORTED_RVA: 0x95a93e8
        public bool OnSlice(IBzMeshSlicer meshSlicer, Plane plane, object sliceData)
        {
            return true;
        }

        // PORTED_RVA: 0x95a93f0
        public void ObjectSliced(GameObject original, GameObject[] resultObjects, BzSliceTryResult result, object sliceData)
        {
            if (!original.TryGetComponent<Joint>(out Joint joint))
            {
                return;
            }
            GameObject closestObject = null;
            float minDist = float.MaxValue;
            for (int i = 0; i < result.resultObjects.Length; i++)
            {
                BzSlicerTryResultObject resObj = result.resultObjects[i];
                Mesh sharedMesh = resObj.gameObject.GetComponent<MeshFilter>().sharedMesh;
                if (sharedMesh != null)
                {
                    float sqrDist = (joint.anchor - sharedMesh.bounds.center).sqrMagnitude;
                    if (sqrDist < minDist)
                    {
                        minDist = sqrDist;
                        closestObject = resObj.gameObject;
                    }
                }
            }
            if (closestObject == null)
            {
                return;
            }
            for (int i = 0; i < resultObjects.Length; i++)
            {
                GameObject obj = resultObjects[i];
                if (obj != closestObject)
                {
                    Object.Destroy(obj.GetComponent<Joint>());
                }
            }
        }

        // PORTED_RVA: 0x95a9688
        public BzDeleteSecondJointHandler()
        {
        }
    }
}
