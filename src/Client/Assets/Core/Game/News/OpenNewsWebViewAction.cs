// PORTED_CLASS: Assets.Core.Game.News.OpenNewsWebViewAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.News
{
    public class OpenNewsWebViewAction : NewsWebViewAction
    {
        // PORTED_RVA: 0x487a7e0
        public OpenNewsWebViewAction(NewsWebViewController newsWebViewController)
            : base(newsWebViewController)
        {
        }

        // PORTED_RVA: 0x487a810
        public override void Save(NewsCookies cookies, string id)
        {
            base.Save(cookies, id);
            _newsWebViewController.WebView.Load(NewsWebViewUtility.GetHostUrl() + (id.Remove(0, 1) + _newsWebViewController.LoadRequest));
        }

        // PORTED_RVA: 0x487a8c4
        public override void Execute(string resource)
        {
        }
    }
}
