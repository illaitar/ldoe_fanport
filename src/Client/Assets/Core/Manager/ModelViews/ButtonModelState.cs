// PORTED_CLASS: Assets.Core.Manager.ModelViews.ButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public abstract class ButtonModelState : TypedDescription
    {
        private readonly IReasoner _reasoner;
        private readonly HashSet<string> _serviceResolvers;

        // PORTED_RVA: 0x5837470
        protected List<string> PushResolverIds { get; }

        // PORTED_RVA: 0x5837478
        private List<string> UpResolverIds { get; }

        // PORTED_RVA: 0x5837480
        private List<string> UpdateResolverIds { get; }

        // PORTED_RVA: 0x5837488
        private List<string> DisposeResolverIds { get; }

        // PORTED_RVA: 0x5837490
        public IReasoner Reasoner => _reasoner;

        // PORTED_RVA: 0x5835898
        protected ButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            UpdateResolverIds = descrNode.GetStringList("update_resolver_ids");
            UpResolverIds = descrNode.GetStringList("up_resolver_ids");
            PushResolverIds = descrNode.GetStringList("push_resolver_ids");
            DisposeResolverIds = descrNode.GetStringList("dispose_resolver_ids");
            _reasoner = new Reasoner();
            _serviceResolvers = descrNode.GetHashSetString("service_resolvers");
        }

        // PORTED_RVA: 0x5837498
        public void Update(BattleContext context, ILocationObject character)
        {
            Resolve(context, character, UpdateResolverIds, EmptyReasoner.Default);
        }

        // PORTED_RVA: 0x5837804
        public virtual bool Push(BattleContext context, ILocationObject character)
        {
            return Resolve(context, character, PushResolverIds, _reasoner);
        }

        // PORTED_RVA: 0x5837810
        public virtual bool Up(BattleContext context, ILocationObject character)
        {
            return Resolve(context, character, UpResolverIds, _reasoner);
        }

        // PORTED_RVA: 0x583781c
        public virtual bool Dispose(BattleContext context, ILocationObject character)
        {
            return Resolve(context, character, DisposeResolverIds, _reasoner);
        }

        // PORTED_RVA: 0x5837518
        private bool Resolve(BattleContext context, ILocationObject character, List<string> resolversIds, IReasoner reasoner)
        {
            var target = GetTarget(character);
            if (reasoner.HasReasons)
            {
                reasoner.Clear();
            }

            if (!ActionsCheck(context, character, resolversIds, out var resolver))
            {
                return false;
            }

            CrashlyticsManager.BattleScreenUseButtonLog(resolver, target);
            resolver.Resolve(context, character, target);
            if (_serviceResolvers.Count == 0)
            {
                return true;
            }

            return !_serviceResolvers.Contains(resolver.Id);
        }

        // PORTED_RVA: 0x583410c
        protected bool SelectionCheck(BattleContext context, ILocationObject character, List<string> checkersIds)
        {
            return TryGetAvailableResolver(context, character, checkersIds, EmptyReasoner.Default, out _);
        }

        // PORTED_RVA: 0x5837824
        private bool ActionsCheck(BattleContext context, ILocationObject character, List<string> resolversIds, out ILocationActionResolver resolver)
        {
            return TryGetAvailableResolver(context, character, resolversIds, _reasoner, out resolver);
        }

        // PORTED_RVA: 0x5837830
        private bool TryGetAvailableResolver(BattleContext context, ILocationObject character, List<string> resolversIds, IReasoner reasoner, out ILocationActionResolver resolver)
        {
            var resolvers = context.References.LocationActionResolversDescriptions;
            var target = GetTarget(character);
            for (var i = 0; i < resolversIds.Count; i++)
            {
                var actionResolver = resolvers[resolversIds[i]];
                if (actionResolver.Check(context, character, target, reasoner))
                {
                    resolver = actionResolver;
                    return true;
                }
            }

            resolver = null;
            return false;
        }

        // PORTED_RVA: 0x58379fc
        protected virtual ILocationObject GetTarget(ILocationObject owner)
        {
            return null;
        }

        public abstract bool Check(BattleContext context, CharacterModel character);
    }
}
