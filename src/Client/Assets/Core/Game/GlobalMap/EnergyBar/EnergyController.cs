// PORTED_CLASS: Assets.Core.Game.GlobalMap.EnergyBar.EnergyController
namespace Assets.Core.Game.GlobalMap.EnergyBar
{
    public class EnergyController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.GlobalMap.EnergyBar.EnergyContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Framework.Legacy.Resource.Renewable.RenewableResource _energyResource;

        // PORTED_RVA: 0x4859e50
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
            _energyResource = (global::Framework.Legacy.Resource.Renewable.RenewableResource)_manager.Player.Context.SyncModels.UserModel.Resources["energy"];
            UpdateView();
        }

        // PORTED_RVA: 0x485a0e8
        public void Attach()
        {
            _manager.Player.Context.SyncModels.UserModel.Updated += UserModelOnUpdated;
            _manager.ModelView.SecondsRate.OnTick += UserModelOnUpdated;
        }

        // PORTED_RVA: 0x485a2b8
        public void Detach()
        {
            _manager.Player.Context.SyncModels.UserModel.Updated -= UserModelOnUpdated;
            _manager.ModelView.SecondsRate.OnTick -= UserModelOnUpdated;
        }

        // PORTED_RVA: 0x485a0d0
        public void UpdateView()
        {
            UpdateEnergy();
            UpdateTimerEnabled();
        }

        // PORTED_RVA: 0x485a714
        private void UserModelOnUpdated()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x485a72c
        private void Update()
        {
            if (_energyResource == null)
            {
                return;
            }
            if (_energyResource.Amount >= _energyResource.Description.Maximum)
            {
                return;
            }
            long now = (long)_manager.SyncGameManager.UserNow.Get;
            long secondsLeft = (_energyResource.Ts - now + _energyResource.Description.RecoveryTime) / 1000;
            Container.TimeLabel.text = GetFormattedTime(secondsLeft);
        }

        // PORTED_RVA: 0x485a488
        private void UpdateEnergy()
        {
            float amount = _energyResource.Amount;
            float maximum = _energyResource.Description.Maximum;
            Container.Bar.fillAmount = amount / maximum;
            Container.Text.text = ((int)amount).ToString() + "/" + ((int)maximum).ToString();
        }

        // PORTED_RVA: 0x485a60c
        private void UpdateTimerEnabled()
        {
            Container.TimeLabel.gameObject.SetActive(_energyResource.Amount < _energyResource.Description.Maximum);
        }

        // PORTED_RVA: 0x485a99c
        private static string GetFormattedTime(long time)
        {
            int minutes = (int)(time / 60);
            int seconds = (int)(time - minutes * 60);
            return (minutes < 10 ? "0" : string.Empty) + minutes.ToString() + ":" + (seconds < 10 ? "0" : string.Empty) + seconds.ToString();
        }

        // PORTED_RVA: 0x485aab8
        public override void Dispose()
        {
            Container.Text.Release();
            Container.TimeLabel.Release();
            Container.Label.Release();
        }

        // PORTED_RVA: 0x485ab10
        public EnergyController()
        {
        }
    }
}
