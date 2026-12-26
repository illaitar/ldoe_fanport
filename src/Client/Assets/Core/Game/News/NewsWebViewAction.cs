// PORTED_CLASS: Assets.Core.Game.News.NewsWebViewAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.News
{
    public abstract class NewsWebViewAction : INewsWebViewAction
    {
        protected readonly NewsWebViewController _newsWebViewController;

        // PORTED_RVA: 0x487a6b4
        protected NewsWebViewAction(NewsWebViewController newsWebViewController)
        {
            _newsWebViewController = newsWebViewController;
        }

        // PORTED_RVA: 0x487a6e4
        public virtual void Save(NewsCookies cookies, string id)
        {
            cookies.Add(NewsWebViewUtility.GetNewsNameByNewsPath(id));
        }

        public abstract void Execute(string resource);
    }
}
