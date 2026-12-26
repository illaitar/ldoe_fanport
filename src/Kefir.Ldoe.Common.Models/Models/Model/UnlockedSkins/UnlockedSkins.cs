// PORTED_CLASS: Models.Model.UnlockedSkins.UnlockedSkins
using System.Collections.Generic;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.Skin;
using Models.Model.SkinGroup;

namespace Models.Model.UnlockedSkins
{
    public class UnlockedSkins : DescribedModel<ReferenceSetProperty<ISkinDescription>, ISkinGroupDescription>, IUnlockedSkins, IDescribedModel<ISkinGroupDescription>, IModel, IProperty, IIdentified, IDescribed<ISkinGroupDescription>
    {
        private SkinUnlockedHandler SkinUnlocked;

        // PORTED_RVA: 0x8b31d34
        // PORTED_RVA: 0x8b31dd0
        public event UnlockedSkinsChangedHandler UnlockedChanged;

        // PORTED_RVA: 0x8b32014
        public IEnumerable<ISkinDescription> Unlocked => _data;

        // PORTED_RVA: 0x8b31e6c
        public UnlockedSkins(string id, IEntity entity, ISkinGroupDescription description)
            : base(entity, description, new ReferenceSetProperty<ISkinDescription>(id, description.Skins))
        {
            _data.Updated += OnDataUpdated;
        }

        // PORTED_RVA: 0x8b3201c
        public void Unlock(ISkinDescription skin)
        {
            _data.Add(skin);
            CallSkinUnlocked(skin);
            CallUnlockedChanged();
        }

        // PORTED_RVA: 0x8b32104
        public bool IsUnlocked(ISkinDescription skin)
        {
            if (!skin.IsLocked)
            {
                return true;
            }
            return _data.Contains(skin);
        }

        // PORTED_RVA: 0x8b321e0
        private void OnDataUpdated(ICollection<ISkinDescription> collection)
        {
            CallUnlockedChanged();
        }

        // PORTED_RVA: 0x8b320e4
        private void CallUnlockedChanged()
        {
            UnlockedChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x8b320bc
        private void CallSkinUnlocked(ISkinDescription skin)
        {
            SkinUnlocked?.Invoke(this, skin);
        }
    }
}
