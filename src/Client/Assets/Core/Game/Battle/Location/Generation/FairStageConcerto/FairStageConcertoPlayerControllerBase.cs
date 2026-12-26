// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoPlayerControllerBase
namespace Assets.Core.Game.Battle.Location.Generation.FairStageConcerto
{
    public abstract class FairStageConcertoPlayerControllerBase
    {
        protected readonly global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoPlayerDescription _description;
        protected readonly global::Assets.Core.Manager.GameManager _manager;
        protected readonly global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer _stageContainer;

        // PORTED_RVA: 0x4b6bf3c
        // PORTED_RVA: 0x4b6c3c0
        public event global::System.Action<global::Assets.Core.Manager.Audio.ISoundUnit> StartPlaying;

        // PORTED_RVA: 0x4b6bfec
        // PORTED_RVA: 0x4b6c470
        public event global::System.Action StopPlaying;

        // PORTED_RVA: 0x4b6b66c
        protected FairStageConcertoPlayerControllerBase(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer stageContainer, global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoPlayerDescription description)
        {
            _manager = manager;
            _stageContainer = stageContainer;
            _description = description;
        }

        // PORTED_RVA: 0x4b6c538
        protected void CallStartPlaying(global::Assets.Core.Manager.Audio.ISoundUnit sound)
        {
            StartPlaying?.Invoke(sound);
        }

        // PORTED_RVA: 0x4b6c554
        protected void CallStopPlaying()
        {
            StopPlaying?.Invoke();
        }

        public abstract void Init(global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer container);
        public abstract void Update(double deltaTime);
        public abstract void SetPitch(float getPitch);
        public abstract void Dispose();
        public abstract void NextTrack();
        public abstract void UpdateCamera(float playerDistance, float deltaTime);
    }
}
