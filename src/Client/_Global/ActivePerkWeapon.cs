// PORTED_CLASS: ActivePerkWeapon
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::System.Serializable]
public class ActivePerkWeapon
{
    [global::UnityEngine.SerializeField]
    public string WeaponId;
    [global::UnityEngine.TooltipAttribute("Заполняется либо PerksCode либо Perks")]
    [global::UnityEngine.SerializeField]
    public global::System.Collections.Generic.List<global::PerkData> Perks;
    [global::UnityEngine.TooltipAttribute("Заполняется либо PerksCode либо Perks")]
    [global::UnityEngine.SerializeField]
    public string PerksCode;

    // PORTED_RVA: 0x44a4234
    public ActivePerkWeapon()
    {
    }
}
