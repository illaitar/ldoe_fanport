// PORTED_CLASS: Assets.Core.Models.Dialogs.BestiaryButtonController
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Manager.ModelViews;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using Client.Models.Bestiary;

namespace Assets.Core.Models.Dialogs
{
    public class BestiaryButtonController : UiPushButtonController
    {
        private const string BestiaryDialogId = "bestiary";
        private EventButtonContainer _eventButtonContainer;
        private BestiaryModel _bestiaryModel;
        private TimerViewController _timer;

        // PORTED_RVA: 0x5f6d7bc
        public override string KeyId => "bestiary_button";

        // PORTED_RVA: 0x5f6d7fc
        protected override void OnInit()
        {
            _eventButtonContainer = (EventButtonContainer)Container;
            _bestiaryModel = Manager.Player.EventModelStorage.GetModel<BestiaryModel>("animals_bestiary");
            _timer = new TimerViewController(
                Manager,
                new AmountTimer(Manager.Player, _bestiaryModel.Description.EndTsAmount),
                _eventButtonContainer.Timer,
                new SimpleTimerViewFormatter());
            _timer.Activate();
            UpdateNotification();
            Attach();
        }

        // PORTED_RVA: 0x5f6dac4
        protected override void OnUpdate()
        {
            if (_bestiaryModel != null && _bestiaryModel.Available)
            {
                VisibleStatusListener.CheckAll();
            }
        }

        // PORTED_RVA: 0x5f6da34
        private void Attach()
        {
            _bestiaryModel.Changed += UpdateView;
        }

        // PORTED_RVA: 0x5f6db00
        private void Detach()
        {
            _bestiaryModel.Changed -= UpdateView;
        }

        // PORTED_RVA: 0x5f6da30
        private void UpdateView()
        {
            UpdateNotification();
        }

        // PORTED_RVA: 0x5f6db90
        private void UpdateNotification()
        {
            int count = _bestiaryModel.GetNotificationsCount();
            _eventButtonContainer.NotificationBubbleView.Draw(count, false);
        }

        // PORTED_RVA: 0x5f6dbd0
        protected override void StateDeactivated()
        {
            if (_bestiaryModel != null && _bestiaryModel.Available)
            {
                Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(BestiaryDialogId, null));
            }
        }

        // PORTED_RVA: 0x5f6dcb0
        protected override void OnDispose()
        {
            _timer.Deactivate();
            Detach();
        }

        // PORTED_RVA: 0x5f6dcd8
        public BestiaryButtonController()
        {
        }
    }
}
