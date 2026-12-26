// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PetColorRareRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PetColorRareRequirement : Requirement
    {
        private readonly string _colorArgument;

        // PORTED_RVA: 0x476cfe4
        public PetColorRareRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _colorArgument = descrNode.GetString("color_argument", "");
        }

        // PORTED_RVA: 0x476d094
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            string colorId = arguments.GetString(_colorArgument, "");
            return References.Instance.PetColors[colorId].IsRare;
        }
    }
}
