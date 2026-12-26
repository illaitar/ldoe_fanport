// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EmergenceDialogBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public abstract class EmergenceDialogBase : global::Assets.Core.Game.Dialogs.OverlayDialogs.YesNowNotifyDialog
    {
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText Description;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image Image;
        protected global::Assets.Core.Models.Content.ContentView _view;
        private global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventViewDescription _eventView;
        private global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription _eventLocation;
        private global::CameraDrag _cameraDrag;
        private global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, string>> _emergenceList;
        private global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward _appearReward;
        private global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward _pressShowReward;
        private global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward _pressCloseReward;
        private global::System.Action _onNext;
        private global::Assets.Core.Any.SimpleCancellationToken _waitDialogsClosedCancellationToken;

        // PORTED_RVA: 0x4f0ec14
        protected override void OnInit()
        {
            base.OnInit();
            _waitDialogsClosedCancellationToken = new global::Assets.Core.Any.SimpleCancellationToken();
        }

        // PORTED_RVA: 0x4f0ec80
        public async void Process(global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement globalMapMovement, global::CameraDrag cameraDrag, global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, string>> eventsList)
        {
            _cameraDrag = cameraDrag;
            _emergenceList = eventsList;
            global::System.Collections.Generic.KeyValuePair<string, string> pair = eventsList[0];
            eventsList.Remove(pair);
            _eventView = _manager.References.GlobalMapsView["0"].Events[pair.Key];
            if (globalMapMovement.Events.TryGetValue(pair.Key, out global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.IGlobalMapEvent mapEvent))
            {
                mapEvent.SetShown();
            }
            if (string.IsNullOrEmpty(_eventView.ContentViewId))
            {
                if (_emergenceList.Count > 0)
                {
                    CallNext();
                }
                else if (IsShow)
                {
                    base.OnBackgroundButtonClick();
                }
                return;
            }
            _eventLocation = _manager.References.GlobalMaps["0"].Locations[pair.Value];
            _view = _manager.References.ContentViews[_eventView.ContentViewId];
            InitContent(_view);
            if (await _manager.ModelView.DialogsModel.WaitUntilAllDialogsClosed(_waitDialogsClosedCancellationToken))
            {
                TryToShow(IsShow, _appearReward);
            }
        }

        // PORTED_RVA: 0x4f0ed74
        private void TryToShow(bool isShow, global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward appearReward)
        {
            if (isShow)
            {
                _manager.SoundManager.PlaySound("sounds_interface_start_event");
                return;
            }
            appearReward.Award(_manager.Player);
            Show();
        }

        // PORTED_RVA: 0x4f0c3c8
        protected virtual void InitContent(global::Assets.Core.Models.Content.ContentView contentView)
        {
            _appearReward = BuildReward(global::Extensions.RawNodeExtension.TryGetNode(contentView.ParamsNode, "appear_reward"));
            _pressShowReward = BuildReward(global::Extensions.RawNodeExtension.TryGetNode(contentView.ParamsNode, "show_reward"));
            _pressCloseReward = BuildReward(global::Extensions.RawNodeExtension.TryGetNode(contentView.ParamsNode, "close_reward"));
        }

        // PORTED_RVA: 0x4f0ee88
        private static global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward BuildReward(global::System.Collections.Generic.IDictionary<string, object> rawReward)
        {
            string type = global::Extensions.RawNodeExtension.GetString(rawReward, "type", string.Empty);
            return global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(type, new object[] { rawReward });
        }

        // PORTED_RVA: 0x4f0efc8
        protected override void OnShown()
        {
            _manager.SoundManager.PlaySound("sounds_interface_start_event");
        }

        // PORTED_RVA: 0x4f0f030
        protected override void OnHide()
        {
            base.OnHide();
            _onNext = null;
            _waitDialogsClosedCancellationToken.Cancel();
            _appearReward = new global::Assets.Core.Models.DomainSpecificLanguage.Reward.EmptyReward(global::Extensions.EmptyRaw.Default);
            _pressShowReward = new global::Assets.Core.Models.DomainSpecificLanguage.Reward.EmptyReward(global::Extensions.EmptyRaw.Default);
            _pressCloseReward = new global::Assets.Core.Models.DomainSpecificLanguage.Reward.EmptyReward(global::Extensions.EmptyRaw.Default);
        }

        // PORTED_RVA: 0x4f0f1f4
        protected override void OnConfirmButtonClick()
        {
            _cameraDrag.Focus(_manager.Player.GlobalMapMovement.MapPoints.GetV3Position(_manager.References, _eventLocation));
            _pressShowReward.Award(_manager.Player);
            if (_emergenceList.Count < 1)
            {
                base.OnConfirmButtonClick();
                return;
            }
            CallNext();
        }

        // PORTED_RVA: 0x4f0f380
        protected override void OnBackgroundButtonClick()
        {
            _pressCloseReward.Award(_manager.Player);
            if (_emergenceList.Count < 1)
            {
                base.OnBackgroundButtonClick();
                return;
            }
            CallNext();
        }

        // PORTED_RVA: 0x4f0f498
        public void AddOnNextCallback(global::System.Action callback)
        {
            _onNext -= callback;
            _onNext += callback;
        }

        // PORTED_RVA: 0x4f0f364
        private void CallNext()
        {
            _onNext?.Invoke();
        }

        // PORTED_RVA: 0x4f0f574
        public override void Dispose()
        {
            _onNext = null;
            base.Dispose();
            _waitDialogsClosedCancellationToken.Cancel();
        }

        // PORTED_RVA: 0x4f0c4b0
        protected EmergenceDialogBase()
        {
            _appearReward = new global::Assets.Core.Models.DomainSpecificLanguage.Reward.EmptyReward(global::Extensions.EmptyRaw.Default);
            _pressShowReward = new global::Assets.Core.Models.DomainSpecificLanguage.Reward.EmptyReward(global::Extensions.EmptyRaw.Default);
            _pressCloseReward = new global::Assets.Core.Models.DomainSpecificLanguage.Reward.EmptyReward(global::Extensions.EmptyRaw.Default);
        }
    }
}
