// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.RitualThreatDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public class RitualThreatDescription
    {
        // PORTED_RVA: 0x4f44fd4
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x4f44fdc
        public string[] DescriptionParameters { get; }

        // PORTED_RVA: 0x4f44fe4
        public IReward Reward { get; }

        // PORTED_RVA: 0x4f44fec
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x4f44ff4
        public string IconId { get; }

        // PORTED_RVA: 0x4f44ffc
        public string LockTerm { get; }

        // PORTED_RVA: 0x4f3ee6c
        public RitualThreatDescription(GameManager manager, IDictionary<string, object> data)
        {
            DescriptionTerm = data.GetString("description", "");
            Reward = manager.References.Rewards[data.GetString("reward_id", "")].Reward;
            DescriptionParameters = data.GetStringList("description_parameters").ToArray();
            Requirement = manager.References.Requirements[data.GetString("requirement_id", "")].Requirement;
            IconId = data.GetString("icon", "");
            LockTerm = data.GetString("lock_term", "");
        }

        // PORTED_RVA: 0x4f3d96c
        public string GetThreatDescription(GameManager manager, bool useLock = false)
        {
            string description = LocalizationManager.GetTermTranslation(DescriptionTerm);
            if (DescriptionParameters.Length != 0)
            {
                description = string.Format(description, DescriptionParameters);
            }

            string lockText = !string.IsNullOrEmpty(LockTerm)
                ? LocalizationManager.GetTermTranslation(LockTerm)
                : string.Empty;

            if (!useLock)
            {
                return description;
            }

            return Requirement.Check(manager.Player, manager.EntityContext.Arguments) ? description : lockText;
        }
    }
}
