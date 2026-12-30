// PORTED_CLASS: Assets.Core.Models.Content.ContentViews
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Client.Models.References;

namespace Assets.Core.Models.Content
{
    public class ContentViews : DebugDictionary<string, ContentView>
    {
        // PORTED_RVA: 0x5e33c14
        public ContentViews(IDictionary<string, object> node)
            : base(
                node is ILazyDiskSection lazySec
                    ? (System.Func<string, (bool, ContentView)>)(key => lazySec.TryMaterializeChild(key, out IDictionary<string, object> raw) ? (true, new ContentView(raw)) : (false, null))
                    : null,
                node is ILazyDiskSection lazySec2 ? (System.Func<string, bool>)(key => lazySec2.ContainsChildKey(key)) : null,
                node is ILazyDiskSection lazySec3 ? (System.Func<ICollection<string>>)(() => lazySec3.ChildKeys) : null,
                node is ILazyDiskSection lazySec4 ? (System.Func<int>)(() => lazySec4.ChildCount) : null)
        {
            if (node is ILazyDiskSection)
            {
                return;
            }
            foreach (KeyValuePair<string, object> pair in node)
            {
                Add(pair.Key, new ContentView((IDictionary<string, object>)pair.Value));
            }
        }
    }
}
