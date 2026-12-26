// PORTED_CLASS: Client.UI.Common.Preview.RewardPreviewViewDescription.AtvSkinRewardPreviewViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.Constructor;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.ElementalDamageRules;
using Client.Models.References;
using Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController;
using UnityEngine;
using Extensions;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription
{
    public class AtvSkinRewardPreviewViewDescription : TypedDescription, IRewardPreviewDescription, IPreloadableRewardPreview
    {
        // PORTED_RVA: 0x4a18904
        public string Skin { get; }

        // PORTED_RVA: 0x4a1890c
        public AtvSkinRewardPreviewViewDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Skin = descrNode.GetString("skin", string.Empty);
        }

        // PORTED_RVA: 0x4a189b0
        public IPreviewObjectController GetPreviewController(GameManager manager, Transform root, ShopConstructorItemType itemType, bool usePopUpParams = false)
        {
            return new AtvSkinPreviewObjectController(manager, Skin, root);
        }

        // PORTED_RVA: 0x4a18a94
        public IEnumerable<(LoaderType, string)> GetPreloadAssets(GameManager manager, bool usePopUpParams)
        {
            yield return (LoaderType.Other, manager.Player.Transport.TransportPatterns.GetPattern(Skin).ViewDescription.PreviewPrefabAddressables);
        }

        // PORTED_RVA: 0x4a18b64
        public IElementalAttackViewDescription GetElementalAttackViewDescription(References references)
        {
            return BaseElementalAttackViewDescription.Instance;
        }
    }
}
