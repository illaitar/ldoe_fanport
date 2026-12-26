// PORTED_CLASS: Assets.Core.Game.Dialogs.SettingsSocialButtonsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Net;
using Framework.Legacy.Core.AsyncBuilder;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public sealed class SettingsSocialButtonsController : BaseCoreController
    {
        private enum SocialButtonsLayout
        {
            Discord = 0,
            DiscordAndVkontakte = 1,
            DiscordAndFacebook = 2,
        }

        private static IAwaiter<bool> _facebookAvailabilityAwaiter;
        private readonly GameManager _manager;
        private readonly SettingsDialogContainer _container;
        private readonly SettingsDialogDescription _description;

        // PORTED_RVA: 0x4d31c58
        public SettingsSocialButtonsController(GameManager manager, SettingsDialogContainer container, SettingsDialogDescription description)
        {
            _manager = manager;
            _container = container;
            _description = description;
        }

        // PORTED_RVA: 0x4d3428c
        protected override void OnActivate()
        {
            ResolveSocialButtonsState();
            _container.DiscordButton.onClick.AddListener(OnDiscordButtonClicked);
            _container.VkontakteButton.onClick.AddListener(OnVkontakteButtonClicked);
            _container.FacebookButton.onClick.AddListener(OnFacebookButtonClicked);
            _container.DevBlogButton.onClick.AddListener(OnDevBlogButtonClicked);
        }

        // PORTED_RVA: 0x4d3443c
        private void ResolveSocialButtonsState()
        {
            if (_description.ShowVkontakteButton.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                SetSocialButtonsState(SocialButtonsLayout.DiscordAndVkontakte);
                return;
            }
            SetSocialButtonsState(SocialButtonsLayout.Discord);
            ShowFacebookButtonWhenAvailableAsync();
        }

        // PORTED_RVA: 0x4d34584
        private async IAwaiter<Unit> ShowFacebookButtonWhenAvailableAsync()
        {
            if (_facebookAvailabilityAwaiter == null)
            {
                _facebookAvailabilityAwaiter = ConnectionHelper.CheckConnectionByHeadRequest(_description.FacebookURL);
            }
            if (await _facebookAvailabilityAwaiter && _inited)
            {
                SetSocialButtonsState(SocialButtonsLayout.DiscordAndFacebook);
            }
            return Unit.unit;
        }

        // PORTED_RVA: 0x4d3455c
        private void SetSocialButtonsState(SocialButtonsLayout state)
        {
            _container.SocialButtonsState.State = (int)state;
        }

        // PORTED_RVA: 0x4d3464c
        private void OnDiscordButtonClicked()
        {
            _manager.AnalyticsManager.CustomTrack(true, true, "settings", "discord_click", string.Empty, 1, string.Empty);
            Application.OpenURL(_description.DiscordURL);
        }

        // PORTED_RVA: 0x4d34728
        private void OnVkontakteButtonClicked()
        {
            Application.OpenURL(_description.VkontakteURL);
        }

        // PORTED_RVA: 0x4d34790
        private void OnFacebookButtonClicked()
        {
            Application.OpenURL(_description.FacebookURL);
        }

        // PORTED_RVA: 0x4d347f8
        private void OnDevBlogButtonClicked()
        {
            Application.OpenURL(_description.DevBlogURL);
        }

        // PORTED_RVA: 0x4d34860
        protected override void OnDeactivate()
        {
            _container.DiscordButton.onClick.RemoveListener(OnDiscordButtonClicked);
            _container.VkontakteButton.onClick.RemoveListener(OnVkontakteButtonClicked);
            _container.FacebookButton.onClick.RemoveListener(OnFacebookButtonClicked);
            _container.DevBlogButton.onClick.RemoveListener(OnDevBlogButtonClicked);
        }

        // PORTED_RVA: 0x4d34a08
        private static void ResetStatics()
        {
            _facebookAvailabilityAwaiter = null;
        }
    }
}
