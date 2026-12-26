// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.DailyLoginWeekController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week
{
    public class DailyLoginWeekController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.DailyLoginWeekContainer _container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.DailyLogin.DailyLoginDialogWeekDescription _description;

        // PORTED_RVA: 0x4f9e354
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.DailyLogin.DailyLoginDialogWeekDescription dailyLoginDialogWeekDescription)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _description = dailyLoginDialogWeekDescription;
            _container.SetActive(true);
            int count = global::System.Math.Min(_description.Items.Count, _container.Rewards.Count);
            if (count < 0)
            {
                count = 0;
            }
            for (int i = 0; i < count; i++)
            {
                _container.Rewards[i].Init(_manager, _description.Items[i]);
            }
        }

        // PORTED_RVA: 0x4f9e748
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _container.SetActive(false);
            foreach (global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.RewardCell.DailyLoginRewardController reward in _container.Rewards)
            {
                reward.Dispose();
            }
        }

        // PORTED_RVA: 0x4f9e8b0
        public DailyLoginWeekController()
        {
        }
    }
}
