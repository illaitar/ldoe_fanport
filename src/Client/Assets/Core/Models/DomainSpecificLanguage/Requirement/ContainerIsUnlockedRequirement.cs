// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ContainerIsUnlockedRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Unlock;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ContainerIsUnlockedRequirement : Requirement
    {
        private const string UnlockPropertyId = "unlock";

        // PORTED_RVA: 0x475757c
        public ContainerIsUnlockedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47575e4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (TryGetUnlockModel(entity, out UnlockModel unlockModel))
            {
                return unlockModel.IsUnlocked;
            }
            return false;
        }

        // PORTED_RVA: 0x4757620
        public static bool TryGetUnlockModel(IEntity entity, out UnlockModel unlockModel)
        {
            unlockModel = entity.TryGet<UnlockModel>(UnlockPropertyId);
            return unlockModel != null;
        }
    }
}
