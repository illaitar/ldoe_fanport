// PORTED_CLASS: Assets.Core.Models.Characters.Skins.Descriptions.CharacterSkinDescriptions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Characters.Skins.Descriptions
{
    public class CharacterSkinDescriptions : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5e54844
        public Descriptions<CharacterSkinDescription> Skins { get; }

        // PORTED_RVA: 0x5e5484c
        public IDictionary<string, string> DefaultSkins { get; }

        // PORTED_RVA: 0x5e54854
        public CharacterSkinDescriptions(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Skins = CreateDescriptions<CharacterSkinDescription>(descrNode.GetNode("skins"));
            DefaultSkins = descrNode.GetDictionaryStringString("default_skins");
        }
    }
}
