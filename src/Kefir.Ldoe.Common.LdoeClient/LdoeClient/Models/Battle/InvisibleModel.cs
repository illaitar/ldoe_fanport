// PORTED_CLASS: LdoeClient.Models.Battle.InvisibleModel
using System;

namespace LdoeClient.Models.Battle
{
    public class InvisibleModel : IInvisibleModel, ISetInvisibleModel
    {
        private bool _isVisibleForPlayer = true;
        private bool _isHidingInBush;

        // PORTED_RVA: 0x8a11418
        // PORTED_RVA: 0x8a114b4
        public event Action VisibleChanged;

        // PORTED_RVA: 0x8a11550
        // PORTED_RVA: 0x8a115ec
        public event Action HidingChanged;

        // PORTED_RVA: 0x8a11700
        public bool IsVisible => _isVisibleForPlayer;

        // PORTED_RVA: 0x8a11708
        public bool IsHidingInBush => _isHidingInBush;

        // PORTED_RVA: 0x8a11688
        public void SetVisible(bool isVisibleForPlayer, bool isHidingInBush)
        {
            bool prevVisible = _isVisibleForPlayer;
            bool prevHiding = _isHidingInBush;
            _isVisibleForPlayer = isVisibleForPlayer;
            _isHidingInBush = isHidingInBush;
            if (prevVisible != isVisibleForPlayer)
            {
                VisibleChanged?.Invoke();
            }

            if (prevHiding != isHidingInBush)
            {
                HidingChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a11710
        public InvisibleModel()
        {
        }
    }
}
