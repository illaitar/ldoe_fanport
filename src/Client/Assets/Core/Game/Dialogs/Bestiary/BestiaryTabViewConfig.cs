// PORTED_CLASS: Assets.Core.Game.Dialogs.Bestiary.BestiaryTabViewConfig
using System;
using Assets.Core.Game.Battle.Gui.Tooltips;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using Client.Models.Bestiary;
using Client.UI.Common.TabView;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Bestiary
{
    public class BestiaryTabViewConfig : ITabViewModel
    {
        private readonly IBestiaryPageModel _model;

        // PORTED_RVA: 0x52aa3a0
        // PORTED_RVA: 0x52aa448
        public event Action Changed
        {
            add => _model.PageChanged += value;
            remove => _model.PageChanged -= value;
        }

        // PORTED_RVA: 0x52aa4f4
        public string Id => _model.Description.Id;

        // PORTED_RVA: 0x52aa5a4
        public ITooltipConfig TooltipConfig { get; }

        // PORTED_RVA: 0x52a96b4
        public BestiaryTabViewConfig(IBestiaryPageModel model, ITooltipConfig tooltipConfig)
        {
            _model = model;
            TooltipConfig = tooltipConfig;
        }

        // PORTED_RVA: 0x52aa5ac
        public Sprite GetSprite(GameManager manger)
        {
            return manger.LoadManager.GetSprite(_model.Description.TabSprite);
        }

        // PORTED_RVA: 0x52aa674
        public bool IsNew() => _model.IsNew();

        // PORTED_RVA: 0x52aa718
        public int GetNotificationsCount() => _model.GetNotificationsCount();

        // PORTED_RVA: 0x52aa7bc
        public bool IsCompleted() => _model.IsCompleted();

        // PORTED_RVA: 0x52aa860
        public bool IsActive(Player player) => _model.Description.AvailableRequirement.Check(player);

        // PORTED_RVA: 0x52aa988
        public void SetSelected() => _model.SetViewed();

        // PORTED_RVA: 0x52aaa2c
        public (string, string) GetInactiveTooltipContent(Player player)
        {
            return (
                LocalizationManager.GetTermTranslation(_model.Description.UnavailableTooltipCaption),
                _model.Description.UnavailableTooltipLabel.GetLabel(player, player.Context.Arguments));
        }
    }
}
