// PORTED_CLASS: Assets.Core.Game.Battle.ScenarioBehaviourTree.TutorialScenarioModelView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Ecs.System;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Entity;

namespace Assets.Core.Game.Battle.ScenarioBehaviourTree
{
    public class TutorialScenarioModelView
    {
        private readonly IEntityContext _context;
        private readonly Dictionary<IRequirementObserver, string> _scenarioObservers;
        private readonly TutorialScenarioSystem _system;
        private readonly HashSet<string> _activeScenarios;

        // PORTED_RVA: 0x4a77d54
        public BehaviourTree CurrentScenario
        {
            get => _system.PrioritizedScenario;
        }

        // PORTED_RVA: 0x4a77d6c
        public ISystem System
        {
            get => _system;
        }

        // PORTED_RVA: 0x4a77d74
        public TutorialScenarioModelView(IEntityContext context)
        {
            _system = new TutorialScenarioSystem();
            _activeScenarios = new HashSet<string>();
            _context = context;
            _scenarioObservers = new Dictionary<IRequirementObserver, string>();
        }

        // PORTED_RVA: 0x4a77f10
        public void Attach()
        {
            Detach();
            AttachAndStartScenarios();
        }

        // PORTED_RVA: 0x4a77f28
        private void Detach()
        {
            foreach (var observer in _scenarioObservers.Keys)
            {
                observer.Completed -= ActivateScenario;
                observer.Incompleted -= DeactivateScenario;
                observer.Detach();
            }
            _scenarioObservers?.Clear();
            _system?.Clear();
            _activeScenarios?.Clear();
        }

        // PORTED_RVA: 0x4a782b4
        private void AttachAndStartScenarios()
        {
            var references = _context.References;
            var player = _context.Player;
            foreach (var description in references.TutorialScenario.Values)
            {
                var requirement = _context.References.Requirements[description.ActivateRequirementId].Requirement;
                if (requirement is FalseRequirement)
                {
                    continue;
                }
                var observer = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Type, new object[] { player, requirement });
                observer.Completed += ActivateScenario;
                observer.Incompleted += DeactivateScenario;
                observer.Attach();
                _scenarioObservers.Add(observer, description.Id);
                if (observer.Check())
                {
                    SetScenario(description.Id);
                }
            }
        }

        // PORTED_RVA: 0x4a78c54
        private void ActivateScenario(IRequirementObserver observer)
        {
            SetScenario(_scenarioObservers[observer]);
        }

        // PORTED_RVA: 0x4a78cb8
        private void DeactivateScenario(IRequirementObserver observer)
        {
            ClearScenario(_scenarioObservers[observer]);
        }

        // PORTED_RVA: 0x4a78ab0
        public void SetScenario(string scenarioId)
        {
            if (_activeScenarios.Contains(scenarioId))
            {
                return;
            }
            var description = _context.References.TutorialScenario[scenarioId];
            var tree = new BehaviourTree(description, _context);
            _system.Add(tree);
            _activeScenarios.Add(scenarioId);
        }

        // PORTED_RVA: 0x4a78da0
        public void StartScenario(string scenarioId)
        {
            if (!_activeScenarios.Contains(scenarioId))
            {
                SetScenario(scenarioId);
            }
            _system.PrioritizeScenario(scenarioId);
        }

        // PORTED_RVA: 0x4a79108
        public void RestartScenario(string scenarioId)
        {
            if (_activeScenarios.Contains(scenarioId))
            {
                ClearScenario(scenarioId);
            }
            StartScenario(scenarioId);
        }

        // PORTED_RVA: 0x4a7917c
        public void ReloadActiveScenarios()
        {
            string prioritizedId = _system.PrioritizedScenario?.Id;
            var toReload = _system.Items
                .Select(item => item.Id)
                .Where(_activeScenarios.Contains)
                .Distinct()
                .ToList();
            foreach (var id in toReload)
            {
                ClearScenario(id);
            }
            foreach (var id in toReload)
            {
                if (_context.References.TutorialScenario.ContainsKey(id))
                {
                    SetScenario(id);
                }
            }
            if (prioritizedId != null && _activeScenarios.Contains(prioritizedId))
            {
                _system.PrioritizeScenario(prioritizedId);
            }
        }

        // PORTED_RVA: 0x4a78d1c
        public void ClearScenario(string idToRemove)
        {
            if (string.IsNullOrEmpty(idToRemove))
            {
                return;
            }
            _system.ClearScenario(idToRemove);
            _activeScenarios.Remove(idToRemove);
        }
    }
}
