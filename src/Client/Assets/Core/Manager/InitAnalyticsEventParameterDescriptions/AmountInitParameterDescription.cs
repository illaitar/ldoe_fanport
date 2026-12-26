// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.AmountInitParameterDescription
using Extensions;

namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public sealed class AmountInitParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _amount;

        // PORTED_RVA: 0x58c1344
        public AmountInitParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _amount = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount>(descrNode.GetValue<object>("amount"));
        }

        // PORTED_RVA: 0x58c1470
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            double value = _amount.Generate(manager.Player, manager.Player.Context.Arguments);
            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, global::System.Math.Round(value, global::System.MidpointRounding.AwayFromZero)));
        }
    }
}
