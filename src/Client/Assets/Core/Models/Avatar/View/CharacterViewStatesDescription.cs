// PORTED_CLASS: Assets.Core.Models.Avatar.View.CharacterViewStatesDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Avatar.View
{
    public class CharacterViewStatesDescription : ExtensionControllerDescription
    {
        // PORTED_RVA: 0x5f3fac0
        public IAmount CurrentStateNumber { get; }

        // PORTED_RVA: 0x5f3fac8
        public CharacterViewStatesDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CurrentStateNumber = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("state_number", 0) });
        }
    }
}
