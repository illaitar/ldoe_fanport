// PORTED_CLASS: Assets.Core.Game.Battle.Builder.FuelWorkbenchStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class FuelWorkbenchStructureController : global::Assets.Core.Game.Battle.Builder.WorkbenchStructureController
    {
        private global::Assets.Core.Models.Builder.Workbench.FuelWorkbench _fuelWorkbench;
        protected global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4c36f68
        protected override async void OnAttach()
        {
            WorkbenchFurniture = (global::Assets.Core.Models.Builder.Building.WorkbenchFurnitureBuilding)Building;
            _fuelWorkbench = (global::Assets.Core.Models.Builder.Workbench.FuelWorkbench)WorkbenchFurniture.Workbench;
            _fuelWorkbench.Started += WorkbenchOnStarted;
            _fuelWorkbench.Stopped += WorkbenchOnStopped;
            await WorkbenchFurniture.Workbench.Update();
            if (_fuelWorkbench.Fuel > 0.0)
            {
                StartFx();
            }
            else
            {
                WorkbenchOnStopped(_fuelWorkbench);
            }
        }

        // PORTED_RVA: 0x4c37010
        private string GetSoundId()
        {
            if (Manager.References.WorkbenchesView[_fuelWorkbench.Id] is global::Assets.Core.Models.Builder.Workbench.View.FuelWorkbenchView view)
            {
                return view.UseSound;
            }

            return "sounds_other_fire";
        }

        // PORTED_RVA: 0x4c370f0
        protected override void OnStartFx()
        {
            base.OnStartFx();
            StopSound();
            PlaySound();
        }

        // PORTED_RVA: 0x4c371d8
        protected override void OnStopFx()
        {
            base.OnStopFx();
            StopSound();
        }

        // PORTED_RVA: 0x4c371f4
        protected virtual void PlaySound()
        {
            _sound = Manager.SoundManager.PlaySound(GetSoundId(), Container.Transform);
        }

        // PORTED_RVA: 0x4c37120
        private void StopSound()
        {
            if (_sound == null)
            {
                return;
            }

            _sound.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4c37254
        protected override void WorkbenchOnStopped(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            base.WorkbenchOnStopped(workbench);
            StopSound();
        }

        // PORTED_RVA: 0x4c37270
        protected override bool IsWorkbenchWorking()
        {
            return _fuelWorkbench.Working && _fuelWorkbench.Fuel > 0.0;
        }

        // PORTED_RVA: 0x4c372d0
        public override void Dispose()
        {
            base.Dispose();
            if (_fuelWorkbench == null)
            {
                return;
            }

            _fuelWorkbench.Started -= WorkbenchOnStarted;
            _fuelWorkbench.Stopped -= WorkbenchOnStopped;
        }

        // PORTED_RVA: 0x4c373cc
        public FuelWorkbenchStructureController()
        {
        }
    }
}
