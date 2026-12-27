// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.ConfirmRemoveCatOptionsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class ConfirmRemoveCatOptionsDescription
    {
        // PORTED_RVA: 0x5289664
        // PORTED_RVA: 0x528966c
        public string Caption { get; private set; }
        // PORTED_RVA: 0x5289674
        // PORTED_RVA: 0x528967c
        public string Body { get; private set; }
        // PORTED_RVA: 0x5289684
        // PORTED_RVA: 0x528968c
        public string Confirm { get; private set; }

        // PORTED_RVA: 0x5287350
        public ConfirmRemoveCatOptionsDescription(IDictionary<string, object> descrNode)
        {
            Caption = descrNode.GetString("caption", string.Empty);
            Body = descrNode.GetString("body", string.Empty);
            Confirm = descrNode.GetString("confirm", string.Empty);
        }
    }
}
