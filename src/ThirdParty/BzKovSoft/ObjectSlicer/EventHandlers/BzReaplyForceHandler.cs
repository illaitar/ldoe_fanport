// PORTED_CLASS: BzKovSoft.ObjectSlicer.EventHandlers.BzReaplyForceHandler
using System.Threading.Tasks;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.EventHandlers
{
    [DisallowMultipleComponent]
    public class BzReaplyForceHandler : MonoBehaviour, IBzObjectSlicedEvent
    {
        // PORTED_RVA: 0x95aaea4
        public bool OnSlice(IBzMeshSlicer meshSlicer, Plane plane, object sliceData)
        {
            return true;
        }

        // PORTED_RVA: 0x95aaeac
        public void ObjectSliced(GameObject original, GameObject[] resultObjects, BzSliceTryResult result, object sliceData)
        {
            Task task = ObjectSlicedAsync(original, result);
            for (int i = 0; i < result.resultObjects.Length; i++)
            {
                result.resultObjects[i].gameObject.GetComponent<IBzMeshSlicer>().AddTask(task);
            }
        }

        // PORTED_RVA: 0x95aafe4
        // PORTED_RVA: 0x95ab0e4
        // PORTED_RVA: 0x95ab4b4
        public async Task ObjectSlicedAsync(GameObject original, BzSliceTryResult result)
        {
            await Task.Yield();
            Rigidbody origRigid = original.GetComponent<Rigidbody>();
            if (origRigid == null)
            {
                return;
            }
            for (int i = 0; i < result.resultObjects.Length; i++)
            {
                Rigidbody rigid = result.resultObjects[i].gameObject.GetComponent<Rigidbody>();
                if (rigid != null)
                {
                    rigid.angularVelocity = origRigid.angularVelocity;
                    rigid.linearVelocity = origRigid.linearVelocity;
                }
            }
        }

        // PORTED_RVA: 0x95ab0dc
        public BzReaplyForceHandler()
        {
        }
    }
}
