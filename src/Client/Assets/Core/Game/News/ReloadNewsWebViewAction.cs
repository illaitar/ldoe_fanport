// PORTED_CLASS: Assets.Core.Game.News.ReloadNewsWebViewAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.News
{
    public class ReloadNewsWebViewAction : NewsWebViewAction
    {
        // PORTED_RVA: 0x487abd0
        public ReloadNewsWebViewAction(NewsWebViewController newsWebViewController)
            : base(newsWebViewController)
        {
        }

        // PORTED_RVA: 0x487ac00
        public override void Execute(string resource)
        {
            _newsWebViewController.Start();
        }
    }
}
