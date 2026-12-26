// PORTED_CLASS: UnityEngine.UI.Extensions.ObjectComponent
using System;
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
    [Serializable]
    public class ObjectComponent
    {
        public string componentName;

        public Dictionary<string, object> fields;

        // PORTED_RVA: 0x957b508
        public ObjectComponent()
        {
        }
    }
}
