// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.DogsAbilities.DogPerksRankController
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Pets.DogsAbilities
{
    public class DogPerksRankController : ControllerBase
    {
        [SerializeField]
        private GameObject _root;

        [SerializeField]
        private CustomText _titleLabel;

        [SerializeField]
        private GameObject _perkPrefab;

        [SerializeField]
        private Transform _perksRoot;

        private List<PetPerkViewController> _perkDescriptionControllers = new List<PetPerkViewController>();

        // PORTED_RVA: 0x4ef6bdc
        public void Init(
            DogPerkRarityColorSetViewDescription colorSetViewDescription,
            PetPerksViewDescription perks,
            DogRankViewDescription description,
            GameManager manager,
            IPetInventoryStack petStack,
            bool enableHint = true)
        {
            _titleLabel.text = LocalizationManager.GetTermTranslation(description.Title, true);
            foreach (PerkInRankViewDescription perkInRank in description.Perks)
            {
                GameObject obj = Object.Instantiate(_perkPrefab, _perksRoot, false);
                obj.SetActive(true);
                PetPerkViewController controller = obj.GetComponent<PetPerkViewController>();
                controller.Init(manager, perks.PerkDescriptions[perkInRank.PerkId], colorSetViewDescription, petStack, enableHint, perkInRank);
                _perkDescriptionControllers.Add(controller);
            }

            _root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4ef6f68
        public override void Dispose()
        {
            foreach (PetPerkViewController controller in _perkDescriptionControllers)
            {
                controller.Dispose();
            }

            _root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4ef70b4
        public DogPerksRankController()
        {
        }
    }
}
