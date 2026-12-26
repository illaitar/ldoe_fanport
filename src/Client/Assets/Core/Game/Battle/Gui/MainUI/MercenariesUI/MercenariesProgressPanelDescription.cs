// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.MercenariesProgressPanelDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Labels;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class MercenariesProgressPanelDescription : Description
    {
        // PORTED_RVA: 0x4cf988c
        public ILabel TitleTermLabel { get; }

        // PORTED_RVA: 0x4cf9894
        public ILabel DescriptionTermLabel { get; }

        // PORTED_RVA: 0x4cf989c
        public ILabel SecondDescriptionTermLabel { get; }

        // PORTED_RVA: 0x4cf98a4
        public ILabel ProgressResourceIdLabel { get; }

        // PORTED_RVA: 0x4cf98ac
        public IAmount MaxProgressAmount { get; }

        // PORTED_RVA: 0x4cf8eec
        public MercenariesProgressPanelDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TitleTermLabel = BuildTypedDescription<ILabel>(new object[] { descrNode.GetValue("title_term_label", string.Empty) });
            DescriptionTermLabel = BuildTypedDescription<ILabel>(new object[] { descrNode.GetValue("description_term_label", string.Empty) });
            SecondDescriptionTermLabel = BuildTypedDescription<ILabel>(new object[] { descrNode.GetValue("second_description_term_label", string.Empty) });
            ProgressResourceIdLabel = BuildTypedDescription<ILabel>(new object[] { descrNode.GetValue("progress_resource_id_label", string.Empty) });
            MaxProgressAmount = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("max_progress_amount", string.Empty) });
        }
    }
}
