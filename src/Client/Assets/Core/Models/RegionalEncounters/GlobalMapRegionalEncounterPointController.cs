// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.GlobalMapRegionalEncounterPointController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.RegionalEncounters
{
    public class GlobalMapRegionalEncounterPointController : GlobalMapPointController
    {
        private readonly GlobalMapRegionalEncounterPointContainer _regionalEncounterContainer;
        private RegionalEncountersModel _model;
        private GlobalMapPointController _parentController;

        public override Transform RootTransform
        {
            // PORTED_RVA: 0x5e1d9dc
            get => _parentController.RootTransform;
        }

        // PORTED_RVA: 0x5e1b2dc
        public GlobalMapRegionalEncounterPointController(GameManager manager, GlobalMapUiController globalMapUiController, Player player, GlobalMapPlayerModelView playerModelView, GlobalMapLocationDescription locationDescription, GlobalMapRegionalEncounterPointContainer container)
            : base(manager, globalMapUiController, player, playerModelView, locationDescription, container)
        {
            _regionalEncounterContainer = container;
        }

        // PORTED_RVA: 0x5e1b3fc
        public virtual void Setup(RegionalEncountersModel model, GlobalMapPointController parentController)
        {
            _model = model;
            _parentController = parentController;
        }

        // PORTED_RVA: 0x5e1d9f8
        public void MoveTo(GlobalMapPointController parentController)
        {
            _parentController = parentController;
            Attach();
        }

        // PORTED_RVA: 0x5e1da1c
        public override void Attach()
        {
            _regionalEncounterContainer.SetActive(true);
            _regionalEncounterContainer.Follow(_parentController.FollowPosition);
            RegionalEncounterInfoDescription.RarityState rarityState = RegionalEncounterInfoDescription.RarityState.Common;
            if (_model.TryGetFirstEncounterByLocation(_locationDescription.Id, out string questId))
            {
                rarityState = _model.Description.EncountersStage.EncountersInfo[questId].Rarity;
            }

            _regionalEncounterContainer.SetRarityState(rarityState);
            _parentController.SetMarkerActive(false);
        }

        // PORTED_RVA: 0x5e1b8c0
        public override void Detach()
        {
            _regionalEncounterContainer.SetActive(false);
            _parentController.SetMarkerActive(true);
        }
    }
}
