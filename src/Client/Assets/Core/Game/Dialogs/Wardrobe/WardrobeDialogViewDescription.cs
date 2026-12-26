// PORTED_CLASS: Assets.Core.Game.Dialogs.Wardrobe.WardrobeDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Wardrobe
{
    public class WardrobeDialogViewDescription
    {
        private readonly List<string> _rareTerms;

        // PORTED_RVA: 0x4f099d8
        public IDictionary<string, string> CategoryNames { get; }

        // PORTED_RVA: 0x4f099e0
        public WardrobeDialogViewDescription(IDictionary<string, object> node)
        {
            CategoryNames = node.GetDictionaryStringString("category_names");
            _rareTerms = node.GetStringList("rare_terms");
        }

        // PORTED_RVA: 0x4f0b060
        public string GetRareTerm(int rareNumber)
        {
            if (_rareTerms.Count == 0)
            {
                return string.Empty;
            }

            if (rareNumber < 0 || rareNumber >= _rareTerms.Count)
            {
                rareNumber = 0;
            }

            return _rareTerms[rareNumber];
        }
    }
}
