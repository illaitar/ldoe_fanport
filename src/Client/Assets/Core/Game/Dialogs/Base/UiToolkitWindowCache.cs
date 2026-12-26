// PORTED_CLASS: Assets.Core.Game.Dialogs.Base.UiToolkitWindowCache
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;

namespace Assets.Core.Game.Dialogs.Base
{
    public sealed class UiToolkitWindowCache
    {
        private readonly HashSet<string> _cachedDialogIds;
        private readonly Dictionary<string, UiToolkitWindowContainer> _views = new Dictionary<string, UiToolkitWindowContainer>();

        // PORTED_RVA: 0x4dcfac4
        public UiToolkitWindowCache(params string[] cachedDialogIds)
        {
            _cachedDialogIds = new HashSet<string>(cachedDialogIds);
        }

        // PORTED_RVA: 0x4dcfba8
        public bool IsCached(string dialogId)
        {
            return _cachedDialogIds.Contains(dialogId);
        }

        // PORTED_RVA: 0x4dcfc00
        public bool TryTake(string dialogId, out UiToolkitWindowContainer view)
        {
            return _views.Remove(dialogId, out view);
        }

        // PORTED_RVA: 0x4dcfc68
        public void Put(string dialogId, UiToolkitWindowContainer view)
        {
            _views[dialogId] = view;
        }
    }
}
