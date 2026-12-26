// PORTED_CLASS: AnimatedManipulatorController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class AnimatedManipulatorController : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.Animator Animator;
    public float AnimationStartTimeShift;
    public global::MeshAndFiltersContainer[] AnimatedObjects;

    // PORTED_RVA: 0x44b1a54
    public void Awake()
    {
        Animator.PlayInFixedTime(
            Animator.GetCurrentAnimatorStateInfo(-1).shortNameHash,
            -1,
            global::UnityEngine.Random.Range(0f, AnimationStartTimeShift));
        for (int i = 0; i < AnimatedObjects.Length; i++)
        {
            GenerateMeshForStructMeshFilters(AnimatedObjects[i]);
        }
    }

    // PORTED_RVA: 0x44b1bbc
    public void UpdateItemVisualPosition()
    {
        for (int i = 0; i < AnimatedObjects.Length; i++)
        {
            SetMeshToNextFilter(AnimatedObjects[i]);
        }
    }

    // PORTED_RVA: 0x44b1c28
    private void SetMeshToNextFilter(global::MeshAndFiltersContainer cont)
    {
        for (int i = cont.MeshFilters.Length - 1; i > 0; i--)
        {
            cont.MeshFilters[i].sharedMesh = cont.MeshFilters[i - 1].sharedMesh;
        }
        cont.MeshFilters[0].sharedMesh = GetRandomMeshFromList(cont.Meshes);
    }

    // PORTED_RVA: 0x44b1b3c
    private void GenerateMeshForStructMeshFilters(global::MeshAndFiltersContainer cont)
    {
        for (int i = 0; i < cont.MeshFilters.Length; i++)
        {
            cont.MeshFilters[i].sharedMesh = GetRandomMeshFromList(cont.Meshes);
        }
    }

    // PORTED_RVA: 0x44b1cf0
    private global::UnityEngine.Mesh GetRandomMeshFromList(global::UnityEngine.Mesh[] array)
    {
        return array[global::UnityEngine.Random.Range(0, array.Length)];
    }

    // PORTED_RVA: 0x44b1d30
    public AnimatedManipulatorController()
    {
    }
}
