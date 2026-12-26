// PORTED_CLASS: Assets.Core.Manager.ServerCommands.StartRecoveryTimerForCoopScoreCommand
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message.Ratings;

namespace Assets.Core.Manager.ServerCommands
{
    public class StartRecoveryTimerForCoopScoreCommand : ClientCommand
    {
        private readonly string _globalMapLocationId;

        // PORTED_RVA: 0x57ed430
        public override string Type => "start_recovery_timer_for_coop_score";

        // PORTED_RVA: 0x57ed470
        public StartRecoveryTimerForCoopScoreCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _globalMapLocationId = initNode.GetString("global_map_location_id", "");
        }

        // PORTED_RVA: 0x57ed50c
        public StartRecoveryTimerForCoopScoreCommand(Player player, string globalMapLocationId) : base(player)
        {
            _globalMapLocationId = globalMapLocationId;
        }

        // PORTED_RVA: 0x57ed53c
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57ed544
        protected override void OnExecute(IValue value)
        {
        }

        // PORTED_RVA: 0x57ed548
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57ed54c
        public override bool CheckValidation(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57ed554
        public override IMessage GetMessage()
        {
            return new ClientToUserStartRecoveryTimerForCoopScoreMessage(_globalMapLocationId, Guid.NewGuid().ToString());
        }

        // PORTED_RVA: 0x57ed5e4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("global_map_location_id", _globalMapLocationId);
            writer.WriteDictionaryEnd();
        }
    }
}
