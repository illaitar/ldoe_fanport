// PORTED_CLASS: Assets.Core.Models.Effects.Sources.ConditionalBuffEntry
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.PlayerPerks.Views;

namespace Assets.Core.Models.Effects.Sources
{
    internal sealed class ConditionalBuffEntry
    {
        // PORTED_RVA: 0x5de3494
        public string Id { get; }

        // PORTED_RVA: 0x5de349c
        public ItemPerkGroup? Group { get; }

        // PORTED_RVA: 0x5de34a4
        public ActivePerkView View { get; }

        // PORTED_RVA: 0x5de34ac
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5de34b4
        public IRequirementObserver Observer { get; }

        // PORTED_RVA: 0x5de34bc
        public bool IsActive { get; set; }

        // PORTED_RVA: 0x5de34cc
        public IAmount Timer { get; set; }

        // PORTED_RVA: 0x5de34dc
        public double EndTs { get; set; }

        // PORTED_RVA: 0x5de34ec
        public double TotalSeconds { get; set; }

        // PORTED_RVA: 0x5de34fc
        public ConditionalBuffEntry(string id, PlayerBuffView buffView, IRequirement requirement, IRequirementObserver observer = null)
        {
            Id = id;
            Group = buffView.PerkGroup;
            Requirement = requirement;
            Observer = observer;
            View = new ActivePerkView(buffView.Icon, buffView.Caption, buffView.Description, null, buffView.ShowArrow);
        }

        // PORTED_RVA: 0x5de35e4
        public static bool TryGetRequirement(
            Descriptions<IRequirementContainer> requirements,
            string buffId,
            PlayerBuffView buffView,
            out IRequirement requirement)
        {
            if (!string.IsNullOrEmpty(buffView.RequirementId)
                && requirements.TryGetValue(buffView.RequirementId, out IRequirementContainer container))
            {
                requirement = container.Requirement;
                return true;
            }
            requirement = null;
            return false;
        }
    }
}
