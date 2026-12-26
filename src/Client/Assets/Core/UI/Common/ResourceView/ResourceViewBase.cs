using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.UI.Common.ResourceView
{
    public abstract class ResourceViewBase : ViewBase, IResourceView
    {
        public abstract void InitialDraw(string text, Sprite icon);
        public abstract void InitTooltip(GameManager manager, string caption, string description, bool useLocalization);
        public abstract void Draw(string text, bool isGrow);

        // PORTED_RVA: 0x53e58a8
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x53e58ac
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x53e58b0
        protected ResourceViewBase()
        {
        }
    }
}
