// PORTED_CLASS: Assets.Core.Game.News.OpenShopCategoryWebViewAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;

namespace Assets.Core.Game.News
{
    public class OpenShopCategoryWebViewAction : NewsWebViewAction
    {
        // PORTED_RVA: 0x487a8c8
        public OpenShopCategoryWebViewAction(NewsWebViewController newsWebViewController)
            : base(newsWebViewController)
        {
        }

        // PORTED_RVA: 0x487a8f8
        public override void Execute(string category)
        {
            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "category", category }
            };
            _newsWebViewController.Manager.ModelView.DialogsModel.HideAllOverlayDialogs(false);
            _newsWebViewController.Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", data);
            _newsWebViewController.Manager.ModalDialogsManager.NewsDialog.Hide();
        }
    }
}
