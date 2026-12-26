// PORTED_CLASS: SoundedDecorationStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class SoundedDecorationStructureController : global::Assets.Core.Game.Battle.Builder.DecorationStructureController
{
    public global::UnityEngine.Transform SoundSourceTransform;
    public string SoundName;
    private global::Assets.Core.Manager.Audio.ISoundUnit _soundUnit;

    // PORTED_RVA: 0x44a8e20
    protected override void OnInit()
    {
        base.OnInit();
        PlaySound();
    }

    // PORTED_RVA: 0x44a8e3c
    private void PlaySound()
    {
        StopSound();
        _soundUnit = Manager.SoundManager.PlaySound(SoundName, SoundSourceTransform);
    }

    // PORTED_RVA: 0x44a8f30
    public override void SetVisible(bool state)
    {
        if (state)
        {
            PlaySound();
        }
        else
        {
            StopSound();
        }
        base.SetVisible(state);
    }

    // PORTED_RVA: 0x44a8e84
    private void StopSound()
    {
        if (_soundUnit != null)
        {
            _soundUnit.Stop();
        }
        _soundUnit = null;
    }

    // PORTED_RVA: 0x44a8f68
    public override void Dispose()
    {
        StopSound();
        base.Dispose();
    }

    // PORTED_RVA: 0x44a8f84
    public SoundedDecorationStructureController()
    {
    }
}
