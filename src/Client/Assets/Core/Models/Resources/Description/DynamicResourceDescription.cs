// PORTED_CLASS: Assets.Core.Models.Resources.Description.DynamicResourceDescription
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Resources.DynamicResource;
using Assets.Core.Models.Transport;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Resources.Description
{
    public sealed class DynamicResourceDescription : TypedDescription, IResourceDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IResourceDescription _resource;

        // PORTED_RVA: 0x5c3dc04
        public bool IsChange => _resource.IsChange;

        // PORTED_RVA: 0x5c3dca4
        public bool Serializable => _resource.Serializable;

        // PORTED_RVA: 0x5c3dd48
        public bool NeedForcedSaveWhenLessThenZero => _resource.NeedForcedSaveWhenLessThenZero;

        // PORTED_RVA: 0x5c3ddec
        public bool ChangeAmountNeedForPlayerAccept => _resource.ChangeAmountNeedForPlayerAccept;

        // PORTED_RVA: 0x5c3de90
        public DynamicResourceDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _resource = BuildTypedDescription<IResourceDescription>(id, descrNode.GetNode("resource"));
        }

        // PORTED_RVA: 0x5c3df3c
        public IResource BuildResource(IEntity entity, IDictionary<string, object> initNode)
        {
            IResource resource = _resource.BuildResource(entity, initNode);
            RestoreDefaultValueIfNeeded(entity, resource);
            IDynamicResourceModifiersExtractor extractor = GetModifiersExtractor(entity);
            return new DynamicResource.DynamicResource(resource, extractor);
        }

        // PORTED_RVA: 0x5c3e050
        private void RestoreDefaultValueIfNeeded(IEntity entity, IResource resource)
        {
            if (entity is CharacterModel characterModel && !resource.IsSerializable)
            {
                if (characterModel.AvatarDescription.Stats.TryGetValue(Id, out IAmount statAmount))
                {
                    resource.SetAmount(statAmount.Generate(characterModel.Context.Player));
                }
            }
        }

        // PORTED_RVA: 0x5c3e2dc
        private IDynamicResourceModifiersExtractor GetModifiersExtractor(IEntity entity)
        {
            if (entity is CharacterModel characterModel)
            {
                return new CompositeDynamicResourceModifiersExtractor(
                    new EffectDynamicResourceModifiersExtractor(characterModel),
                    new EquipDynamicResourceModifiersExtractor(characterModel.Context.Player, characterModel.Context.References, characterModel),
                    new StateDynamicResourceModifiersExtractor(characterModel));
            }

            if (entity is TransportModel transportModel)
            {
                return new CompositeDynamicResourceModifiersExtractor(
                    new PerkDynamicResourceModifiersExtractor(transportModel.Perks),
                    new TransportModuleModifiersExtractor(transportModel));
            }

            return VoidDynamicResourceModifiersExtractor.Instance;
        }
    }
}
