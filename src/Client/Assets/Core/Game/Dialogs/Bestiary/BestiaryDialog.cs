// PORTED_CLASS: Assets.Core.Game.Dialogs.Bestiary.BestiaryDialog
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.Tooltips;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Resources;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using Client.Models.Bestiary;
using Client.UI.Common.TabView;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Bestiary
{
    public class BestiaryDialog : DialogController
    {
        public BestiaryDialogContainer Container;
        private BestiaryModel _model;
        private BestiaryDescription _description;
        private TimerViewController _timerViewController;
        private ResourceViewController _lvlViewController;
        private ResourceViewController _currencyViewController;
        private BestiaryPageController _bestiaryPageController;
        private TabsViewController _tabsViewController;
        private const string AnalyticsOpenLabel = "open";
        private const string AnalyticsSwitchTabLabel = "switch";

        // PORTED_RVA: 0x52a8694
        public override string DialogId => "bestiary";

        // PORTED_RVA: 0x52a86d4
        protected override void OnInit()
        {
            _model = Manager.Player.EventModelStorage.GetModel<BestiaryModel>("animals_bestiary");
            _description = _model.Description;

            IExperienceResource expResource = Manager.Player.Resources.Get<IExperienceResource>(_description.LevelResourceExperienceId);
            IResource currencyResource = Manager.Player.Resources.Get<IResource>(_description.CurrencyResourceId);

            AmountTimer timer = new AmountTimer(Manager.Player, _description.EndTsAmount);
            ConcatenativeTimerViewFormatter timerFormatter = new ConcatenativeTimerViewFormatter(
                _description.TimerTerm,
                new SimpleTimerViewFormatter());
            _timerViewController = new TimerViewController(
                Manager,
                timer,
                Container.TimerView,
                timerFormatter,
                _description.TimerEndedTerm);

            DescriptiveResourceViewFormatter lvlFormatter = new DescriptiveResourceViewFormatter(
                _description.ResourceTerm,
                new ExperienceResourceViewFormatter());
            _lvlViewController = new ResourceViewController(
                Manager,
                Container.LvlView,
                lvlFormatter,
                expResource.AsResourceProvider());

            _currencyViewController = new ResourceViewController(
                Manager,
                Container.CurrencyView,
                new SimpleResourceViewFormatter(),
                currencyResource.AsResourceProvider());

            _bestiaryPageController = new BestiaryPageController(
                Manager,
                Container.BestiaryPageContainer,
                _description.TakeRewardSound);

            TooltipRectDataRule[] rectRules = new[]
            {
                new TooltipRectDataRule
                {
                    Expand = RectExpand.Right,
                    zoneAlignRule = new TooltipAlignRule
                    {
                        tooltipHorizontalAlign = TooltipHorizontalAlign.Target,
                        tooltipVerticalAlign = TooltipVerticalAlign.Target
                    },
                    targetTooltipAlignRule = new TooltipAlignRule
                    {
                        tooltipHorizontalAlign = TooltipHorizontalAlign.Left,
                        tooltipVerticalAlign = TooltipVerticalAlign.Center
                    }
                }
            };
            SimpleTooltipConfig tooltipConfig = new SimpleTooltipConfig(
                new Vector2(60f, 0f),
                Vector2.zero,
                rectRules,
                new int[1],
                new int[1]);

            IEnumerable<ITabViewModel> tabConfigs = _model.Description.BestiaryPages.Select(
                pageDescription => (ITabViewModel)new BestiaryTabViewConfig(
                    _model.GetPageModel(pageDescription.Id),
                    tooltipConfig));

            _tabsViewController = new TabsViewController(
                Manager,
                Container.TabTemplate.GameObject,
                Container.TabsRoot,
                tabConfigs);

            _timerViewController.Activate();
            _lvlViewController.Activate();
            _currencyViewController.Activate();
            _bestiaryPageController.Activate();
            _tabsViewController.Activate();
            Attach();
        }

        // PORTED_RVA: 0x52a8e94
        private void Attach()
        {
            _tabsViewController.TabSelected += OnTabSelected;
            Container.CloseButton.onClick.AddListener(CloseDialog);
            Container.TutorialButton.onClick.AddListener(ShowTutorialDialog);
        }

        // PORTED_RVA: 0x52a8fe8
        private void Detach()
        {
            _tabsViewController.TabSelected -= OnTabSelected;
            Container.CloseButton.onClick.RemoveListener(CloseDialog);
            Container.TutorialButton.onClick.RemoveListener(ShowTutorialDialog);
        }

        // PORTED_RVA: 0x52a913c
        protected override GameObject GetRoot() => Container.Root;

        // PORTED_RVA: 0x52a9154
        protected override void OnShow()
        {
            Container.Root.SetActive(true);
            _tabsViewController.SelectTab(_model.GetActivePageModel().Description.Id);
            _bestiaryPageController.SetPage(_model.GetPageModel(_tabsViewController.CurrentSelectedItem));
            Manager.AnalyticsManager.CustomTrack(
                true,
                true,
                _description.AnalyticsCategory,
                _description.AnalyticsAction,
                AnalyticsOpenLabel,
                1,
                _tabsViewController.CurrentSelectedItem);
            Manager.SoundManager.PlaySound(_description.DialogOpenSound);
        }

        // PORTED_RVA: 0x52a931c
        private void ShowTutorialDialog()
        {
            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("content_view", _description.TutorialContentView);
            param.Add("analytics_category", _description.AnalyticsCategory);
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("tutorial_dialog", param));
        }

        // PORTED_RVA: 0x52a94a0
        protected override void OnHide()
        {
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x52a94c8
        private void OnTabSelected(string newItemId)
        {
            _bestiaryPageController.SetPage(_model.GetPageModel(newItemId));
            if (IsShowComplete)
            {
                Manager.AnalyticsManager.CustomTrack(
                    true,
                    true,
                    _description.AnalyticsCategory,
                    _description.AnalyticsAction,
                    AnalyticsSwitchTabLabel,
                    1,
                    newItemId);
            }
            Manager.SoundManager.PlaySound(_description.TabOpenSound);
        }

        // PORTED_RVA: 0x52a95a4
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x52a95ac
        protected override void OnDispose()
        {
            _timerViewController.Deactivate();
            _lvlViewController.Deactivate();
            _currencyViewController.Deactivate();
            _bestiaryPageController.Deactivate();
            _tabsViewController.Deactivate();
            Detach();
        }

        // PORTED_RVA: 0x52a9614
        public BestiaryDialog()
        {
        }
    }
}
