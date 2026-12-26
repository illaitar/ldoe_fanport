// PORTED_CLASS: Assets.Core.Manager.ServerCommands.GetCoinsFromFreeAbonementCommand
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
    public class GetCoinsFromFreeAbonementCommand : ClientCommand
    {
        private int _priceAmount;
        private string _abonementId;
        private string _resourcePairId;
        private readonly Circuit _circuit;

        // PORTED_RVA: 0x57de8b0
        public override string Type => "get_coins_from_free_abonement";

        // PORTED_RVA: 0x57de8f0
        public GetCoinsFromFreeAbonementCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _priceAmount = initNode.GetInt("amount", 0);
            _abonementId = initNode.GetString("abonement", "");
        }

        // PORTED_RVA: 0x57de9b4
        public GetCoinsFromFreeAbonementCommand(Player player, int amount, string abonementId, string resourcePairId, Circuit circuit) : base(player)
        {
            _priceAmount = amount;
            _abonementId = abonementId;
            _resourcePairId = resourcePairId;
            _circuit = circuit;
        }

        // PORTED_RVA: 0x57dea10
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57dea18
        protected override void OnExecute(IValue value)
        {
            AwardClientRewards();
        }

        // PORTED_RVA: 0x57dec4c
        protected override void OnFailExecute()
        {
            AwardClientRewards();
        }

        // PORTED_RVA: 0x57dec50
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error" || value.AsString() == "limit_error";
        }

        // PORTED_RVA: 0x57deda0
        public override IMessage GetMessage()
        {
            return new GetResourceWithExpiringLimitMessage(_priceAmount, _resourcePairId, "other", "");
        }

        // PORTED_RVA: 0x57dea1c
        protected void AwardClientRewards()
        {
            if (!_player.References.ShopAbonementsDescriptions.TryGetValue(_abonementId, out IShopAbonementDescription value))
            {
                return;
            }
            List<AbonementLevelRewards> rewards = value.GetRewards(_player, _circuit);
            if (rewards.Count > 0 && rewards[0].FreeRewards != null)
            {
                rewards[0].FreeRewards.ForEach(reward => reward.Award(_player));
            }
            else
            {
                _player.Context.AnalyticsManager.SendServerCommandError(Type, "battle_pass_is_empty");
            }
        }

        // PORTED_RVA: 0x57dee40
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
