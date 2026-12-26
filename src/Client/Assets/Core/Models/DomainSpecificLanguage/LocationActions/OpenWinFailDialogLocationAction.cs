// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OpenWinFailDialogLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.NewMercenaries;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OpenWinFailDialogLocationAction : LocationActionBase<OpenDialogActionDescription>
    {
        private readonly BattleContext _context;
        private readonly CharacterModel _characterModel;

        public IDictionary<string, object> DialogParams
        {
            // PORTED_RVA: 0x45826f8
            get;
        }

        public string DialogId
        {
            // PORTED_RVA: 0x4582700
            get => Description.DialogId;
        }

        // PORTED_RVA: 0x4582748
        public OpenWinFailDialogLocationAction(OpenDialogActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _characterModel = (CharacterModel)owner;
            DialogParams = new Dictionary<string, object>(Description.Params);
        }

        // PORTED_RVA: 0x4582890
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4582894
        protected override void OnStart()
        {
            _characterModel.States.Deactivate("default");
            _characterModel.States.Deactivate("player_stealth");

            if (Description.Params.GetBool("is_win"))
            {
                CompleteMission();
                return;
            }

            DialogParams["mission"] = _context.Player.Context.SyncModels.UserEntities.UserEntity.BattlerModel.LastStartedMission;
            Complete();
        }

        // PORTED_RVA: 0x4582cec
        private async void CompleteMission()
        {
            string mission = _context.Player.Context.SyncModels.UserEntities.UserEntity.BattlerModel.LastStartedMission;
            IEither<IValue, IValue> result = await MercenariesSender.CompleteBattlerMission(_context.Player, mission);
            DialogParams["mission"] = mission;
            DialogParams["is_win"] = result.IsRight;
            Complete();
        }

        // PORTED_RVA: 0x4582d90
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4582d94
        protected override void Disposed()
        {
            _characterModel.States.Activate("default");
        }
    }
}
