// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.HealthBar.ElementalArmorHealthBarController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.HealthBar
{
    public class ElementalArmorHealthBarController : global::Assets.Core.Game.Battle.Gui.MainUI.HealthBar.IElementalArmorHealthBarController
    {
        private readonly global::Assets.Core.Game.Battle.Gui.MainUI.HealthBar.ArmorPanelContainer _container;
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Characters.CharacterModel _currentTargetCharacter;

        // PORTED_RVA: 0x4cd7128
        public ElementalArmorHealthBarController(global::Assets.Core.Game.Battle.Gui.MainUI.HealthBar.ArmorPanelContainer container, global::Assets.Core.Manager.GameManager manager)
        {
            _container = container;
            _manager = manager;
        }

        // PORTED_RVA: 0x4cd716c
        public void AttachCharacter(global::Assets.Core.Models.Characters.CharacterModel newTargetCharacter)
        {
            Detach(_currentTargetCharacter);
            Attach(newTargetCharacter);
            UpdateElementalArmorView(newTargetCharacter);
            _currentTargetCharacter = newTargetCharacter;
        }

        // PORTED_RVA: 0x4cd75b8
        public void DetachCharacter()
        {
            Detach(_currentTargetCharacter);
        }

        // PORTED_RVA: 0x4cd72e8
        private void UpdateElementalArmorView(global::Assets.Core.Models.Characters.CharacterModel characterModel)
        {
            HideArmorView();
            var context = new global::Assets.Core.Models.ElementalDamageRules.ElementalArmorViewContext(
                _manager.LoadManager.GetSprite,
                _manager.References.ElementalDamageRules,
                _container.FrameGraphic,
                _container.FrameState,
                _container.ArmorItems,
                characterModel.ElementalArmor.Value,
                0);
            var armorView = _manager.References.ElementalDamageRules.GetArmorView(characterModel.ElementalArmor.Value.ArmorDescription.Id);
            armorView.Draw(context);
        }

        // PORTED_RVA: 0x4cd71bc
        private void Detach(global::Assets.Core.Models.Characters.CharacterModel characterModel)
        {
            if (characterModel == null)
            {
                return;
            }
            characterModel.ElementalArmor.Changed -= OnArmorChanged;
        }

        // PORTED_RVA: 0x4cd7730
        private void OnArmorChanged(global::Assets.Core.Models.Property.IProperty property)
        {
            UpdateElementalArmorView(_currentTargetCharacter);
        }

        // PORTED_RVA: 0x4cd7258
        private void Attach(global::Assets.Core.Models.Characters.CharacterModel characterModel)
        {
            characterModel.ElementalArmor.Changed += OnArmorChanged;
        }

        // PORTED_RVA: 0x4cd75c0
        private void HideArmorView()
        {
            _container.FrameState.State = 0;
            foreach (var item in _container.ArmorItems)
            {
                item.ElementalArmorEquippedState.State = 0;
            }
        }
    }
}
