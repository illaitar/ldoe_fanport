// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.EmptyFairStageConcertoPlayerController
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.FairStageConcerto
{
    public class EmptyFairStageConcertoPlayerController : global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoPlayerControllerBase
    {
        // PORTED_RVA: 0x4b6b668
        public EmptyFairStageConcertoPlayerController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer stageContainer, global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoPlayerDescription description) : base(manager, stageContainer, description)
        {
        }

        // PORTED_RVA: 0x4b6b6cc
        public override void Init(global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer container)
        {
            _stageContainer.MusiciansContainer.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4b6b6ec
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4b6b6f0
        public override void SetPitch(float getPitch)
        {
        }

        // PORTED_RVA: 0x4b6b6f4
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4b6b6f8
        public override void NextTrack()
        {
        }

        // PORTED_RVA: 0x4b6b6fc
        public override void UpdateCamera(float playerDistance, float deltaTime)
        {
        }
    }
}
