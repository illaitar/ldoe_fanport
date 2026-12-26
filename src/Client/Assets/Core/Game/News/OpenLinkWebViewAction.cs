// PORTED_CLASS: Assets.Core.Game.News.OpenLinkWebViewAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;

namespace Assets.Core.Game.News
{
    public class OpenLinkWebViewAction : NewsWebViewAction
    {
        // PORTED_RVA: 0x487a70c
        public OpenLinkWebViewAction(NewsWebViewController newsWebViewController)
            : base(newsWebViewController)
        {
        }

        // PORTED_RVA: 0x487a73c
        public override void Execute(string resource)
        {
            Application.OpenURL(resource.Replace("https", "https://"));
        }
    }
}
