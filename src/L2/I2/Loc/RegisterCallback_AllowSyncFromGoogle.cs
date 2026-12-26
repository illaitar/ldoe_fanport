// PORTED_CLASS: I2.Loc.RegisterCallback_AllowSyncFromGoogle
using UnityEngine;

namespace I2.Loc
{
    public class RegisterCallback_AllowSyncFromGoogle : MonoBehaviour
    {
        // PORTED_RVA: 0x8c96cc8
        public void Awake()
        {
            LocalizationManager.Callback_AllowSyncFromGoogle = AllowSyncFromGoogle;
        }

        // PORTED_RVA: 0x8c96d64
        public void OnEnable()
        {
            LocalizationManager.Callback_AllowSyncFromGoogle = AllowSyncFromGoogle;
        }

        // PORTED_RVA: 0x8c96e00
        public void OnDisable()
        {
            LocalizationManager.Callback_AllowSyncFromGoogle = null;
        }

        // PORTED_RVA: 0x8c96e5c
        public virtual bool AllowSyncFromGoogle(LanguageSourceData Source)
        {
            return true;
        }

        // PORTED_RVA: 0x8c96e64
        public RegisterCallback_AllowSyncFromGoogle()
        {
        }
    }
}
