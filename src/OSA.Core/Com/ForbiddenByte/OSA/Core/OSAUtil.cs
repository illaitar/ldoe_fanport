// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.OSAUtil
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.UI;
using frame8.Logic.Misc.Visual.UI.MonoBehaviours;

namespace Com.ForbiddenByte.OSA.Core
{
    public class OSAUtil
    {
        // PORTED_RVA: 0x90305ec
        public static bool DotNETCoreCompat_IsAssignableFrom(Type to, Type from)
        {
            return to.IsAssignableFrom(from);
        }

        // PORTED_RVA: 0x9030608
        public static ScrollbarFixer8 ConfigureDinamicallyCreatedScrollbar(Scrollbar scrollbar, IOSA iAdapter, RectTransform viewport, bool addFixerIfDoesntExist = true)
        {
            var fixer = scrollbar.GetComponent<ScrollbarFixer8>();
            if (!fixer)
            {
                if (!addFixerIfDoesntExist)
                    return null;
                fixer = scrollbar.gameObject.AddComponent<ScrollbarFixer8>();
            }
            fixer.externalScrollRectProxy = iAdapter;
            fixer.viewport = viewport;
            return fixer;
        }

        // PORTED_RVA: 0x903070c
        public OSAUtil()
        {
        }
    }
}
