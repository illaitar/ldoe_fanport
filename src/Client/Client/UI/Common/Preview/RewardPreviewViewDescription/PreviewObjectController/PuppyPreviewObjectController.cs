// PORTED_CLASS: Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController.PuppyPreviewObjectController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Pets;
using Assets.Core.Game.Dialogs.Pets.Info;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PetColor.View;
using Extensions;
using UnityEngine;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController
{
    public class PuppyPreviewObjectController : BaseCoreController, IPreviewObjectController, global::Common.ReactCore.IController
    {
        private readonly GameManager _manager;
        private readonly Transform _root;
        private GameObject _furniturePreviewGameObject;
        private PuppyUiController _petUiController;
        private readonly string _stack;

        // PORTED_RVA: 0x4a1a5e8
        public PuppyPreviewObjectController(GameManager manager, string stack, Transform root)
        {
            _manager = manager;
            _root = root;
            _stack = stack;
        }

        // PORTED_RVA: 0x4a1bd90
        protected override void OnActivate()
        {
            ChildPetInventoryStackDescription description = _manager.References.InventoryStacks.Get<ChildPetInventoryStackDescription>(_stack);
            ChildPetInventoryStack petStack = new ChildPetInventoryStack(_stack, description, EmptyRaw<object>.Default);
            petStack.SetColor(GetPuppyColor(petStack.Description.Breed));
            _petUiController = PetDrawHelper.GetPetUiController<PuppyUiController>(_manager, petStack, _root, true);
        }

        // PORTED_RVA: 0x4a1bf68
        private string GetPuppyColor(string breedId)
        {
            Dictionary<string, PetColorViewDescription> petColorsView = _manager.References.PetColorsView;
            foreach (string colorKey in petColorsView.Keys.Where(colorKey => petColorsView[colorKey].Breed == breedId))
            {
                return colorKey;
            }
            throw new Exception("There is no color for pet breed");
        }

        // PORTED_RVA: 0x4a1c388
        protected override void OnDeactivate()
        {
            _petUiController.Dispose();
        }
    }
}
