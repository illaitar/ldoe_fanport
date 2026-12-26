// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TrophyRoadRewardsClaimedRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TrophyRoadRewardsClaimedRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x477e240
        public TrophyRoadRewardsClaimedRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x477e2a4
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            foreach (global::Assets.Core.Game.Dialogs.TrophyRoad.Models.ITrophyRoadChapter chapter in entity.Context.Player.TrophyRoad.AllChapters)
            {
                foreach (global::System.Collections.Generic.KeyValuePair<string, global::Assets.Core.Game.Dialogs.TrophyRoad.Models.ITrophyRoadChapterPart> part in chapter.Parts)
                {
                    if (!part.Value.FreeRewardsClaimed || !part.Value.PremiumRewardsClaimed)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
