// PORTED_CLASS: Assets.Core.Models.Property.ActualVector3Property
using System;
using UnityEngine;

namespace Assets.Core.Models.Property
{
    public class ActualVector3Property : Vector3Property
    {
        // PORTED_RVA: 0x5c7f5e4
        // PORTED_RVA: 0x5c7f694
        public event Func<Vector3> UpdateProperty;

        // PORTED_RVA: 0x5c7f744
        public ActualVector3Property(Vector3 value) : base(value)
        {
        }

        // PORTED_RVA: 0x5c7f7d0
        protected override void OnGetValue()
        {
            if (UpdateProperty != null)
            {
                _value = UpdateProperty();
            }
        }
    }
}
