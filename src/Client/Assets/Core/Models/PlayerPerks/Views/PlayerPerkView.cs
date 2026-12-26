// PORTED_CLASS: Assets.Core.Models.PlayerPerks.Views.PlayerPerkView
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.PlayerPerks.Views
{
    public class PlayerPerkView : IDescription, IIdentified
    {
        private string _ribbonColorId;
        private string _backgroundColorId;
        private Dictionary<string, Color32> _perkColors;

        // PORTED_RVA: 0x5c99cec
        public string Id { get; private set; }

        // PORTED_RVA: 0x5c99cfc
        public string Caption { get; private set; }

        // PORTED_RVA: 0x5c99d0c
        public string Description { get; private set; }

        // PORTED_RVA: 0x5c99d1c
        public object[] DescriptionAmounts { get; private set; }

        // PORTED_RVA: 0x5c99d2c
        public string Icon { get; private set; }

        // PORTED_RVA: 0x5c99d3c
        public string InactiveIcon { get; private set; }

        // PORTED_RVA: 0x5c99d4c
        public string AnaliticsId { get; private set; }

        // PORTED_RVA: 0x5c99d5c
        public bool IsWeaponPerk { get; private set; }

        // PORTED_RVA: 0x5c99d6c
        public bool IsActive { get; private set; }

        // PORTED_RVA: 0x5c99d7c
        public Color32 RibbonColor => _perkColors[_ribbonColorId];

        // PORTED_RVA: 0x5c99dd0
        public Color32 BackgroundColor => _perkColors[_backgroundColorId];

        // PORTED_RVA: 0x5c99e24
        public Dictionary<string, PlayerPerkGradeView> Grades { get; private set; }

        // PORTED_RVA: 0x5c99e34
        public PlayerPerkView(string id, IDictionary<string, object> node, Dictionary<string, Color32> perkColors)
        {
            Id = id;
            Caption = node.GetString("caption", string.Empty);
            Description = node.GetString("description", string.Empty);
            DescriptionAmounts = node.GetObjectList("description_amounts").ToArray();
            Icon = node.GetString("icon", string.Empty);
            InactiveIcon = node.GetString("inactive_icon", Icon);
            _perkColors = perkColors;
            _ribbonColorId = node.GetString("ribbon_color", string.Empty);
            _backgroundColorId = node.GetString("background_color", string.Empty);
            Grades = new Dictionary<string, PlayerPerkGradeView>();
            IDictionary<string, object> gradesNode = node.TryGetNode("grades");
            foreach (KeyValuePair<string, object> pair in gradesNode)
            {
                Grades[pair.Key] = new PlayerPerkGradeView(gradesNode.GetNode(pair.Key));
            }
            AnaliticsId = node.GetString("analitics_id", string.Empty);
            IsWeaponPerk = node.GetBool("is_weapon_perk", false);
            IsActive = node.GetBool("is_active", false);
        }
    }
}
