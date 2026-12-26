// PORTED_CLASS: MusiciansController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class MusiciansController : global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians.MusicianControllerBase
{
    [global::UnityEngine.SerializeField]
    private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians.MusicianControllerBase> _musicians;

    // PORTED_RVA: 0x44b0aa4
    public MusiciansController()
    {
    }

    // PORTED_RVA: 0x44b05c4
    public override void Init()
    {
        foreach (var musician in _musicians)
        {
            musician.Init();
        }
    }

    // PORTED_RVA: 0x44b06f8
    public override void Play(global::Assets.Core.Manager.Audio.ISoundUnit sound)
    {
        foreach (var musician in _musicians)
        {
            musician.Play(sound);
        }
    }

    // PORTED_RVA: 0x44b083c
    public override void StopPlaying()
    {
        foreach (var musician in _musicians)
        {
            musician.StopPlaying();
        }
    }

    // PORTED_RVA: 0x44b0970
    public override void Dispose()
    {
        foreach (var musician in _musicians)
        {
            musician.Dispose();
        }
    }
}
