// PORTED_CLASS: RandomizedAnimatedNPCController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class RandomizedAnimatedNPCController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationIntDataItemObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
{
    public global::UnityEngine.Animator Animator;
    public global::UnityEngine.SkinnedMeshRenderer SkinnedMeshRenderer;
    public global::UnityEngine.Mesh[] CharacterMeshes;
    public bool IsNPCStanding;
    public int AnimationActionIndex;
    private int StateHash;
    private int ActionHash;

    // PORTED_RVA: 0x44b1d40
    private void Start()
    {
        SkinnedMeshRenderer.sharedMesh = CharacterMeshes[global::UnityEngine.Random.Range(0, CharacterMeshes.Length)];
        Animator.SetBool(StateHash, IsNPCStanding);
        Animator.SetInteger(ActionHash, AnimationActionIndex);
    }

    // PORTED_RVA: 0x44b1dcc
    public void InitLocationIntDataItem(int value)
    {
        Animator.SetInteger(ActionHash, value);
    }

    // PORTED_RVA: 0x44b1df0
    public void UpdateLocationIntDataItem(int oldValue, int newValue, float delay)
    {
        Animator.SetInteger(ActionHash, newValue);
    }

    // PORTED_RVA: 0x44b1e10
    public void InitTrigger(bool state)
    {
        Animator.SetBool(StateHash, state);
    }

    // PORTED_RVA: 0x44b1e38
    public void UpdateTrigger(bool state)
    {
        Animator.SetBool(StateHash, state);
    }

    // PORTED_RVA: 0x44b1e60
    public RandomizedAnimatedNPCController()
    {
        StateHash = global::UnityEngine.Animator.StringToHash("ActionState");
        ActionHash = global::UnityEngine.Animator.StringToHash("ActionIndex");
    }
}
