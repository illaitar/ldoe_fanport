// PORTED_CLASS: CharacterGenerationContainerSO
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.CreateAssetMenuAttribute(fileName = "CharacterGeneratorContainer", menuName = "CharacterGeneratorContainer/Create New", order = 9999)]
public class CharacterGenerationContainerSO : global::UnityEngine.ScriptableObject
{
    [global::UnityEngine.SpaceAttribute]
    public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.CharacterGenerationBodypartsGroup> BodypartsGroups = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.CharacterGenerationBodypartsGroup>();
    [global::UnityEngine.SpaceAttribute]
    public global::System.Collections.Generic.List<global::UnityEngine.Color> SkinColors = new global::System.Collections.Generic.List<global::UnityEngine.Color>();
    public global::System.Collections.Generic.List<global::UnityEngine.Color> HaircutColors = new global::System.Collections.Generic.List<global::UnityEngine.Color>();
    [global::UnityEngine.SpaceAttribute]
    public global::UnityEngine.Texture DissolveTexture;
    [global::UnityEngine.SpaceAttribute]
    public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.CharacterGenerationBodypartsGroup> DogBodypartsGroups = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.CharacterGenerationBodypartsGroup>();
    public global::System.Collections.Generic.List<global::DogMaterialProperties> DogsSkinMaterialProperties = new global::System.Collections.Generic.List<global::DogMaterialProperties>();
    public global::System.Collections.Generic.List<global::DogMaterialProperties> PuppiesSkinMaterialProperties = new global::System.Collections.Generic.List<global::DogMaterialProperties>();
    public global::System.Collections.Generic.List<global::UnityEngine.Color> DogGenderColors = new global::System.Collections.Generic.List<global::UnityEngine.Color>();
    public global::UnityEngine.Color UndefinedGenderColor = global::UnityEngine.Color.white;
    [global::UnityEngine.SpaceAttribute]
    public global::System.Collections.Generic.List<global::UnityEngine.Mesh> EnemyMinimapMeshes = new global::System.Collections.Generic.List<global::UnityEngine.Mesh>();
    public global::System.Collections.Generic.List<global::UnityEngine.Mesh> EnemyMinimapCorpseMeshes = new global::System.Collections.Generic.List<global::UnityEngine.Mesh>();
    public global::System.Collections.Generic.List<global::UnityEngine.Mesh> TurretMinimapMeshes = new global::System.Collections.Generic.List<global::UnityEngine.Mesh>();
    [global::UnityEngine.SpaceAttribute]
    public global::UnityEngine.Avatar ManAvatar;
    public global::UnityEngine.Avatar WomanAvatar;
    public global::UnityEngine.Avatar DogAvatar;
    public string MeshesFolder = "Assets/Content/Models/Characters/Survivor/Meshes";
    public string DogMeshesFolder = "Assets/Content/Models/Characters/Dog/Meshes";

    // PORTED_RVA: 0x44a8f8c
    [global::System.Diagnostics.Conditional("UNITY_EDITOR")]
    public void DebugAddressables()
    {
        foreach (var _ in BodypartsGroups)
        {
        }
        foreach (var _ in DogsSkinMaterialProperties)
        {
        }
        foreach (var _ in PuppiesSkinMaterialProperties)
        {
        }
    }

    // PORTED_RVA: 0x44a9218
    public CharacterGenerationContainerSO()
    {
    }
}
