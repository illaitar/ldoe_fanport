// PORTED_CLASS: I2.Loc.AutoChangeCultureInfo
using UnityEngine;

namespace I2.Loc
{
    public class AutoChangeCultureInfo : MonoBehaviour
    {
        // PORTED_RVA: 0x8c919c4
        public void Start()
        {
            LocalizationManager.EnableChangingCultureInfo(true);
        }

        // PORTED_RVA: 0x8c91a14
        public AutoChangeCultureInfo()
        {
        }
    }
}
