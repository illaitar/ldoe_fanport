// PORTED_CLASS: I2.Loc.TermsPopup
using UnityEngine;

namespace I2.Loc
{
    public class TermsPopup : PropertyAttribute
    {
        // PORTED_RVA: 0x8c919b4
        // PORTED_RVA: 0x8c919bc
        public string Filter { get; private set; }

        // PORTED_RVA: 0x8c91984
        public TermsPopup(string filter = "")
        {
            Filter = filter;
        }
    }
}
