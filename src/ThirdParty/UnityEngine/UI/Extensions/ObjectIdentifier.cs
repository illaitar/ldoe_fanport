// PORTED_CLASS: UnityEngine.UI.Extensions.ObjectIdentifier
using System;

namespace UnityEngine.UI.Extensions
{
    public class ObjectIdentifier : MonoBehaviour
    {
        public string prefabName;

        public string id;

        public string idParent;

        public bool dontSave;

        // PORTED_RVA: 0x957b728
        public void SetID()
        {
            id = Guid.NewGuid().ToString();
            CheckForRelatives();
        }

        // PORTED_RVA: 0x957b774
        private void CheckForRelatives()
        {
            if (transform.parent == null)
            {
                idParent = null;
                return;
            }
            ObjectIdentifier[] componentsInChildren = GetComponentsInChildren<ObjectIdentifier>();
            foreach (ObjectIdentifier objectIdentifier in componentsInChildren)
            {
                if (objectIdentifier.transform.gameObject != gameObject)
                {
                    objectIdentifier.idParent = id;
                    objectIdentifier.SetID();
                }
            }
        }

        // PORTED_RVA: 0x957b8f8
        public ObjectIdentifier()
        {
        }
    }
}
