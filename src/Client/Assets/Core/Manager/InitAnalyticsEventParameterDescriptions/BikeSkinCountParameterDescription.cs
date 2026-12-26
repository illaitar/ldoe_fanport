// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.BikeSkinCountParameterDescription
namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public sealed class BikeSkinCountParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x58c1644
        public BikeSkinCountParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58c164c
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            int count = 0;
            foreach (global::Assets.Core.Models.PaintPatterns.PaintPatternDescription pattern in manager.References.Transport["motorcycle"].PaintPatterns.Values)
            {
                if (string.IsNullOrEmpty(pattern.RequirementFlag) || manager.Player.BoolFlags[pattern.RequirementFlag].IsActive)
                {
                    if (pattern.UnlockRequirement.Check(manager.Player, manager.EntityContext.Arguments))
                    {
                        count++;
                    }
                }
            }

            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, count));
        }
    }
}
