// PORTED_CLASS: Assets.Core.Manager.ServerCommands.SpeedUpCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class SpeedUpCommand : ClientCommand
    {
        private readonly int _amount;
        private string _locationId;

        // PORTED_RVA: 0x57eb390
        public override string Type => "speed_up";

        // PORTED_RVA: 0x57eb3d0
        public SpeedUpCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _amount = initNode.GetInt("amount", 0);
            _locationId = initNode.GetString("location", "");
        }

        // PORTED_RVA: 0x57eb498
        public SpeedUpCommand(Player player, int amount, string locationId) : base(player)
        {
            _locationId = locationId;
            _amount = amount;
        }

        // PORTED_RVA: 0x57eb4d0
        protected override void OnAdded()
        {
            _player.GlobalMapMovement.SetLock(true);
        }

        // PORTED_RVA: 0x57eb4f8
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57eb500
        protected override void OnExecute(IValue value)
        {
            GlobalMapMovement globalMapMovement = _player.GlobalMapMovement;
            CrashlyticsManager.GlobalMapMovement(globalMapMovement.LastGlobalMapLocationDescription.Id, _locationId, "speed_up");
            globalMapMovement.SetLock(false);
            globalMapMovement.BoostMovement();
            _player.Context.AnalyticsManager.SpendGoldEvent(0L, "hero", "speedup", _locationId, globalMapMovement.BoostEnergyPrice);
        }

        // PORTED_RVA: 0x57eb5f8
        protected override void OnFailExecute()
        {
            _player.GlobalMapMovement.SetLock(false);
        }

        // PORTED_RVA: 0x57eb620
        public override IMessage GetMessage()
        {
            return new DecreaseResourceMessage("energy", _amount);
        }

        // PORTED_RVA: 0x57eb6a0
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57eb760
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("amount", _amount);
            writer.NextValue();
            writer.WriteKeyValue("location", _locationId);
            writer.WriteDictionaryEnd();
        }
    }
}
