// PORTED_CLASS: Assets.Core.Game.UI.State.StateByHeightController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public class StateByHeightController : MonoBehaviour
    {
        public Transform Target;
        public StateElementBase State;

        [SerializeField]
        public StateHeight[] StateByHeight;

        private float _targetHeight;

        // PORTED_RVA: 0x47ff044
        private void LateUpdate()
        {
            if (Math.Abs(_targetHeight - Target.position.y) < 0.01)
            {
                return;
            }

            _targetHeight = Target.position.y;
            State.State = GetStateByHeight(_targetHeight);
        }

        // PORTED_RVA: 0x47ff118
        private int GetStateByHeight(float targetHeight)
        {
            for (int i = 0; i < StateByHeight.Length; i++)
            {
                if (StateByHeight[i].Height <= targetHeight
                    && (i + 1 >= StateByHeight.Length || targetHeight < StateByHeight[i + 1].Height))
                {
                    return StateByHeight[i].State;
                }
            }

            return 0;
        }

        // PORTED_RVA: 0x47ff198
        public StateByHeightController()
        {
        }
    }
}
