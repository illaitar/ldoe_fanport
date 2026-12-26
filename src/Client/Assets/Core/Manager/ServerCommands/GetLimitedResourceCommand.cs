// PORTED_CLASS: Assets.Core.Manager.ServerCommands.GetLimitedResourceCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class GetLimitedResourceCommand : ClientCommand
    {
        private readonly string _limitType;
        private readonly int _amount;
        private readonly string _resourcePair;
        private readonly string _analyticsSource;
        private readonly string _analyticsSourceSpecific;

        // PORTED_RVA: 0x57dfb58
        public override string Type => "get_limited_resource";

        // PORTED_RVA: 0x57dfb98
        public GetLimitedResourceCommand(Player player, string limitType, int amount, string resourcePair, string analyticsSource, string analyticsSourceSpecific = "") : base(player)
        {
            _limitType = limitType;
            _amount = amount;
            _resourcePair = resourcePair;
            _analyticsSource = analyticsSource;
            _analyticsSourceSpecific = analyticsSourceSpecific;
        }

        // PORTED_RVA: 0x57dfc18
        public GetLimitedResourceCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _limitType = initNode.GetString("limit_type", "");
            _amount = initNode.GetInt("amount", 0);
            _resourcePair = initNode.GetString("resource_pair", "");
            _analyticsSource = initNode.GetString("analytics_source", "");
            _analyticsSourceSpecific = initNode.GetString("analytics_source_specific", "");
        }

        // PORTED_RVA: 0x57dfd94
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57dfd9c
        protected override void OnExecute(IValue value)
        {
        }

        // PORTED_RVA: 0x57dfda0
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57dfda4
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error" || value.AsString() == "limit_error";
        }

        // PORTED_RVA: 0x57dfef4
        public override IMessage GetMessage()
        {
            if (_limitType == "expiring")
            {
                return new GetResourceWithExpiringLimitMessage(_amount, _resourcePair, _analyticsSource, _analyticsSourceSpecific);
            }
            return new GetResourceCausedByLimitMessage(_amount, _resourcePair, _analyticsSource, _analyticsSourceSpecific);
        }

        // PORTED_RVA: 0x57dffd4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("limit_type", _limitType);
            writer.NextValue();
            writer.WriteKeyValue("amount", _amount);
            writer.NextValue();
            writer.WriteKeyValue("resource_pair", _resourcePair);
            writer.NextValue();
            writer.WriteKeyValue("analytics_source", _analyticsSource);
            writer.NextValue();
            writer.WriteKeyValue("analytics_source_specific", _analyticsSourceSpecific);
            writer.WriteDictionaryEnd();
        }
    }
}
