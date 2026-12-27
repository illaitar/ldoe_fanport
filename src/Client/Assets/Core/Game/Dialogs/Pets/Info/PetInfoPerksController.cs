// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Info.PetInfoPerksController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.GridRadial;
using Assets.Core.Game.Dialogs.Pets.DogsAbilities;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Pets.Info
{
    public class PetInfoPerksController : ControllerBase
    {
        [Space]
        public RadialGrid PerksGrid;
        public List<PetInfoPerkController> Perks;

        private GameManager _manager;
        private IRequirement _foodRequirement;
        private bool _animate;
        private bool _initialized;
        private long _lastTs;

        // PORTED_RVA: 0x4ef25a0
        public void Init(GameManager manager, IEnumerable<string> perks, IRequirement foodRequirement, bool animate)
        {
            _manager = manager;
            _foodRequirement = foodRequirement;
            _animate = animate;

            PetPerksViewDescription perksView = new PetPerksViewDescription(_manager.References.Dialogs["pet_perks"].Params);
            DogPerkRarityColorSetViewDescription colorSetView = new DogPerkRarityColorSetViewDescription(_manager.References.Dialogs["pet_perk_rarity_color_sets"].Params);

            int index = 0;
            foreach (string perkId in perks)
            {
                Perks[index].Init(_manager, perksView.PerkDescriptions[perkId], colorSetView);
                index++;
            }

            while (index < Perks.Count)
            {
                Perks[index].Dispose();
                index++;
            }

            if (PerksGrid != null)
            {
                PerksGrid.Reposition();
            }

            _initialized = true;
        }

        // PORTED_RVA: 0x4ef2ae4
        private void Update()
        {
            if (!_initialized || !_animate || _foodRequirement == null)
            {
                return;
            }

            long now = (long)_manager.TsNow.Now;
            if (_lastTs == now)
            {
                return;
            }

            _lastTs = now;
            bool satisfied = _foodRequirement.Check(_manager.Player, null);
            foreach (PetInfoPerkController perk in Perks)
            {
                perk.Animate(satisfied);
            }
        }

        // PORTED_RVA: 0x4ef2d78
        public override void Dispose()
        {
            if (_initialized)
            {
                _initialized = false;
                foreach (PetInfoPerkController perk in Perks)
                {
                    perk.Dispose();
                }
            }
        }

        // PORTED_RVA: 0x4ef2eb8
        public PetInfoPerksController()
        {
        }
    }
}
