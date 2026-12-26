// PORTED_CLASS: Assets.Core.Manager.ServerCommands.SkipCatGrowUpCommand
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class SkipCatGrowUpCommand : ClientCommand
    {
        private string _resourceId;
        private int _skipAmount;
        private readonly int _catIndex;
        private readonly string _itemAnalytics = "skip_cat_upgrade";
        private readonly string _currency = "coins";
        private readonly string _placeAnalytics;
        private readonly long _ts;

        // PORTED_RVA: 0x57e7038
        public event Action<KittenInventoryStack> OnCatUpgraded;

        // PORTED_RVA: 0x57e6ff8
        public override string Type => "skip_cat_grow_up_command";

        // PORTED_RVA: 0x57e7198
        public SkipCatGrowUpCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _catIndex = initNode.GetInt("cat_index", 0);
            _ts = initNode.GetLong("ts", 0L);
            _placeAnalytics = initNode.GetString("place_analytics", "");
        }

        // PORTED_RVA: 0x57e72e4
        public SkipCatGrowUpCommand(string placeAnalytics, Player player, int skipAmount, string resourceId, int catIndex) : base(player)
        {
            _skipAmount = skipAmount;
            _resourceId = resourceId;
            _placeAnalytics = placeAnalytics;
            _catIndex = catIndex;
            _ts = (long)player.TsNow.Now;
            CrashlyticsManager.SpendGold(_itemAnalytics);
        }

        // PORTED_RVA: 0x57e7480
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("cat_index", _catIndex);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            writer.NextValue();
            writer.WriteKeyValue("place_analytics", _placeAnalytics);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x57e78b8
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57e78c0
        protected override void OnExecute(IValue value)
        {
            if (_player.CatsModel.TryGetCatByIndex(_catIndex, out CatInventoryStackBase catStack) && catStack is KittenInventoryStack kittenInventoryStack)
            {
                _player.CatsModel.ChangeKittenTimer(kittenInventoryStack, _player.Context.TsNow.Now);
                OnCatUpgraded?.Invoke(kittenInventoryStack);
                _player.Context.AnalyticsManager.SpendGoldEvent(_ts, _currency, _placeAnalytics, _itemAnalytics, _skipAmount);
            }
        }

        // PORTED_RVA: 0x57e7a68
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57e7a6c
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57e7b2c
        public override IMessage GetMessage()
        {
            return new DecreaseResourceMessage(_resourceId, _skipAmount);
        }
    }
}
