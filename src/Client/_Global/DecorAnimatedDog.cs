// PORTED_CLASS: DecorAnimatedDog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class DecorAnimatedDog : global::UnityEngine.MonoBehaviour
{
    private static readonly int ActionKey = global::UnityEngine.Animator.StringToHash("action");
    private static readonly int SubactionKey = global::UnityEngine.Animator.StringToHash("subaction");
    public global::UnityEngine.Animator Animator;
    public global::UnityEngine.Vector2 DelayRange = new global::UnityEngine.Vector2(3f, 10f);
    private readonly global::UnityEngine.WaitForSeconds _waitForSeconds = new global::UnityEngine.WaitForSeconds(3f);

    // PORTED_RVA: 0x44b6e70
    public DecorAnimatedDog()
    {
    }

    // PORTED_RVA: 0x44b6d18
    private void Start()
    {
        StartCoroutine(AnimationPlay());
    }

    // PORTED_RVA: 0x44b6d38
    private global::System.Collections.IEnumerator AnimationPlay()
    {
        int action = global::UnityEngine.Random.Range(1, 6);
        Animator.SetInteger(ActionKey, action);
        int subaction = global::UnityEngine.Random.Range(0, 3);
        Animator.SetInteger(SubactionKey, subaction);
        yield return _waitForSeconds;
        StartCoroutine(Delay(global::UnityEngine.Random.Range(DelayRange.x, DelayRange.y)));
    }

    // PORTED_RVA: 0x44b6dcc
    private global::System.Collections.IEnumerator Delay(float delay)
    {
        Animator.SetInteger(ActionKey, 0);
        yield return new global::UnityEngine.WaitForSeconds(delay);
        StartCoroutine(AnimationPlay());
    }
}
