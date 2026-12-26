// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LoadedObjects
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LoadedObjects
    {
        // PORTED_RVA: 0x6076de8
        public IList<AsyncOperationHandle> Handles { get; }

        // PORTED_RVA: 0x6076df0
        public List<GameObject> Objects { get; }

        // PORTED_RVA: 0x6076df8
        public LoadedObjects(AsyncOperationHandle handle, List<GameObject> objects)
        {
            Handles = new List<AsyncOperationHandle> { handle };
            Objects = objects;
        }

        // PORTED_RVA: 0x6076f58
        public void AddHandle(AsyncOperationHandle handle)
        {
            Handles.Add(handle);
        }

        // PORTED_RVA: 0x6077034
        public void AddGameObject(GameObject gameObject)
        {
            Objects.Add(gameObject);
        }
    }
}
