// PORTED_CLASS: PinataLyingObjectContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class PinataLyingObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ISiegeByWeaponLyingObjectContainer
{
    [global::UnityEngine.SpaceAttribute]
    public global::UnityEngine.Rigidbody HitObject;
    public float HitPower;
    public global::UnityEngine.Animator AnimatorController;
    public global::UnityEngine.CharacterJoint CutPart;
    public float TimeToDeactivate;
    [global::UnityEngine.SpaceAttribute]
    public global::UnityEngine.ParticleSystem HitEffect;
    public int HitVFXCount;
    public int DestroyVFXCount;
    [global::UnityEngine.SpaceAttribute]
    public string AnimatorTriggerHit;
    public string AnimatorTriggerDestroy;
    [global::UnityEngine.SpaceAttribute]
    public string HitSound = "sounds_builder_door_open";
    public string DestroySound = "sounds_builder_door_close";
    protected global::Assets.Core.Manager.Audio.ISoundUnit _sound;

    // PORTED_RVA: 0x44b17cc
    public PinataLyingObjectContainer()
    {
    }

    // PORTED_RVA: 0x44b11b4
    public void HitMethod(global::UnityEngine.Vector3 attackerPosition)
    {
        DoAction(AnimatorTriggerHit, attackerPosition, HitVFXCount, HitSound);
    }

    // PORTED_RVA: 0x44b11c4
    private void DoAction(string animationTrigger, global::UnityEngine.Vector3 attackerPosition, int partCount, string sound)
    {
        if (!string.IsNullOrEmpty(animationTrigger) && AnimatorController != null)
        {
            AnimatorController.SetTrigger(animationTrigger);
        }

        if ((attackerPosition - transform.position).sqrMagnitude >= 9.9999994e-11f)
        {
            HitObject.AddForce((transform.position - attackerPosition).normalized * HitPower);
        }

        HitEffect.Emit(partCount);
        PlaySound(sound);
    }

    // PORTED_RVA: 0x44b13ec
    private void PlaySound(string sound)
    {
        StopSound();
        if (!string.IsNullOrEmpty(sound))
        {
            _sound = ViewContext.SoundManager.PlaySound(sound, RootTransform, false);
        }
    }

    // PORTED_RVA: 0x44b1560
    public void InitTrigger(bool state)
    {
        if (state)
        {
            CutRigPart();
        }
    }

    // PORTED_RVA: 0x44b156c
    private void CutRigPart()
    {
        CutPart.gameObject.layer = 18;
        CutPart.connectedBody = null;
        CutPart.breakForce = 0f;
        CutPart.breakTorque = 0f;
        CutPart.transform.parent = transform;
        StartCoroutine(DeactivateRig());
    }

    // PORTED_RVA: 0x44b162c
    public void UpdateTrigger(bool state)
    {
        if (state)
        {
            DoAction(AnimatorTriggerDestroy, transform.position, DestroyVFXCount, DestroySound);
            CutRigPart();
        }
    }

    // PORTED_RVA: 0x44b1688
    private global::System.Collections.IEnumerator DeactivateRig()
    {
        yield return new global::UnityEngine.WaitForSeconds(TimeToDeactivate);
        HitObject.gameObject.SetActive(false);
    }

    // PORTED_RVA: 0x44b171c
    protected void StopSound()
    {
        if (_sound != null)
        {
            _sound.Stop();
            _sound = null;
        }
    }

    // PORTED_RVA: 0x44b17c8
    private void OnDestroy()
    {
        StopSound();
    }
}
