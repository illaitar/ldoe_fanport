// PORTED_CLASS: Assets.Core.Models.PaintPatterns.TransportPattern
using System;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Users;
using Utils;

namespace Assets.Core.Models.PaintPatterns
{
    public sealed class TransportPattern
    {
        private readonly BoolFlag _flag;

        // PORTED_RVA: 0x5e341c0
        // PORTED_RVA: 0x5e34270
        public event Action<TransportPattern> Changed;

        // PORTED_RVA: 0x5e34320
        public string TransportId { get; }

        // PORTED_RVA: 0x5e34328
        public PaintPatternView ViewDescription { get; }

        // PORTED_RVA: 0x5e34330
        public PaintPatternDescription Description { get; }

        // PORTED_RVA: 0x5e34338
        public bool IsAvailable => _flag == null || _flag.IsActive;

        // PORTED_RVA: 0x5e34358
        public TransportPattern(Player player, string transportId, PaintPatternDescription description, PaintPatternView patternViewDescription)
        {
            TransportId = transportId;
            Description = description;
            ViewDescription = patternViewDescription;
            if (!string.IsNullOrEmpty(Description.RequirementFlag))
            {
                _flag = player.BoolFlags[Description.RequirementFlag];
                _flag.Changed += OnFlagChanged;
            }
        }

        // PORTED_RVA: 0x5e344b4
        public void SetFreeStatus()
        {
            string key = Description.PlayerPrefsFreeKey;
            if (!string.IsNullOrEmpty(key))
            {
                LdoePlayerPrefs.SetInt(key, 2);
            }
        }

        // PORTED_RVA: 0x5e3453c
        private void OnFlagChanged()
        {
            Changed?.Invoke(this);
        }
    }
}
