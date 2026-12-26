// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Descriptions.LockedDescriptionTerm
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.ActsDialog.Descriptions
{
    public class LockedDescriptionTerm : Description
    {
        // PORTED_RVA: 0x52e656c
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x52e6574
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x52e657c
        public string[] LockDescriptionParameters { get; }

        // PORTED_RVA: 0x52e5fd8
        public LockedDescriptionTerm(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            DescriptionTerm = descrNode.GetString("locked_description", "");
            LockDescriptionParameters = descrNode.GetStringList("lock_description_parameters").ToArray();
        }

        // PORTED_RVA: 0x52e64c4
        public string GetText()
        {
            string translation = LocalizationManager.GetTermTranslation(DescriptionTerm);
            if (LockDescriptionParameters == null || LockDescriptionParameters.Length == 0)
            {
                return translation;
            }
            return string.Format(translation, LockDescriptionParameters);
        }
    }
}
