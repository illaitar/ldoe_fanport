// PORTED_CLASS: Assets.Core.Manager.ServerCommands.SpinVipWheelCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Gui.WheelOfFortune;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.VIP;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Resource;
using LdoeClient.Models;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class SpinVipWheelCommand : ClientCommand
    {
        private readonly IResource _resourceVersion;
        private readonly IResource _resourcesCoins;
        private readonly IResource _resourcesAutoTokens;
        private readonly long _oldResourceVersion;
        private readonly long _oldResourceCoins;
        private readonly long _oldResourceAutoTokens;
        private readonly string _vipWheelContentId;

        // PORTED_RVA: 0x57ebde8
        public override string Type => "spin_vip_wheel_command";

        // PORTED_RVA: 0x57ebe28
        public SpinVipWheelCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            IUserModel userModel = _player.Context.SyncModels.UserModel;
            _resourceVersion = userModel.Resources["resources_version"];
            _resourcesCoins = userModel.Resources["coins"];
            _resourcesAutoTokens = userModel.Resources["auto_tokens"];
            _oldResourceVersion = initNode.GetLong("resources_version", 0L);
            _oldResourceCoins = initNode.GetLong("resources_coins", 0L);
            _oldResourceAutoTokens = initNode.GetLong("resources_auto_tokens", 0L);
            _vipWheelContentId = initNode.GetString("vip_wheel_content_id", "");
        }

        // PORTED_RVA: 0x57ec2c4
        public SpinVipWheelCommand(Player player, string vipWheelContentId) : base(player)
        {
            IUserModel userModel = _player.Context.SyncModels.UserModel;
            _resourceVersion = userModel.Resources["resources_version"];
            _resourcesCoins = userModel.Resources["coins"];
            _resourcesAutoTokens = userModel.Resources["auto_tokens"];
            _vipWheelContentId = vipWheelContentId;
        }

        // PORTED_RVA: 0x57ec6a4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("resources_version", _resourceVersion.Amount);
            writer.NextValue();
            writer.WriteKeyValue("resources_coins", _resourcesCoins.Amount);
            writer.NextValue();
            writer.WriteKeyValue("resources_auto_tokens", _resourcesAutoTokens.Amount);
            writer.NextValue();
            writer.WriteKeyValue("vip_wheel_content_id", _vipWheelContentId);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x57eccf8
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57ecd00
        protected override void OnExecute(IValue value)
        {
            VipWheelModel vipWheelModel = _player.VipModel.VipWheelModel;
            VipWheelOfFortuneViewDescription description = new VipWheelOfFortuneViewDescription(_player.References.ContentViews[_vipWheelContentId].ParamsNode);
            if (value is StringValue)
            {
                PutClientReward(vipWheelModel);
            }
            else if (value is CollectionValue collectionValue)
            {
                PutRewardFromMessage(vipWheelModel, collectionValue);
            }
            vipWheelModel.Award(description);
            vipWheelModel.ServerSpinComplete();
        }

        // PORTED_RVA: 0x57ed058
        private static void PutRewardFromMessage(VipWheelModel wheel, CollectionValue collectionValue)
        {
            bool isServerReward = collectionValue[0].AsBool();
            string reward = collectionValue[1].AsString();
            bool isBig = collectionValue[2].AsBool();
            int resourceAmount = collectionValue[3].AsInt();
            wheel.PutNewSpinResult(isServerReward, reward, isBig, resourceAmount);
        }

        // PORTED_RVA: 0x57ece68
        private void PutClientReward(VipWheelModel wheel)
        {
            bool flag = _oldResourceAutoTokens == _resourcesAutoTokens.Amount && _oldResourceCoins == _resourcesCoins.Amount;
            if (_oldResourceVersion < _resourceVersion.Amount && flag)
            {
                wheel.PutNewSpinResult(false, "client_reward", false, 0);
            }
        }

        // PORTED_RVA: 0x57ed2c4
        protected override void OnFailExecute()
        {
            _player.VipModel.VipWheelModel.ServerSpinComplete();
        }

        // PORTED_RVA: 0x57ed2f0
        protected override void OnDeniedExecute()
        {
            _player.VipModel.VipWheelModel.ServerSpinComplete();
        }

        // PORTED_RVA: 0x57ed31c
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57ed3dc
        public override IMessage GetMessage()
        {
            return new SpinVipWheelMessage();
        }
    }
}
