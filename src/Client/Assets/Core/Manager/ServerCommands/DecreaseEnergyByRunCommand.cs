// PORTED_CLASS: Assets.Core.Manager.ServerCommands.DecreaseEnergyByRunCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class DecreaseEnergyByRunCommand : ClientCommand
    {
        private readonly int _amount;
        private string _locationId;
        private const string _movementType = "run";

        // PORTED_RVA: 0x57db614
        public override string Type => "decrease_energy_by_run";

        // PORTED_RVA: 0x57db654
        public DecreaseEnergyByRunCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _amount = initNode.GetInt("amount", 0);
            _locationId = initNode.GetString("location", "");
        }

        // PORTED_RVA: 0x57db718
        public DecreaseEnergyByRunCommand(Player player, int amount, string locationId) : base(player)
        {
            _locationId = locationId;
            _amount = amount;
        }

        // PORTED_RVA: 0x57db74c
        protected override void OnAdded()
        {
            _player.GlobalMapMovement.SetLock(true);
        }

        // PORTED_RVA: 0x57db774
        protected override bool Check(IValue value)
        {
            return !_locationId.Equals(_player.GlobalMapMovement.GlobalMapLocationDescription.Id);
        }

        // PORTED_RVA: 0x57db7a8
        protected override void OnExecute(IValue value)
        {
            Run();
        }

        // PORTED_RVA: 0x57db7ac
        public void Run()
        {
            GlobalMapMovement globalMapMovement = _player.GlobalMapMovement;
            if (!_player.References.GlobalMaps["0"].Locations.TryGetValue(_locationId, out GlobalMapLocationDescription value))
            {
                _player.Context.AnalyticsManager.SendServerCommandError(Type, _locationId);
                return;
            }
            globalMapMovement.SetLock(false);
            if (!(value.Type == "event") || globalMapMovement.MapPoints.ExistLocationAssociation(_locationId))
            {
                CrashlyticsManager.GlobalMapMovement(globalMapMovement.GlobalMapLocationDescription.Id, _locationId, "run");
                globalMapMovement.MoveToPoint(value);
                globalMapMovement.BoostMovement();
            }
        }

        // PORTED_RVA: 0x57db984
        protected override void OnFailExecute()
        {
            _player.GlobalMapMovement.SetLock(false);
        }

        // PORTED_RVA: 0x57db9ac
        public override IMessage GetMessage()
        {
            return new DecreaseResourceMessage("energy", _amount);
        }

        // PORTED_RVA: 0x57dba2c
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57dbaec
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
