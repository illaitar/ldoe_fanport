// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.EquipmentSkinIconController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class EquipmentSkinIconController
    {
        private readonly string _bodyPartType;
        private readonly global::Assets.Core.Models.Characters.Skins.CharacterSkins _skins;
        private readonly global::UnityEngine.UI.Image _patternIcon;
        private readonly global::Assets.Core.Manager.GameManager _manager;

        // PORTED_RVA: 0x4ab707c
        public EquipmentSkinIconController(string bodyPartType, global::Assets.Core.Manager.GameManager manager, global::UnityEngine.UI.Image image)
        {
            _manager = manager;
            _bodyPartType = bodyPartType;
            _skins = _manager.Player.Character.Skins;
            _patternIcon = image;
        }

        // PORTED_RVA: 0x4ab7110
        public void Init()
        {
            _skins.Changed += SkinsChanged;
            SkinsChanged();
        }

        // PORTED_RVA: 0x4ab71a8
        private void SkinsChanged()
        {
            global::Assets.Core.Models.Characters.Skins.CharacterSkin currentSkin = _skins.GetCurrentSkin(_bodyPartType);
            bool isDefault = _skins.IsDefaultSkin(currentSkin.Description.Id);
            _patternIcon.enabled = !isDefault;
            if (!isDefault)
            {
                _patternIcon.sprite = _manager.LoadManager.GetSprite(currentSkin.ViewDescription.Icon);
            }
        }

        // PORTED_RVA: 0x4ab72ec
        public void Dispose()
        {
            _skins.Changed -= SkinsChanged;
        }
    }
}
