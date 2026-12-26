// PORTED_CLASS: Assets.Core.Models.Characters.Skins.EmptySkins
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters.Skins.Descriptions.View;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Characters.Skins
{
    public class EmptySkins : CharacterSkins
    {
        private static Dictionary<string, CharacterSkin> _defaultSkinsInstance;

        // PORTED_RVA: 0x5e52e80
        public EmptySkins(EntityContext context)
            : base(context)
        {
            _currentSkins = GetDefaultSkinsInstance();
        }

        // PORTED_RVA: 0x5e52eac
        private Dictionary<string, CharacterSkin> GetDefaultSkinsInstance()
        {
            if (_defaultSkinsInstance != null)
            {
                return _defaultSkinsInstance;
            }

            _defaultSkinsInstance = new Dictionary<string, CharacterSkin>(_defaultSkinIds.Count);
            foreach (string skinId in _defaultSkinIds)
            {
                ICharacterSkinViewDescription viewDescription = _context.References.CharacterSkinViewDescriptions[skinId];
                _defaultSkinsInstance[viewDescription.SkinCategory] = new CharacterSkin(_context, skinId);
            }

            return _defaultSkinsInstance;
        }

        // PORTED_RVA: 0x5e531f0
        private static void ResetStatics()
        {
            _defaultSkinsInstance = null;
        }
    }
}
