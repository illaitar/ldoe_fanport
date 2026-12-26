// PORTED_CLASS: Assets.Core.Game.Dialogs.Base.DialogModelFactory
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Companions;
using Assets.Core.Game.Dialogs.Overlay.Ban;
using Assets.Core.Game.Dialogs.Overlay.PatchNote;
using Assets.Core.Game.Dialogs.Overlay.TermsPrivacy;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Dialogs.Base
{
    public sealed class DialogModelFactory
    {
        private readonly Dictionary<string, Func<GameManager, IDictionary<string, object>, DialogModel>> _models;

        // PORTED_RVA: 0x4dcd690
        public bool CanCreate(string dialogId)
        {
            return _models.ContainsKey(dialogId);
        }

        // PORTED_RVA: 0x4dcd6e8
        public DialogModel Create(GameManager manager, string dialogId, IDictionary<string, object> param)
        {
            if (!_models.TryGetValue(dialogId, out Func<GameManager, IDictionary<string, object>, DialogModel> factory))
            {
                throw new InvalidOperationException("No UI Toolkit dialog model registered for id '" + dialogId + "'. Add it to DialogModelFactory.");
            }

            return factory(manager, param ?? EmptyRaw.Default);
        }

        // PORTED_RVA: 0x4dcd858
        public DialogModelFactory()
        {
            _models = new Dictionary<string, Func<GameManager, IDictionary<string, object>, DialogModel>>
            {
                {
                    "ban_dialog",
                    (manager, _) => new BanDialogModel(
                        manager.References.OverlayDialogs["ban_dialog"],
                        new BanDialogViewDescription(manager.References.ContentViews["ban_dialog"].ParamsNode))
                },
                {
                    "new_trophy_road_dialog",
                    (manager, _) => new TrophyRoadDialogModel(
                        manager.References.OverlayDialogs["new_trophy_road_dialog"],
                        manager.Player.TrophyRoad)
                },
                {
                    "patch_notes_dialog",
                    (manager, param) => new PatchNoteDialogModel(
                        manager.References.OverlayDialogs["patch_notes_dialog"],
                        new PatchNoteDescription(param))
                },
                {
                    "terms_and_privacy",
                    (manager, _) => new TermsPrivacyDialogModel(
                        manager.References.OverlayDialogs["terms_and_privacy"])
                },
                {
                    "companion",
                    (manager, param) => new CompanionDialogModel(
                        manager.References.OverlayDialogs["companion"],
                        manager.Player.Companions,
                        manager.References.CompanionsView,
                        param.GetString("companion", string.Empty),
                        param.GetBool("single", false))
                },
                {
                    "end_game_shop_dialog",
                    (manager, _) => new EndGameShopDialogModel(
                        manager.References.OverlayDialogs["end_game_shop_dialog"],
                        (EndGameShop)manager.Player.PlayerShops.GetShop("end_game_shop"),
                        (EndGameShopDescription)manager.References.PlayerShops["end_game_shop"])
                },
                {
                    "end_game_shop_card_info",
                    (manager, param) => new EndGameShopCardInfoDialogModel(
                        manager.References.OverlayDialogs["end_game_shop_card_info"],
                        (EndGameShopItem)param["slot_model"],
                        (IPayment)param["payment"],
                        (EndGameShop)manager.Player.PlayerShops.GetShop("end_game_shop"),
                        (EndGameShopDescription)manager.References.PlayerShops["end_game_shop"])
                }
            };
        }
    }
}
