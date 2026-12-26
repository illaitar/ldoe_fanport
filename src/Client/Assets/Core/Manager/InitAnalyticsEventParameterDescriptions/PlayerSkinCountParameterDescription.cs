// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.PlayerSkinCountParameterDescription
using System.Linq;
using Extensions;

namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public sealed class PlayerSkinCountParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        private readonly string _group;

        // PORTED_RVA: 0x58c60c8
        public PlayerSkinCountParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _group = descrNode.GetString("group", "");
        }

        // PORTED_RVA: 0x58c6168
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            int count = manager.Player.Character.Skins.GetSkinsByCategory(_group).Count(skin => skin.IsAvailable);
            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, count));
        }
    }
}
