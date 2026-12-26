// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshGizmo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Util.PullToRefresh
{
    public class PullToRefreshGizmo : global::UnityEngine.MonoBehaviour
    {
        private bool _IsShown;

        public virtual bool IsShown
        {
            // PORTED_RVA: 0x903ffbc
            get => _IsShown;
            // PORTED_RVA: 0x903ffc4
            set
            {
                _IsShown = value;
                gameObject.SetActive(_IsShown);
            }
        }

        // PORTED_RVA: 0x903fff0
        public virtual void Awake()
        {
        }

        // PORTED_RVA: 0x903fff4
        public virtual void OnPull(double power)
        {
        }

        // PORTED_RVA: 0x903fff8
        public virtual void OnRefreshed(bool autoHide)
        {
            if (autoHide)
                IsShown = false;
        }

        // PORTED_RVA: 0x9040010
        public virtual void OnRefreshCancelled()
        {
            IsShown = false;
        }

        // PORTED_RVA: 0x9040020
        public PullToRefreshGizmo()
        {
        }
    }
}
