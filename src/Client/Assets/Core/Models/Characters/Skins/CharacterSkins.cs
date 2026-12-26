// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CharacterSkins
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins.Descriptions;
using Assets.Core.Models.Characters.Skins.Descriptions.View;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Characters.Skins
{
    public class CharacterSkins : IModel, ISerializableObject
    {
        protected readonly Dictionary<string, CharacterSkin> _skins;
        protected Dictionary<string, CharacterSkin> _currentSkins;
        protected readonly Dictionary<string, List<CharacterSkin>> _categorizedSkins;
        protected readonly EntityContext _context;
        protected readonly HashSet<string> _defaultSkinIds;
        private readonly Dictionary<string, string> _skinCategoryToAnalyticActionAssociations;

        // PORTED_RVA: 0x5e4e05c
        // PORTED_RVA: 0x5e4ee20
        public event Action Changed;

        // PORTED_RVA: 0x5e4fd00
        // PORTED_RVA: 0x5e4fdb0
        public event Action<CharacterSkin> NewSkinOpened;

        // PORTED_RVA: 0x5e4fe60
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5e4fe68
        public IEnumerable<KeyValuePair<string, CharacterSkin>> CurrentSkins => _currentSkins;

        // PORTED_RVA: 0x5e4fe70
        protected CharacterSkins(EntityContext context)
        {
            _context = context;
            CharacterSkinDescriptions descriptions = _context.References.CharacterSkinDescriptions;
            _skins = new Dictionary<string, CharacterSkin>();
            _defaultSkinIds = new HashSet<string>(descriptions.DefaultSkins.Values);
            _currentSkins = new Dictionary<string, CharacterSkin>();
            _categorizedSkins = new Dictionary<string, List<CharacterSkin>>();
            _skinCategoryToAnalyticActionAssociations = _context.References.ContentViews["skin_category_to_analytic_action_associations"].ParamsNode.GetDictionaryStringString("characters_skins");
        }

        // PORTED_RVA: 0x5e3e4fc
        public CharacterSkins(EntityContext context, IDictionary<string, object> initNode)
            : this(context)
        {
            foreach (KeyValuePair<string, CharacterSkinDescription> pair in _context.References.CharacterSkinDescriptions.Skins)
            {
                CharacterSkin skin = new CharacterSkin(_context, pair.Key);
                _skins[pair.Key] = skin;
                skin.Changed += OnSkinChanged;
            }

            foreach (string defaultSkinId in _defaultSkinIds)
            {
                ICharacterSkinViewDescription view = _context.References.CharacterSkinViewDescriptions[defaultSkinId];
                _currentSkins[view.SkinCategory] = _skins[defaultSkinId];
            }

            foreach (string currentSkinId in initNode.GetStringList("current_skins"))
            {
                ICharacterSkinViewDescription view = _context.References.CharacterSkinViewDescriptions[currentSkinId];
                _currentSkins[view.SkinCategory] = _skins[currentSkinId];
            }
        }

        // PORTED_RVA: 0x5e50110
        private void OnSkinChanged(CharacterSkin skin)
        {
            if (skin.IsAvailable)
            {
                NewSkinOpened?.Invoke(skin);
            }
        }

        // PORTED_RVA: 0x5e50164
        public bool IsDefaultSkin(string skinId)
        {
            return _defaultSkinIds.Contains(skinId);
        }

        // PORTED_RVA: 0x5e501bc
        public void SetSkin(string skinId, bool sendAnalytics)
        {
            CharacterSkin skin = _skins[skinId];
            string previousId = GetCurrentSkinByCategory(skin.ViewDescription.SkinCategory).ViewDescription.Id;
            _currentSkins[skin.ViewDescription.SkinCategory] = skin;
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
            CallChanged();

            if (sendAnalytics && skinId != previousId)
            {
                _context.AnalyticsManager.SendSkinsUse(skin.ViewDescription.SkinCategory, skinId, skin.ViewDescription.RareNumber.ToString());
            }
        }

        // PORTED_RVA: 0x5e50888
        public void SetSkinWithPerks(string skinId)
        {
            CharacterSkin skin = _skins[skinId];
            CharacterSkin current = GetCurrentSkinByCategory(skin.ViewDescription.SkinCategory);
            RemoveSkinPerk(current);
            SetSkinPerk(skin);
            SetSkin(skinId, true);
        }

        // PORTED_RVA: 0x5e50ad8
        public void SetSkinPerk(CharacterSkin skin)
        {
            if (_context.References.Perks.TryGetValue(skin.Description.PerkId, out PerkDescription perk))
            {
                if (perk.AccessRequirement.Check(_context.Player, _context.Arguments))
                {
                    perk.AcceptReward.Award(_context.Player, _context.Arguments);
                }
            }
        }

        // PORTED_RVA: 0x5e50998
        public void RemoveSkinPerk(CharacterSkin skin)
        {
            if (skin != null && _context.References.Perks.TryGetValue(skin.Description.PerkId, out PerkDescription perk))
            {
                perk.ResetReward.Award(_context.Player, _context.Arguments);
            }
        }

        // PORTED_RVA: 0x5e50ccc
        public CharacterSkin GetCurrentSkin(string partType)
        {
            CharacterSkin best = null;
            foreach (CharacterSkin skin in _currentSkins.Values)
            {
                if (skin.Description.BodyParts.Contains(partType) &&
                    (best == null || best.Description.Priority <= skin.Description.Priority))
                {
                    best = skin;
                }
            }

            return best;
        }

        // PORTED_RVA: 0x5e50ebc
        public CharacterSkin GetCurrentSkinByCategory(string partType, string category)
        {
            if (_currentSkins.TryGetValue(category, out CharacterSkin current) && current.Description.BodyParts.Contains(partType))
            {
                return current;
            }

            foreach (string defaultSkinId in _defaultSkinIds)
            {
                CharacterSkin skin = _skins[defaultSkinId];
                if (skin.ViewDescription.SkinCategory.Equals(category) && skin.Description.BodyParts.Contains(partType))
                {
                    return skin;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5e505a8
        public CharacterSkin GetCurrentSkinByCategory(string category)
        {
            if (_currentSkins.TryGetValue(category, out CharacterSkin current))
            {
                return current;
            }

            foreach (string defaultSkinId in _defaultSkinIds)
            {
                if (_context.References.CharacterSkinViewDescriptions[defaultSkinId].SkinCategory.Equals(category))
                {
                    return _skins[defaultSkinId];
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5e511dc
        public IEnumerable<CharacterSkin> GetSkinsByCategory(string category)
        {
            if (!_categorizedSkins.TryGetValue(category, out List<CharacterSkin> list))
            {
                list = GetNewFilledCategorizedSkinsList(category);
                _categorizedSkins[category] = list;
            }

            return list;
        }

        // PORTED_RVA: 0x5e515c8
        public bool ContainsSkin(string skinId)
        {
            return _currentSkins.Any(skinPair => skinPair.Value.Description.Id == skinId);
        }

        // PORTED_RVA: 0x5e51290
        private List<CharacterSkin> GetNewFilledCategorizedSkinsList(string category)
        {
            List<CharacterSkin> list = new List<CharacterSkin>();
            foreach (CharacterSkin skin in _skins.Values)
            {
                if (skin.ViewDescription.SkinCategory == category && skin.ViewDescription.IsMainInFamily)
                {
                    list.Add(skin);
                }
            }

            return list;
        }

        // PORTED_RVA: 0x5e516b8
        public CharacterSkin GetSkin(string skinId)
        {
            return _skins[skinId];
        }

        // PORTED_RVA: 0x5e51710
        public bool TryGetSkin(string skinId, out CharacterSkin skin)
        {
            return _skins.TryGetValue(skinId, out skin);
        }

        // PORTED_RVA: 0x5e5086c
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5e51778
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey("current_skins");
            writer.WriteArrayStart();

            bool comma = false;
            foreach (CharacterSkin skin in _currentSkins.Values)
            {
                if (comma)
                {
                    writer.NextValue();
                }

                writer.WriteValue(skin.Description.Id);
                comma = true;
            }

            writer.WriteArrayEnd();
            writer.WriteDictionaryEnd();
        }
    }
}
