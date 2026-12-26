// PORTED_CLASS: Kefir.DynamicIcons.DynamicIconSettings
using System.IO;
using UnityEngine;

namespace Kefir.DynamicIcons
{
    [CreateAssetMenu(fileName = "Dynamic Icons Settings", menuName = "LDoE/Dynamic Icons/Settings", order = 0)]
    public class DynamicIconSettings : ScriptableObject
    {
        [SerializeField]
        private bool _enableLocalCache = true;

        [SerializeField]
        private string _localCachePath = "Dynamic Icons";

        [SerializeField]
        private DynamicIconRenderingDelayBehaviorType _delayBehavior = DynamicIconRenderingDelayBehaviorType.Milliseconds;

        [SerializeField]
        private int _delay = 1000;

        // PORTED_RVA: 0x88ae968
        // PORTED_RVA: 0x88ae970
        internal IRenderingDelayBehavior RenderingDelayBehavior { get; private set; }

        // PORTED_RVA: 0x88ae978
        internal bool EnableLocalCache => _enableLocalCache;

        // PORTED_RVA: 0x88ae980
        public string LocalCachePath => Path.Combine(Application.persistentDataPath, _localCachePath);

        // PORTED_RVA: 0x88aeae4
        public DynamicIconSettings()
        {
        }

        // PORTED_RVA: 0x88aea14
        private void OnEnable()
        {
            Directory.CreateDirectory(LocalCachePath);
            RenderingDelayBehavior = _delayBehavior switch
            {
                DynamicIconRenderingDelayBehaviorType.Milliseconds => new TimeDelay(_delay),
                DynamicIconRenderingDelayBehaviorType.Yield => new YieldDelay(),
                _ => new WithoutDelay(),
            };
        }
    }
}
