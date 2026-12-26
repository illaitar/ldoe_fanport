// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.OpenKittenBoxInventoryItemUseBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour
{
    public class OpenKittenBoxInventoryItemUseBehaviour : global::Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.UseInventoryItemUseBehaviour
    {
        private readonly global::Assets.Core.Models.Cats.CatsModel _catsModel;

        // PORTED_RVA: 0x50bc0c8
        public OpenKittenBoxInventoryItemUseBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Battle.IMainSceneController sceneController)
            : base(manager, cell, battleController, inventoryViewModel, sceneController)
        {
            _catsModel = manager.Player.CatsModel;
        }

        // PORTED_RVA: 0x50bc384
        public override void Use()
        {
            if (!_catsModel.CanAddCat())
            {
                return;
            }
            var kittenBoxStack = (global::Assets.Core.Models.InventoryModels.InventoryStack.KittenBoxInventoryStack)_cell.Stack;
            var catGenData = _catsModel.GetCatGenerationData(kittenBoxStack.GenerationDataKey);
            var catData = _catsModel.GenerateCatData(catGenData, true);
            var kitten = _catsModel.GenerateKitten(catData, kittenBoxStack.GenerationDataKey);
            var (added, addedStack) = _catsModel.AddCat(kitten);
            if (!added)
            {
                return;
            }
            string catBoxId = kittenBoxStack.Id + "_" + kittenBoxStack.GenerationDataKey;
            string catBreed = _manager.Player.CatsModel.GetBreedId(kitten.Breed, kitten.Color);
            _manager.AnalyticsManager.SendOpenKittenBox(catBoxId, catBreed, kitten.Experience, kitten.Gender + 1);
            _catsModel.OpenKittenDialog((global::Assets.Core.Models.InventoryModels.InventoryStack.KittenInventoryStack)addedStack);
            StackUseBehaviour();
        }
    }
}
