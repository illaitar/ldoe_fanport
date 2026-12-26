// PORTED_CLASS: Assets.Core.Game.Dialogs.SupportButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Manager;
using Client.Game.Dialogs.HelpshiftProvider;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Game.Dialogs
{
    public sealed class SupportButtonController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly ISupportButtonView _container;

        // PORTED_RVA: 0x4d39620
        private bool CanBeVisible => HelpshiftProvider.IsAvailable(_manager);

        // PORTED_RVA: 0x4d31b94
        public SupportButtonController(GameManager manager, ISupportButtonView container)
        {
            _manager = manager;
            _container = container;
        }

        // PORTED_RVA: 0x4d396d8
        protected override void OnActivate()
        {
            _container.SetVisibility(CanBeVisible);
            _container.AddClickListener(OnSupportButtonClicked);
        }

        // PORTED_RVA: 0x4d39848
        public async IAwaiter<Unit> ShowAsync(SimpleCancellationToken cancellationToken)
        {
            if (_container.IsVisible)
            {
                return Unit.unit;
            }

            while (!CanBeVisible && !cancellationToken.IsCancelled)
            {
                await Task.Yield();
            }

            if (!cancellationToken.IsCancelled)
            {
                _container.SetVisibility(true);
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x4d39930
        public void Hide()
        {
            _container.SetVisibility(false);
        }

        // PORTED_RVA: 0x4d399d8
        private void OnSupportButtonClicked()
        {
            _manager.AnalyticsManager.ClearMessageCount();
            UpdateNotificationVisibility();
            HelpshiftProvider.ShowFaQs(_manager);
        }

        // PORTED_RVA: 0x4d32b88
        public void UpdateNotificationVisibility()
        {
            _container.SetNotificationVisibility(_manager.AnalyticsManager.CountMessage > 0);
        }

        // PORTED_RVA: 0x4d39a58
        protected override void OnDeactivate()
        {
            _container.RemoveClickListener(OnSupportButtonClicked);
        }
    }
}
