// PORTED_CLASS: PoseChoiser
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class PoseChoiser : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.Animator Anim;
    [global::UnityEngine.RangeAttribute(0f, 7f)]
    public int PoseNumber;
    private int State = global::UnityEngine.Animator.StringToHash("State");
    private int Play = global::UnityEngine.Animator.StringToHash("Play");

    // PORTED_RVA: 0x44b19c8
    public PoseChoiser()
    {
    }

    // PORTED_RVA: 0x44b1974
    private void Start()
    {
        int pose = PoseNumber;
        if (pose == 0)
        {
            pose = global::UnityEngine.Random.Range(1, 7);
        }
        Anim.SetInteger(State, pose);
        Anim.SetTrigger(Play);
    }
}
