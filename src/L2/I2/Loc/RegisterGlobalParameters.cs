// PORTED_CLASS: I2.Loc.RegisterGlobalParameters
using UnityEngine;

namespace I2.Loc
{
    public class RegisterGlobalParameters : MonoBehaviour, ILocalizationParamsManager
    {
        // PORTED_RVA: 0x8c96e6c
        public virtual void OnEnable()
        {
            if (!LocalizationManager.ParamManagers.Contains(this))
            {
                LocalizationManager.ParamManagers.Add(this);
                LocalizationManager.LocalizeAll(true);
            }
        }

        // PORTED_RVA: 0x8c96f94
        public virtual void OnDisable()
        {
            LocalizationManager.ParamManagers.Remove(this);
        }

        // PORTED_RVA: 0x8c97014
        public virtual string GetParameterValue(string ParamName)
        {
            return null;
        }

        // PORTED_RVA: 0x8c9701c
        public RegisterGlobalParameters()
        {
        }
    }
}
