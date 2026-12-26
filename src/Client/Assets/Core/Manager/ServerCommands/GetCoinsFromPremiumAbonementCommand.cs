// PORTED_CLASS: Assets.Core.Manager.ServerCommands.GetCoinsFromPremiumAbonementCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Shop.ShopAbonement;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class GetCoinsFromPremiumAbonementCommand : ClientCommand
    {
        private int _priceAmount;
        private string _abonementId;
        private string _serverResourcePairId;
        private readonly Circuit _circuit;

        // PORTED_RVA: 0x57df24c
        public override string Type => "get_coins_from_premium_abonement";

        // PORTED_RVA: 0x57df28c
        public GetCoinsFromPremiumAbonementCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _priceAmount = initNode.GetInt("amount", 0);
            _abonementId = initNode.GetString("abonement", "");
        }

        // PORTED_RVA: 0x57df350
        public GetCoinsFromPremiumAbonementCommand(Player player, int amount, string abonementId, string serverResourcePairId, Circuit circuit) : base(player)
        {
            _priceAmount = amount;
            _abonementId = abonementId;
            _serverResourcePairId = serverResourcePairId;
            _circuit = circuit;
        }

        // PORTED_RVA: 0x57df3ac
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57df3b4
        protected override void OnExecute(IValue value)
        {
            AwardClientRewards();
        }

        // PORTED_RVA: 0x57df5e8
        protected override void OnFailExecute()
        {
            AwardClientRewards();
        }

        // PORTED_RVA: 0x57df5ec
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57df6ac
        public override IMessage GetMessage()
        {
            return new GetResourceCausedByLimitMessage(_priceAmount, _serverResourcePairId, "bp", "premium");
        }

        // PORTED_RVA: 0x57df3b8
        protected void AwardClientRewards()
        {
            if (!_player.References.ShopAbonementsDescriptions.TryGetValue(_abonementId, out IShopAbonementDescription value))
            {
                return;
            }
            List<AbonementLevelRewards> rewards = value.GetRewards(_player, _circuit);
            if (rewards.Count > 0 && rewards[0].PremiumRewards != null)
            {
                rewards[0].PremiumRewards.ForEach(reward => reward.Award(_player));
            }
            else
            {
                _player.Context.AnalyticsManager.SendServerCommandError(Type, "battle_pass_is_empty");
            }
        }

        // PORTED_RVA: 0x57df74c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("amount", _priceAmount);
            writer.NextValue();
            writer.WriteKeyValue("abonement", _abonementId);
            writer.WriteDictionaryEnd();
        }
    }
}
