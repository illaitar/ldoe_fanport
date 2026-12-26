// PORTED_CLASS: Assets.Core.Models.Companions.CompanionChestHintTask
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using LocalPackages.Producer.Runtime;
using LocalPackages.Producer.Tasks;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionChestHintTask : ProducerTask<CompanionChestHintTaskDescription>
    {
        private readonly Reasoner _reasoner = new Reasoner();
        private float _readyAt;

        // PORTED_RVA: 0x4502474
        public override bool IsInstant => true;

        // PORTED_RVA: 0x450247c
        public override bool NeedsTick => false;

        // PORTED_RVA: 0x45023d4
        public CompanionChestHintTask(CompanionChestHintTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4502484
        protected override void OnStart()
        {
            string portName;
            if (TryFind())
            {
                float now = Context.Clock?.Now ?? 0f;
                _readyAt = now + Description.Cooldown.Read(Values);
                portName = CompanionChestHintTaskDescription.FoundPort;
            }
            else
            {
                portName = CompanionChestHintTaskDescription.NonePort;
            }
            Complete(new FlowPort(portName));
        }

        // PORTED_RVA: 0x4502694
        private bool TryFind()
        {
            float now = Context.Clock?.Now ?? 0f;
            if (now < _readyAt)
            {
                return false;
            }
            if (Context.Get<bool>(CompanionBlackboard.ExhaustedKey))
            {
                return false;
            }
            if (!string.IsNullOrEmpty(Context.Get<string>(CompanionBlackboard.CommandKey)))
            {
                return false;
            }

            CharacterModel owner = ProducerAvatars.Resolve(Context, "owner", Description.Id, "CompanionChestHint");
            CharacterModel playerCharacter = Context.EntityContext?.Player?.Character;
            BattleContext battleContext = ProducerAvatars.BattleContextOf(Context);
            if (!ProducerAvatars.IsAlive(owner) || !ProducerAvatars.IsAlive(playerCharacter) || battleContext == null)
            {
                return false;
            }

            if (playerCharacter.States["attacking"].Activated)
            {
                return false;
            }
            if (Context.Get<string>(CompanionBlackboard.ModeKey) == "aggressive")
            {
                CharacterModel targetCharacter = ProducerAvatarPerception.TargetCharacter(Context, owner);
                if (ProducerAvatars.IsAlive(targetCharacter))
                {
                    return false;
                }
            }

            if (!battleContext.References.LocationActionResolversDescriptions.TryGetValue(Description.Resolver, out ILocationActionResolver resolver))
            {
                return false;
            }

            float radius = Description.Radius.Read(Values);
            float radiusSqr = radius * radius;

            bool HasAvailableChest(IEnumerable<LocationObjectModel> targets)
            {
                foreach (LocationObjectModel target in targets)
                {
                    if ((target.Position - owner.Position).sqrMagnitude > radiusSqr || target.IsDead)
                    {
                        continue;
                    }
                    if (!ProducerInteractionUse.UseResolverIds(battleContext, target, target.Description).Contains(Description.Resolver))
                    {
                        continue;
                    }
                    _reasoner.Clear();
                    if (resolver.Check(battleContext, playerCharacter, target, _reasoner))
                    {
                        return true;
                    }
                }
                return false;
            }

            return HasAvailableChest(Context.Location.LocationObjects) || HasAvailableChest(Context.Location.LootObjects);
        }
    }
}
