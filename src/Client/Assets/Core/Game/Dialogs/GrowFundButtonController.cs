// PORTED_CLASS: Assets.Core.Game.Dialogs.GrowFundButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public class GrowFundButtonController : UiPushButtonController
    {
        [SerializeField]
        private string _modelId = "growth_fund_reputation_model";
        [SerializeField]
        private GrowFundButtonContainer _container;
        private ReputationModel _model;
        private IExperienceResource _experience;

        // PORTED_RVA: 0x4d2b5c0
        public override string KeyId => "growth_fund_button";

        // PORTED_RVA: 0x4d2b600
        protected override void OnInit()
        {
            _container = (GrowFundButtonContainer)Container;
            _model = Manager.Player.EventModelStorage.GetModel<ReputationModel>(_modelId);
            _experience = Manager.Player.Resources.Get<IExperienceResource>("experience");
            UpdateNotify();
            Attach();
        }

        // PORTED_RVA: 0x4d2b964
        private void Attach()
        {
            _container.Button.onClick.AddListener(OnClick);
            _model.Changed += ModelOnChanged;
            _model.ReputationLevelResource.OnExperienceAmountChanged += OnExperienceAmountChanged;
            _experience.LevelChanged += OnLevelChanged;
        }

        // PORTED_RVA: 0x4d2bbd8
        private void Detach()
        {
            _container.Button.onClick.RemoveListener(OnClick);
            _model.Changed -= ModelOnChanged;
            _model.ReputationLevelResource.OnExperienceAmountChanged -= OnExperienceAmountChanged;
            _experience.LevelChanged -= OnLevelChanged;
        }

        // PORTED_RVA: 0x4d2be50
        private void ModelOnChanged()
        {
            UpdateNotify();
        }

        // PORTED_RVA: 0x4d2be54
        private void OnExperienceAmountChanged(double oldValue, double newValue, double overdraft)
        {
            UpdateNotify();
        }

        // PORTED_RVA: 0x4d2be58
        private void OnLevelChanged(IResource resource, int oldValue, int newValue)
        {
            UpdateNotify();
        }

        // PORTED_RVA: 0x4d2be5c
        private void OnClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            Dictionary<string, object> data = new Dictionary<string, object>();
            data["model_id"] = _modelId;
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("reputation_dialog", data));
        }

        // PORTED_RVA: 0x4d2b7ec
        private void UpdateNotify()
        {
            int count = 0;
            bool hasNotify;
            if (!_model.HasPremium)
            {
                int currentExp = _model.GetCurrentExperience();
                int levelIndex = _model.ReputationLevelResource.GetLevelIndex(currentExp);
                if (levelIndex < 1)
                {
                    hasNotify = false;
                }
                else
                {
                    hasNotify = true;
                    count = levelIndex;
                }
            }
            else
            {
                count = _model.GetAllUnclaimedRewardsCount(Manager);
                hasNotify = count > 0;
            }

            _container.NotifyGo.SetSafeActive(hasNotify);
            if (!hasNotify)
            {
                return;
            }

            _container.NotificationLabel.text = count.ToString();
        }

        // PORTED_RVA: 0x4d2bfd8
        protected override void OnDispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x4d2bfdc
        public GrowFundButtonController()
        {
        }
    }
}
