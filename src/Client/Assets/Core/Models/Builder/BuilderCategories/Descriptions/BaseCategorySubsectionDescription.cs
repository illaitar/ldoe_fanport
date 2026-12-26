// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.BaseCategorySubsectionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Views.BlockReasons;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public abstract class BaseCategorySubsectionDescription : TypedDescription, ICategorySubsectionDescription, IDescription, IIdentified, ITyped
    {
        private readonly ViewBlockReasonDescriptionsCollection _blockReasons;
        private readonly string _blockReasonTerm;

        // PORTED_RVA: 0x5f335f4
        public string NameTerm { get; }
        // PORTED_RVA: 0x5f335fc
        public string DescriptionTerm { get; }
        // PORTED_RVA: 0x5f33604
        public string SubsectionIcon { get; }
        // PORTED_RVA: 0x5f3360c
        public string CachedObjectName { get; }
        // PORTED_RVA: 0x5f33614
        public IBuildBehaviour BuildBehaviour { get; }
        // PORTED_RVA: 0x5f3361c
        public IRequirement AvailableRequirement { get; }

        // PORTED_RVA: 0x5f33624
        protected BaseCategorySubsectionDescription(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", string.Empty), descrNode)
        {
            NameTerm = descrNode.GetString("subsection_name", string.Empty);
            DescriptionTerm = descrNode.GetString("subsection_description", string.Empty);
            SubsectionIcon = descrNode.GetString("subsection_icon", string.Empty);
            CachedObjectName = descrNode.GetString("subsection_cached_object_name", string.Empty);
            IDictionary<string, object> availableRequirementNode = descrNode.TryGetNode("available_requirement");
            AvailableRequirement = FactoryManager.Factory.Build<IRequirement>(availableRequirementNode.GetString("type", string.Empty), availableRequirementNode);
            _blockReasons = new ViewBlockReasonDescriptionsCollection(descrNode.GetNodeList("block_reasons"));
            _blockReasonTerm = descrNode.GetString("block_reason_term", string.Empty);
            IDictionary<string, object> buildBehaviourNode = descrNode.TryGetNode("build_behaviour");
            BuildBehaviour = FactoryManager.Factory.Build<IBuildBehaviour>(buildBehaviourNode.GetString("type", string.Empty));
        }

        public abstract bool CheckItemAdd(StructureView structure);

        // PORTED_RVA: 0x5f33a20
        public string GetLocalizedBlockReasonDescription(Player player)
        {
            if (_blockReasons.Count < 1)
            {
                return LocalizationManager.GetTermTranslation(_blockReasonTerm);
            }
            return _blockReasons.GetReasonDescriptionLocalized(player);
        }
    }
}
