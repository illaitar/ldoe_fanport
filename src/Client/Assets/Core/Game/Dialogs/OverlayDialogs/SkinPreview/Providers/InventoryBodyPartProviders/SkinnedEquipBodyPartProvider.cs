// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.InventoryBodyPartProviders.SkinnedEquipBodyPartProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SchemeProviders;
using Client.Models.References;
using LdoeClient.Models.Inventories;
using Models.Model.Skin;
using Models.Model.SkinGroup;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.InventoryBodyPartProviders
{
    public class SkinnedEquipBodyPartProvider : CustomEquipBodyPartProvider
    {
        private readonly ISchemeProvider _schemeProvider;
        private readonly References _references;
        private ISkinGroupDescription _skinGroup;
        private ISkinDescription _skin;

        // PORTED_RVA: 0x4f35284
        public SkinnedEquipBodyPartProvider(RefWrapper<bool> isNaked, IInventoryModel equip, References references, ISchemeProvider schemeProvider)
            : base(isNaked, equip, references)
        {
            _schemeProvider = schemeProvider;
            _references = references;
        }

        // PORTED_RVA: 0x4f352c4
        public override int GetBodyPart(string slotId, string bodyPart)
        {
            var replaceablePart = base.GetBodyPart(slotId, bodyPart);
            if (_skinGroup != null && _skin != null)
            {
                var skinView = _references.SyncCharacterSkinGroupViewDescriptions[_skinGroup.Id].GetSkin(_skin.Id);
                var schemeView = skinView.GetScheme(_schemeProvider.Scheme.Id);
                if (schemeView.Contains(bodyPart))
                {
                    var bodyParts = schemeView[bodyPart];
                    if (bodyParts.Contains(replaceablePart))
                    {
                        return bodyParts[replaceablePart].SkinPart;
                    }
                    if (bodyParts.Default != null)
                    {
                        return bodyParts.Default.SkinPart;
                    }
                }
            }

            return replaceablePart;
        }

        // PORTED_RVA: 0x4f35818
        public void SetSkin(ISkinGroupDescription skinGroup, ISkinDescription skin)
        {
            _skinGroup = skinGroup;
            _skin = skin;
        }

        // PORTED_RVA: 0x4f35848
        public override void Clear()
        {
            base.Clear();
            _skinGroup = null;
            _skin = null;
        }
    }
}
