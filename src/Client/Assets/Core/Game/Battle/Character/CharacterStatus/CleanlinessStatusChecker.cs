// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterStatus.CleanlinessStatusChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.CharacterStatus
{
    public class CleanlinessStatusChecker : global::Assets.Core.Game.Battle.Character.CharacterStatus.CharacterStatusCheckerBase<global::Assets.Core.Models.Resources.ConsumableResource>
    {
        // PORTED_RVA: 0x4bdedb4
        public CleanlinessStatusChecker(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Models.Resources.ConsumableResource resource)
            : base(manager, characterController, resource)
        {
        }

        // PORTED_RVA: 0x4bdee24
        public override void Init()
        {
            base.Init();
            CharacterController.CharacterContainer.AnimatorController.Stink(ChangeTrigger);
        }

        // PORTED_RVA: 0x4bdeea0
        protected override bool CheсkTrigger()
        {
            return Resource.GetAmount() >= Resource.Maximum;
        }

        // PORTED_RVA: 0x4bdeef4
        protected override void OnTriggerChange(bool changeTrigger)
        {
            CharacterController.CharacterContainer.AnimatorController.Stink(changeTrigger);
        }
    }
}
