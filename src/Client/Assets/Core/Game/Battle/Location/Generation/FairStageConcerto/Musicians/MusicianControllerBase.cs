// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians.MusicianControllerBase
namespace Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians
{
    public abstract class MusicianControllerBase : global::UnityEngine.MonoBehaviour
    {
        public abstract void Init();
        public abstract void Play(global::Assets.Core.Manager.Audio.ISoundUnit sound);
        public abstract void StopPlaying();
        public abstract void Dispose();

        // PORTED_RVA: 0x4b6f524
        protected MusicianControllerBase()
        {
        }
    }
}
