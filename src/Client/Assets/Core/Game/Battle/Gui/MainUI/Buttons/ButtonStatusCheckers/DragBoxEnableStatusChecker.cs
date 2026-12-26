// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.DragBoxEnableStatusChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class DragBoxEnableStatusChecker : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusChecker<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.DragBoxCharacterEnableStatusDescription>
    {
        private global::Assets.Core.Models.Characters.CharacterModel _character;
        private bool _dragBoxStatus;

        // PORTED_RVA: 0x4d1938c
        protected override void OnInit()
        {
            _character = Manager.Player.Character;
            _character.DragBox.InventoryChanged += DragBoxChanged;
            UpdateDragBoxStatus();
        }

        // PORTED_RVA: 0x4d194b0
        private void UpdateDragBoxStatus()
        {
            if (_character.DragBox.IsEmpty() != Description.RequirementState)
            {
                _dragBoxStatus = true;
            }
            else
            {
                _dragBoxStatus = Manager.GameSceneManager.CurrentScene.View.Id == "global_map";
            }
        }

        // PORTED_RVA: 0x4d195e4
        private void DragBoxChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            UpdateDragBoxStatus();
        }

        // PORTED_RVA: 0x4d195e8
        public override void Dispose()
        {
            _character.DragBox.InventoryChanged -= DragBoxChanged;
        }

        // PORTED_RVA: 0x4d196dc
        public override void CheckStatus()
        {
            Enabled = _dragBoxStatus;
        }

        // PORTED_RVA: 0x4d19728
        public DragBoxEnableStatusChecker()
        {
        }
    }
}
