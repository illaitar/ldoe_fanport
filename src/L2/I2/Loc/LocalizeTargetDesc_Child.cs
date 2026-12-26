// PORTED_CLASS: I2.Loc.LocalizeTargetDesc_Child
namespace I2.Loc
{
    public class LocalizeTargetDesc_Child : LocalizeTargetDesc<LocalizeTarget_UnityStandard_Child>
    {
        // PORTED_RVA: 0x8c8eb58
        public override bool CanLocalize(Localize cmp)
        {
            return cmp.transform.childCount > 1;
        }

        // PORTED_RVA: 0x8c8eb8c
        public LocalizeTargetDesc_Child()
        {
        }
    }
}
