// PORTED_CLASS: Assets.Core.Game.News.OpenShopPackWebViewAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;

namespace Assets.Core.Game.News
{
    public class OpenShopPackWebViewAction : NewsWebViewAction
    {
        // PORTED_RVA: 0x487aa4c
        public OpenShopPackWebViewAction(NewsWebViewController newsWebViewController)
            : base(newsWebViewController)
        {
        }

        // PORTED_RVA: 0x487aa7c
        public override void Execute(string packId)
        {
            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "pack_id", packId }
            };
            _newsWebViewController.Manager.ModelView.DialogsModel.HideAllOverlayDialogs(false);
            _newsWebViewController.Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", data);
            _newsWebViewController.Manager.ModalDialogsManager.NewsDialog.Hide();
        }
    }
}
