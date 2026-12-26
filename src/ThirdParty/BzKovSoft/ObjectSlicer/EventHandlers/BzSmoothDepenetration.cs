// PORTED_CLASS: BzKovSoft.ObjectSlicer.EventHandlers.BzSmoothDepenetration
using System.Threading.Tasks;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.EventHandlers
{
    [DisallowMultipleComponent]
    public class BzSmoothDepenetration : MonoBehaviour, IBzObjectSlicedEvent
    {
        private struct ObjectItem
        {
            public GameObject result;
            public Rigidbody[] rigids;
            public float[] maxVelocities;
        }

        // PORTED_RVA: 0x95ab51c
        public bool OnSlice(IBzMeshSlicer meshSlicer, Plane plane, object sliceData)
        {
            return true;
        }

        // PORTED_RVA: 0x95ab524
        public void ObjectSliced(GameObject original, GameObject[] resultObjects, BzSliceTryResult result, object sliceData)
        {
            Task task = ObjectSlicedAsync(result);
            for (int i = 0; i < result.resultObjects.Length; i++)
            {
                result.resultObjects[i].gameObject.GetComponent<IBzMeshSlicer>().AddTask(task);
            }
        }

        // PORTED_RVA: 0x95ab654
        // PORTED_RVA: 0x95ab738
        // PORTED_RVA: 0x95abd08
        public async Task ObjectSlicedAsync(BzSliceTryResult result)
        {
            ObjectItem[] items = new ObjectItem[result.resultObjects.Length];
            for (int i = 0; i < result.resultObjects.Length; i++)
            {
                ObjectItem item = default(ObjectItem);
                item.result = result.resultObjects[i].gameObject;
                item.rigids = item.result.GetComponentsInChildren<Rigidbody>();
                item.maxVelocities = new float[item.rigids.Length];
                for (int j = 0; j < item.rigids.Length; j++)
                {
                    Rigidbody rigid = item.rigids[j];
                    item.maxVelocities[j] = rigid.maxDepenetrationVelocity;
                    rigid.maxDepenetrationVelocity = 0.1f;
                }
                items[i] = item;
            }
            await Task.Delay(1000);
            for (int i = 0; i < items.Length; i++)
            {
                ObjectItem item = items[i];
                for (int j = 0; j < item.rigids.Length; j++)
                {
                    Rigidbody rigid = item.rigids[j];
                    if (rigid != null)
                    {
                        rigid.maxDepenetrationVelocity = item.maxVelocities[j];
                    }
                }
            }
        }

        // PORTED_RVA: 0x95ab730
        public BzSmoothDepenetration()
        {
        }
    }
}
