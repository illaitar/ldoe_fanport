// PORTED_CLASS: Assets.Core.Game.Battle.HealerController
using Assets.Core.Manager;
using Assets.Core.Models.Healer;

namespace Assets.Core.Game.Battle
{
    public class HealerController
    {
        private readonly GameManager _manager;
        private readonly IPlayerHealerModel _healer;

        // PORTED_RVA: 0x4a36620
        public HealerController(GameManager manager)
        {
            _manager = manager;
            _healer = manager.Player.PlayerHealerModel;
            _healer.OnComplete += OnHealerComplete;
            _healer.OnSelected += OnHealerSelected;
        }

        // PORTED_RVA: 0x4a3680c
        private void OnHealerComplete()
        {
            _manager.ModelView.DialogsModel.OverlayDialogs.Get("healer_item_reward").Show();
        }

        // PORTED_RVA: 0x4a368f0
        private void OnHealerSelected(int index)
        {
            _manager.ModelView.DialogsModel.OverlayDialogs.Get("healer_dark_screen").Show();
        }

        // PORTED_RVA: 0x4a369d4
        public void Dispose()
        {
            _healer.OnComplete -= OnHealerComplete;
            _healer.OnSelected -= OnHealerSelected;
        }
    }
}
