// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.AwardedReward
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public sealed class AwardedReward : IModel, ISerializableObject
    {
        // PORTED_RVA: 0x473af40
        public bool IsSerializable => true;

        // PORTED_RVA: 0x473af48
        public string Id { get; }

        // PORTED_RVA: 0x473af50
        public double Amount { get; }

        // PORTED_RVA: 0x473af58
        public bool IsResource { get; }

        // PORTED_RVA: 0x473af60
        public AwardedReward(string id, double amount, bool isResource)
        {
            Id = id;
            Amount = amount;
            IsResource = isResource;
        }

        // PORTED_RVA: 0x473afac
        public AwardedReward(IDictionary<string, object> initNode)
        {
            IsResource = initNode.ContainsKey("resource");
            Id = initNode.GetString(IsResource ? "resource" : "stack", "");
            Amount = initNode.GetDouble("amount", 0.0);
        }

        // PORTED_RVA: 0x473b110
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue(IsResource ? "resource" : "stack", Id);
            writer.NextValue();
            writer.WriteKeyValue("amount", Amount);
            writer.WriteDictionaryEnd();
        }
    }
}
