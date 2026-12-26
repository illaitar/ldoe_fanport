// PORTED_CLASS: ActivePerkWeapons
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.CreateAssetMenuAttribute(menuName = "Cheats/ActivePerkWeapons")]
public class ActivePerkWeapons : global::UnityEngine.ScriptableObject
{
    [global::UnityEngine.SerializeField]
    public global::System.Collections.Generic.List<global::ActivePerkWeapon> Weapons = new global::System.Collections.Generic.List<global::ActivePerkWeapon>();

    // PORTED_RVA: 0x44a4244
    public ActivePerkWeapons()
    {
    }
}
