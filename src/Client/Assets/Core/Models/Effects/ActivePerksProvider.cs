// PORTED_CLASS: Assets.Core.Models.Effects.ActivePerksProvider
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Effects.Sources;

namespace Assets.Core.Models.Effects
{
    public class ActivePerksProvider
    {
        private readonly IActivePerkSource[] _sources;
        private readonly List<ActiveItemPerkInfo> _activeBuffer = new List<ActiveItemPerkInfo>();

        // PORTED_RVA: 0x5ddee4c
        public event Action<ActiveItemPerkInfo> PerkActivated;

        // PORTED_RVA: 0x5ddefac
        public event Action<string, int> PerkEnded;

        // PORTED_RVA: 0x5ddf10c
        public ActivePerksProvider(GameManager manager)
        {
            _sources = new IActivePerkSource[]
            {
                new ItemPerkEffectsSource(manager),
                new ResourceBuffSource(manager),
                new LaboratoryPerksSource(manager),
                new DogPerksSource(manager),
                new TrophyRoadPremiumSource(manager),
                new RequirementBuffSource(manager),
                new SyncBuffsSource(manager)
            };
        }

        // PORTED_RVA: 0x5ddfa28
        public void Attach()
        {
            for (int i = 0; i < _sources.Length; i++)
            {
                _sources[i].Attach(OnPerkActivated, OnPerkEnded);
            }
        }

        // PORTED_RVA: 0x5ddfbb4
        public void Detach()
        {
            for (int i = 0; i < _sources.Length; i++)
            {
                _sources[i].Detach();
            }
        }

        // PORTED_RVA: 0x5ddfc9c
        public IReadOnlyList<ActiveItemPerkInfo> GetActive()
        {
            _activeBuffer.Clear();
            for (int i = 0; i < _sources.Length; i++)
            {
                _sources[i].AddActive(_activeBuffer);
            }
            return _activeBuffer;
        }

        // PORTED_RVA: 0x5ddfdd0
        private void OnPerkActivated(ActiveItemPerkInfo info)
        {
            PerkActivated?.Invoke(info);
        }

        // PORTED_RVA: 0x5ddfe10
        private void OnPerkEnded(string perkId, int grade)
        {
            PerkEnded?.Invoke(perkId, grade);
        }
    }
}
