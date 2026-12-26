// PORTED_CLASS: RotateAnimationRandomizer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class RotateAnimationRandomizer : global::UnityEngine.MonoBehaviour
{
    [global::UnityEngine.SpaceAttribute]
    public global::Assets.Core.Any.Tween.RotateAnimation RotateAnimation;
    [global::UnityEngine.SpaceAttribute]
    public int DelayMin;
    public int DelayMax;
    [global::UnityEngine.SpaceAttribute]
    public int DurationMin;
    public int DurationMax;
    [global::UnityEngine.SpaceAttribute]
    public global::UnityEngine.Vector3 FromMin;
    public global::UnityEngine.Vector3 FromMax;
    [global::UnityEngine.SpaceAttribute]
    public global::UnityEngine.Vector3 ToMin;
    public global::UnityEngine.Vector3 ToMax;

    // PORTED_RVA: 0x44a4114
    private void Start()
    {
        RotateAnimation.Delay = global::UnityEngine.Random.Range(DelayMin, DelayMax);
        RotateAnimation.Duration = global::UnityEngine.Random.Range(DurationMin, DurationMax);
        RotateAnimation.From = new global::UnityEngine.Vector3(
            global::UnityEngine.Random.Range(FromMin.x, FromMax.x),
            global::UnityEngine.Random.Range(FromMin.y, FromMax.y),
            global::UnityEngine.Random.Range(FromMin.z, FromMax.z));
        RotateAnimation.To = new global::UnityEngine.Vector3(
            global::UnityEngine.Random.Range(ToMin.x, ToMax.x),
            global::UnityEngine.Random.Range(ToMin.y, ToMax.y),
            global::UnityEngine.Random.Range(ToMin.z, ToMax.z));
        RotateAnimation.Play();
    }

    // PORTED_RVA: 0x44a422c
    public RotateAnimationRandomizer()
    {
    }
}
