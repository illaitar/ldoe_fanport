// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.TransportPaintsDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class TransportPaintsDialogDescription : Description
    {
        private readonly List<string> _rareTerms;

        // PORTED_RVA: 0x52783dc
        public string InventoriesGetterId { get; }

        // PORTED_RVA: 0x52783e4
        public TransportPaintsDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            InventoriesGetterId = descrNode.GetString("inventories_getter_id", "");
            _rareTerms = descrNode.GetStringList("rare_terms");
        }

        // PORTED_RVA: 0x52784b8
        public string GetRareTerm(int rareNumber)
        {
            if (_rareTerms.Count == 0)
            {
                return "";
            }

            if (rareNumber < 0 || rareNumber >= _rareTerms.Count)
            {
                rareNumber = 0;
            }

            return _rareTerms[rareNumber];
        }
    }
}
