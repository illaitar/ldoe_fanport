// PORTED_CLASS: Assets.Core.Models.Users.Reasoner.View.CompanionCommandReasonView
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Users.LocationObject;
using I2.Loc;

namespace Assets.Core.Models.Users.Reasoner.View
{
    public class CompanionCommandReasonView : ReasonView
    {
        public const string TypeId = "companion_command";
        private const string CommandArgument = "command";
        private const string MainTermArgument = "main_term";

        // PORTED_RVA: 0x60894ac
        public CompanionCommandReasonView(string reasonId, IReasoner reasoner, BattleContext battleContext)
            : base(reasonId, reasoner, battleContext)
        {
        }

        // PORTED_RVA: 0x6089510
        public override void Show(BattleController battleController)
        {
            IArguments reasonArguments = _reasoner.GetReasonArguments(_reasonId);
            CompanionService companions = _battleContext.Player.Companions;
            string command = reasonArguments.GetString(CommandArgument, string.Empty);
            if (companions.TryGetFieldCompanion(out string companionId))
            {
                CompanionCommandResult result = companions.Commands.Check(companionId, command);
                if (result > CompanionCommandResult.UnknownCommand)
                {
                    companions.Commands.ReportRejected(companionId, command, result);
                    return;
                }
            }
            string term = reasonArguments.GetString(MainTermArgument, string.Empty);
            battleController.BattleUiController.FollowNotify(LocalizationManager.GetTermTranslation(term), NotifyHudType.Bad, true);
        }
    }
}
