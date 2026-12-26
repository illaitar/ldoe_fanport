// PORTED_CLASS: I2.Loc.CustomLocalizeCallback
using UnityEngine;
using UnityEngine.Events;

namespace I2.Loc
{
    [AddComponentMenu("I2/Localization/I2 Localize Callback")]
    public class CustomLocalizeCallback : MonoBehaviour
    {
        public UnityEvent _OnLocalize = new UnityEvent();

        // PORTED_RVA: 0x8c91c38
        public void OnEnable()
        {
            LocalizationManager.OnLocalizeEvent -= OnLocalize;
            LocalizationManager.OnLocalizeEvent += OnLocalize;
        }

        // PORTED_RVA: 0x8c91cf4
        public void OnDisable()
        {
            LocalizationManager.OnLocalizeEvent -= OnLocalize;
        }

        // PORTED_RVA: 0x8c91d90
        public void OnLocalize()
        {
            _OnLocalize.Invoke();
        }

        // PORTED_RVA: 0x8c91da8
        public CustomLocalizeCallback()
        {
        }
    }
}
