// PORTED_CLASS: Assets.Core.Manager.ModelViews.DialogParams
using System.Collections.Generic;

namespace Assets.Core.Manager.ModelViews
{
    public struct DialogParams
    {
        public string IdDialog;
        public IDictionary<string, object> Param;

        // PORTED_RVA: 0x583e144
        public DialogParams(string idDialog, IDictionary<string, object> param = null)
        {
            IdDialog = idDialog;
            Param = param;
        }
    }
}
