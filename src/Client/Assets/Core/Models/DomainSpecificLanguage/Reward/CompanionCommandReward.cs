// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CompanionCommandReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Companions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CompanionCommandReward : Reward
    {
        private const string TargetArgument = "location_object";
        private readonly string _companion;
        private readonly string _command;

        // PORTED_RVA: 0x46cd8b8
        public CompanionCommandReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _companion = descrNode.GetString("companion", "");
            _command = descrNode.GetString("command", "");
        }

        // PORTED_RVA: 0x46cd988
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CompanionService companions = entity.Context.Player.Companions;
            if (companions.TryResolveId(_companion, entity, out string companionId))
            {
                CompanionCommand command = BuildCommand(entity, arguments);
                companions.Commands.TryIssue(companionId, command);
            }
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46cdae8
        private CompanionCommand BuildCommand(IEntity entity, IArguments arguments)
        {
            LocationModel location = entity.Context.Location;
            object target = arguments?.GetObject(TargetArgument);
            if (location != null && target != null)
            {
                if (target is LocationObjectModel locationObject && CompanionCommand.TryOnObject(_command, location, locationObject, out CompanionCommand command))
                {
                    return command;
                }
                if (target is CharacterModel character && location.Characters.TryGetIndex(character, out string characterUid))
                {
                    return CompanionCommand.OnTarget(_command, characterUid, character.Position);
                }
            }
            return CompanionCommand.Auto(_command);
        }

        // PORTED_RVA: 0x46cdd64
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (references.Companions.HasCommand(_companion, _command))
            {
                return true;
            }
            logFunc(this, "companion '" + _companion + "' has no command '" + _command + "'");
            return false;
        }
    }
}
