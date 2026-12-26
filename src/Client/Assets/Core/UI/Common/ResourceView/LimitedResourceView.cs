using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.UI.Common.ResourceView
{
    public sealed class LimitedResourceView : ResourceView
    {
        private enum State
        {
            Unlimited = 0,
            Limited = 1,
        }

        [SerializeField]
        private StateElementBase _limitedState;

        // PORTED_RVA: 0x53e5394
        public void SetLimited(bool isLimited)
        {
            _limitedState.State = isLimited ? (int)State.Limited : (int)State.Unlimited;
        }

        // PORTED_RVA: 0x53e53b0
        public LimitedResourceView()
        {
        }
    }
}
