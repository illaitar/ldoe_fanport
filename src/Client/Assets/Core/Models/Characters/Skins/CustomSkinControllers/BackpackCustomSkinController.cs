// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CustomSkinControllers.BackpackCustomSkinController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Models.Characters.Skins.CustomSkinControllers
{
    public abstract class BackpackCustomSkinController : CustomSkinController
    {
        protected IInventoryCell _backpackCell;

        // PORTED_RVA: 0x5e56ca8
        protected BackpackCustomSkinController()
        {
        }

        // PORTED_RVA: 0x5e56cb0
        public override void Init(GameManager manager, BattleController battleController, CharacterController character, CharacterSkin skin)
        {
            _backpackCell = character.Model.Equip.GetCellByTag("backpack");
            base.Init(manager, battleController, character, skin);
        }
    }
}
