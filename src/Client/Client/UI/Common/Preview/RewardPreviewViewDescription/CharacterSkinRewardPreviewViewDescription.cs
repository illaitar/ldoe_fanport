// PORTED_CLASS: Client.UI.Common.Preview.RewardPreviewViewDescription.CharacterSkinRewardPreviewViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Shop.Constructor;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Description;
using Assets.Core.Models.ElementalDamageRules;
using Client.Models.References;
using Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController;
using UnityEngine;
using Extensions;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription
{
    public class CharacterSkinRewardPreviewViewDescription : TypedDescription, IRewardPreviewDescription, IPreloadableRewardPreview
    {
        // PORTED_RVA: 0x4a19364
        public string Skin { get; }

        // PORTED_RVA: 0x4a1936c
        public CharacterSkinRewardPreviewViewDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Skin = descrNode.GetString("skin", string.Empty);
        }

        // PORTED_RVA: 0x4a19410
        public IPreviewObjectController GetPreviewController(GameManager manager, Transform root, ShopConstructorItemType itemType, bool usePopUpParams = false)
        {
            if (manager.ModelView.DialogsModel.Dialogs == null)
            {
                return new EmptyRewardPreviewObjectController(manager, root);
            }
            return new CharacterSkinPreviewObjectController(manager, Skin, root, itemType);
        }

        // PORTED_RVA: 0x4a195f4
        public IEnumerable<(LoaderType, string)> GetPreloadAssets(GameManager manager, bool usePopUpParams)
        {
            DialogsController dialogs = manager.ModelView.DialogsModel.Dialogs;
            if (dialogs == null)
            {
                return Array.Empty<(LoaderType, string)>();
            }
            CharacterSkin skin = manager.Player.Character.Skins.GetSkin(Skin);
            return PreviewHelper.GetCharacterPreviewAssets(manager, dialogs.SceneController, skin);
        }

        // PORTED_RVA: 0x4a19734
        public IElementalAttackViewDescription GetElementalAttackViewDescription(References references)
        {
            return BaseElementalAttackViewDescription.Instance;
        }
    }
}
