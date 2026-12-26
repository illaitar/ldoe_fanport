// PORTED_CLASS: Assets.Core.Manager.ServerCommands.CustomizationCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class CustomizationCommand : ClientCommand
    {
        private readonly double _gender;
        private readonly double _skinColor;
        private readonly double _hairColor;
        private readonly double _beard;
        private readonly double _hair;
        private string _resourceId;
        private double _skipAmount;
        private readonly string _itemAnalytics = "customization";
        private readonly string _currency = "coins";
        private readonly string _placeAnalytics;
        private readonly long _ts;

        // PORTED_RVA: 0x57da368
        public override string Type => "customization_command";

        // PORTED_RVA: 0x57da3a8
        public CustomizationCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _gender = initNode.GetDouble("gender", 0.0);
            _skinColor = initNode.GetDouble("skinColor", 0.0);
            _hairColor = initNode.GetDouble("hairColor", 0.0);
            _hair = initNode.GetDouble("hair", 0.0);
            _beard = initNode.GetDouble("bread", 0.0);
            _placeAnalytics = initNode.GetString("place_analytics", "");
            _ts = initNode.GetLong("ts", 0L);
        }

        // PORTED_RVA: 0x57da5a4
        public CustomizationCommand(string placeAnalytics, Player player, int gender, int skinColor, int hairColor, int hair, int beard, double skipAmount, string resourceId) : base(player)
        {
            _placeAnalytics = placeAnalytics;
            _resourceId = resourceId;
            _skipAmount = skipAmount;
            _gender = gender;
            _skinColor = skinColor;
            _beard = beard;
            _hair = hair;
            _hairColor = hairColor;
            _ts = (long)player.TsNow.Now;
            CrashlyticsManager.SpendGold(_itemAnalytics);
        }

        // PORTED_RVA: 0x57da77c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("gender", _gender);
            writer.NextValue();
            writer.WriteKeyValue("skinColor", _skinColor);
            writer.NextValue();
            writer.WriteKeyValue("hairColor", _hairColor);
            writer.NextValue();
            writer.WriteKeyValue("hair", _hair);
            writer.NextValue();
            writer.WriteKeyValue("bread", _beard);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            writer.NextValue();
            writer.WriteKeyValue("place_analytics", _placeAnalytics);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x57daf2c
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57daf34
        protected override void OnExecute(IValue value)
        {
            _player.Character.Stats["gender"].SetAmount(_gender);
            _player.Character.Stats["skin_color"].SetAmount(_skinColor);
            _player.Character.Stats["hair_color"].SetAmount(_hairColor);
            _player.Character.Stats["hair"].SetAmount(_hair);
            _player.Character.Stats["beard"].SetAmount(_beard);
            _player.Context.AnalyticsManager.SpendGoldEvent(_ts, _currency, _placeAnalytics, _itemAnalytics, (int)_skipAmount);
        }

        // PORTED_RVA: 0x57db4cc
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57db4d0
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57db590
        public override IMessage GetMessage()
        {
            return new DecreaseResourceMessage(_resourceId, (int)_skipAmount);
        }
    }
}
