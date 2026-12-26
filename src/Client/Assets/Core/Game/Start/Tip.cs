// PORTED_CLASS: Assets.Core.Game.Start.Tip
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Start
{
    public class Tip : Description
    {
        // PORTED_RVA: 0x4818fe0
        // PORTED_RVA: 0x4818fe8
        public string Caption { get; private set; }

        // PORTED_RVA: 0x4818ff0
        // PORTED_RVA: 0x4818ff8
        public string Text { get; private set; }

        // PORTED_RVA: 0x4819000
        // PORTED_RVA: 0x4819008
        public string Image { get; private set; }

        // PORTED_RVA: 0x4819010
        // PORTED_RVA: 0x4819018
        public IRequirement Requirement { get; private set; }

        // PORTED_RVA: 0x4819020
        public Tip(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Caption = descrNode.GetString("caption", string.Empty);
            Text = descrNode.GetString("text", string.Empty);
            Image = descrNode.GetString("image", string.Empty);
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
        }
    }
}
