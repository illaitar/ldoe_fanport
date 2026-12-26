// PORTED_CLASS: Client.Game.Battle.Transport.DynamicParams.TransportDynamicParametersBase
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Client.Game.Battle.Transport.DynamicParams
{
    public abstract class TransportDynamicParametersBase : ITransportDynamicParameters
    {
        // PORTED_RVA: 0x525205c
        // PORTED_RVA: 0x525210c
        public event Action<ITransportDynamicParameters> OnParametersChanged;

        public abstract bool IsAccelerating();
        public abstract bool IsReverseEngine();
        public abstract bool IsMove();
        public abstract float GetMaxAbsTorque();
        public abstract Vector3 GetClosestPoint(Vector3 point);
        public abstract List<Collider> GetColliders();

        // PORTED_RVA: 0x5251bc4
        protected void CallOnParametersChanged()
        {
            OnParametersChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x5251f2c
        protected TransportDynamicParametersBase()
        {
        }
    }
}
