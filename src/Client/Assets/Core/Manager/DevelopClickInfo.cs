// PORTED_CLASS: Assets.Core.Manager.DevelopClickInfo
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Sync.Views.Ui;
using UnityEngine;

namespace Assets.Core.Manager
{
    public class DevelopClickInfo
    {
        private static DevelopClickInfo _instance;
        private readonly Dictionary<UiPointerObject, IDictionary<string, object>> _views = new Dictionary<UiPointerObject, IDictionary<string, object>>();

        // PORTED_RVA: 0x579c164
        private static DevelopClickInfo Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new DevelopClickInfo();
                }

                return _instance;
            }
        }

        // PORTED_RVA: 0x579c0ac
        private DevelopClickInfo()
        {
            _instance = this;
        }

        // PORTED_RVA: 0x579c1dc
        [Conditional("LDOE_DEVELOP")]
        public static void Add(UiPointerObject view, IDictionary<string, object> param)
        {
        }

        // PORTED_RVA: 0x579c1e0
        [Conditional("LDOE_DEVELOP")]
        public static void Remove(UiPointerObject view)
        {
        }

        // PORTED_RVA: 0x579c1e4
        [Conditional("LDOE_DEVELOP")]
        private void InnerAdd(UiPointerObject view, IDictionary<string, object> param)
        {
        }

        // PORTED_RVA: 0x579c1e8
        [Conditional("LDOE_DEVELOP")]
        private void InnerRemove(UiPointerObject view)
        {
        }

        // PORTED_RVA: 0x579c1ec
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance = null;
        }
    }
}
