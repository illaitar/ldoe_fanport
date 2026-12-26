// PORTED_CLASS: Assets.Core.Models.Companions.CompanionBrains
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Weapon;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Runtime;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionBrains
    {
        private sealed class BrainRun
        {
            public ProducerScope Scope;
            public ProducerHandle Handle;
            public int Visit;

            // PORTED_RVA: 0x6090ea4
            public BrainRun()
            {
            }
        }

        private const string StandUpAnimation = "ActionStop";
        private const string CampWeapon = "fist";
        private readonly EntityContext _context;
        private readonly CompanionService _service;
        private readonly CompanionSpawner _spawner;
        private readonly Dictionary<string, BrainRun> _runs = new Dictionary<string, BrainRun>();
        private readonly Dictionary<string, BrainRun> _campRuns = new Dictionary<string, BrainRun>();
        private readonly Dictionary<string, object> _handovers = new Dictionary<string, object>();
        private readonly Dictionary<string, string> _partyWeapons = new Dictionary<string, string>();
        private readonly HashSet<string> _greetedThisVisit = new HashSet<string>();
        private int _visit;
        private bool _tickAttached;

        // PORTED_RVA: 0x608d7b8
        public CompanionBrains(EntityContext context, CompanionService service, CompanionSpawner spawner)
        {
            _context = context;
            _service = service;
            _spawner = spawner;
            _service.Changed += OnCompanionChanged;
            _spawner.BodyChanged += OnBodyChanged;
            _spawner.RoleChanged += StartHandover;
            _spawner.CampMoved += StartHandover;
            _spawner.LocationEntered += OnLocationEntered;
        }

        // PORTED_RVA: 0x608dbcc
        public bool IsHandingOver(string companionId)
        {
            return _handovers.ContainsKey(companionId);
        }

        // PORTED_RVA: 0x608dc24
        public bool TryWriteCommand(string companionId, CompanionCommand command)
        {
            if (!TryGetProducer(_runs, companionId, out Producer brain))
            {
                return false;
            }
            StopAnsweredCommandGraph(companionId, brain);
            brain.Context.Set(CompanionBlackboard.CommandHasPositionKey, command.HasPosition);
            brain.Context.Set(CompanionBlackboard.CommandPositionKey, command.Position);
            brain.Context.Set(CompanionBlackboard.CommandTargetKey, command.TargetUid);
            brain.Context.Set(CompanionBlackboard.CommandRangeKey, _service.GetCommandRange(companionId, command.Id));
            if (CompanionBlackboard.IsDeclared(brain.Description, CompanionBlackboard.CommandProducerKey))
            {
                brain.Context.Set(CompanionBlackboard.CommandProducerKey, _service.GetCommandProducer(companionId, command.Id));
            }
            brain.Context.Set(CompanionBlackboard.ExhaustedKey, _service.IsExhausted(companionId));
            brain.Context.Set(CompanionBlackboard.CommandKey, command.Id);
            return true;
        }

        // PORTED_RVA: 0x608e204
        private void StopAnsweredCommandGraph(string companionId, Producer brain)
        {
            if (!CompanionBlackboard.IsDeclared(brain.Description, CompanionBlackboard.CommandProducerKey))
            {
                return;
            }
            string producerId = brain.Context.Get<string>(CompanionBlackboard.CommandProducerKey);
            if (string.IsNullOrEmpty(producerId))
            {
                return;
            }
            ProducerManager manager = _context.ProducerManager;
            BrainRun run = _runs[companionId];
            foreach (ProducerHandle childHandle in manager.GetChildren(run.Handle))
            {
                Producer child = manager.Get(childHandle);
                if ((child?.Description?.Id ?? null) == producerId)
                {
                    manager.Stop(childHandle);
                }
            }
        }

        // PORTED_RVA: 0x608e76c
        public void ClearCommand(string companionId)
        {
            if (TryGetProducer(_runs, companionId, out Producer brain))
            {
                brain.Context.Set(CompanionBlackboard.CommandKey, string.Empty);
            }
        }

        // PORTED_RVA: 0x608e88c
        public bool SetCampActivity(string companionId, string activity)
        {
            if (!TryGetProducer(_campRuns, companionId, out Producer brain))
            {
                return false;
            }
            brain.Context.Set(CompanionBlackboard.CampActivityKey, activity ?? string.Empty);
            return true;
        }

        // PORTED_RVA: 0x608ea9c
        public bool TryGetCampBrain(string companionId, out IProducerDescription brain)
        {
            brain = TryGetProducer(_campRuns, companionId, out Producer producer) ? producer.Description : null;
            return brain != null;
        }

        // PORTED_RVA: 0x608eaf8
        private void OnCompanionChanged(string companionId)
        {
            if (!_spawner.TryGetBody(companionId, out _))
            {
                if (_service.IsInParty(companionId))
                {
                    Ensure(companionId);
                }
                else
                {
                    Stop(companionId);
                }
            }
            WriteState(companionId);
            RefreshPartyWeapon(companionId);
        }

        // PORTED_RVA: 0x608f38c
        private void RefreshPartyWeapon(string companionId)
        {
            if (!_service.IsInParty(companionId) || IsHandingOver(companionId))
            {
                return;
            }
            if (!_spawner.TryGetBody(companionId, out CharacterModel body))
            {
                return;
            }
            if (body.CurrentDefaultWeaponDescription.Id == CampWeapon)
            {
                return;
            }
            if (_partyWeapons.TryGetValue(companionId, out string cachedWeapon) && cachedWeapon == _service.GetPartyWeapon(companionId))
            {
                return;
            }
            SwitchRoleWeapon(companionId, body, false);
        }

        // PORTED_RVA: 0x608f9c0
        private void OnBodyChanged(string companionId)
        {
            _handovers.Remove(companionId);
            StartRole(companionId);
        }

        // PORTED_RVA: 0x608fc2c
        private void StartHandover(string companionId)
        {
            if (_service.IsInParty(companionId) && TryGetProducer(_runs, companionId, out _))
            {
                return;
            }
            StopCamp(companionId);
            if (!_service.IsInParty(companionId))
            {
                Stop(companionId);
            }
            if (!_spawner.TryGetBody(companionId, out CharacterModel body))
            {
                return;
            }
            if (!_service.IsInParty(companionId))
            {
                SwitchRoleWeapon(companionId, body, true);
            }
            body.CallAnimation(StandUpAnimation, 0, null, -1);
            object handover = new object();
            _handovers[companionId] = handover;
            double seconds = _service.GetLevelStat(companionId, "handover_time");
            FinishHandover(companionId, handover, seconds);
        }

        // PORTED_RVA: 0x6090018
        private async IAwaiter<Unit> FinishHandover(string companionId, object handover, double seconds)
        {
            await global::Assets.Core.Extensions.AsyncExtensions.WaitForDelay(TimeSpan.FromSeconds(seconds));
            if (_handovers.TryGetValue(companionId, out object current) && current == handover)
            {
                _handovers.Remove(companionId);
                StartRole(companionId);
            }
            return Unit.unit;
        }

        // PORTED_RVA: 0x608fa24
        private void StartRole(string companionId)
        {
            StopCamp(companionId);
            bool inParty = _service.IsInParty(companionId);
            if (_spawner.TryGetBody(companionId, out CharacterModel body))
            {
                SwitchRoleWeapon(companionId, body, !inParty);
            }
            if (!inParty)
            {
                Stop(companionId);
                StartCamp(companionId);
                return;
            }
            if (Ensure(companionId) && TryGetProducer(_runs, companionId, out Producer brain))
            {
                string ownerUid = FindBodyUid(companionId);
                _context.ProducerManager.RebindOwner(_runs[companionId].Handle, ownerUid);
                brain.Context.Set(CompanionBlackboard.HasBodyKey, ownerUid != null);
            }
        }

        // PORTED_RVA: 0x608eb7c
        private bool Ensure(string companionId)
        {
            if (TryGetProducer(_runs, companionId, out _))
            {
                return true;
            }
            if (IsHandingOver(companionId))
            {
                return false;
            }
            Stop(companionId);
            if (!_service.TryGetDescription(companionId, out CompanionDescription description) || string.IsNullOrEmpty(description.BrainProducerId))
            {
                return false;
            }
            string ownerUid = FindBodyUid(companionId);
            BrainRun run = StartRun(companionId, description.BrainProducerId, BuildState(description, ownerUid != null), ownerUid);
            if (run == null)
            {
                return false;
            }
            _runs[companionId] = run;
            AttachTick();
            return true;
        }

        // PORTED_RVA: 0x6090128
        private void StartCamp(string companionId)
        {
            if (!_service.TryGetDescription(companionId, out CompanionDescription description))
            {
                return;
            }
            string brainProducerId = _service.GetLocationCampDescription(companionId)?.BrainProducerId ?? description.Camp.BrainProducerId;
            if (string.IsNullOrEmpty(brainProducerId))
            {
                return;
            }
            string ownerUid = FindBodyUid(companionId);
            if (ownerUid == null)
            {
                return;
            }
            Dictionary<string, object> state = CompanionBlackboard.BuildDefaultCampState(description);
            state[CompanionBlackboard.CampCenterKey] = FindCampCenter(companionId);
            if (_greetedThisVisit.Contains(companionId)
                && _context.References.Producers.TryGetValue(brainProducerId, out IProducerDescription producerDescription)
                && CompanionBlackboard.IsDeclared(producerDescription, CompanionBlackboard.CampContactKey))
            {
                state[CompanionBlackboard.CampContactKey] = CompanionBlackboard.CampContactGreeted;
            }
            BrainRun run = StartRun(companionId, brainProducerId, state, ownerUid);
            if (run != null)
            {
                run.Visit = _visit;
                _campRuns[companionId] = run;
            }
        }

        // PORTED_RVA: 0x608f8d8
        private void SwitchRoleWeapon(string companionId, CharacterModel body, bool inCamp)
        {
            string weaponId;
            if (inCamp)
            {
                weaponId = CampWeapon;
            }
            else
            {
                weaponId = _service.GetPartyWeapon(companionId);
                _partyWeapons[companionId] = weaponId;
            }
            body.SwitchDefaultWeapon(weaponId, false);
        }

        // PORTED_RVA: 0x6090de0
        private Vector3 FindCampCenter(string companionId)
        {
            if (_spawner.TryGetCampCenter(companionId, out Vector3 center))
            {
                return center;
            }
            if (_spawner.TryGetBody(companionId, out CharacterModel body))
            {
                return body.Position;
            }
            return Vector3.zero;
        }

        // PORTED_RVA: 0x6090a5c
        private BrainRun StartRun(string companionId, string producerId, Dictionary<string, object> state, string ownerUid)
        {
            ProducerManager manager = _context.ProducerManager;
            if (manager == null)
            {
                return null;
            }
            ProducerScope root = _context.ProducerScopes?.Root;
            if (root == null)
            {
                return null;
            }
            BrainRun run = new BrainRun();
            ProducerScope scope = root.CreateChild(run);
            run.Scope = scope;
            if (scope == null)
            {
                return null;
            }
            ProducerHandle handle = manager.Start(producerId, scope, new ProducerStartArgs(state, ownerUid));
            run.Handle = handle;
            if (manager.IsAlive(handle))
            {
                return run;
            }
            scope.End();
            return null;
        }

        // PORTED_RVA: 0x608ecb4
        private void Stop(string companionId)
        {
            Stop(_runs, companionId);
        }

        // PORTED_RVA: 0x608fdc8
        private void StopCamp(string companionId)
        {
            if (_campRuns.TryGetValue(companionId, out BrainRun run)
                && run.Visit == _visit
                && TryGetProducer(_campRuns, companionId, out Producer brain)
                && CompanionBlackboard.IsDeclared(brain.Description, CompanionBlackboard.CampContactKey)
                && brain.Context.Get<string>(CompanionBlackboard.CampContactKey) == CompanionBlackboard.CampContactGreeted)
            {
                _greetedThisVisit.Add(companionId);
            }
            Stop(_campRuns, companionId);
        }

        // PORTED_RVA: 0x6090f34
        private void OnLocationEntered()
        {
            _visit++;
            _greetedThisVisit.Clear();
        }

        // PORTED_RVA: 0x6090ba4
        private void AttachTick()
        {
            if (!_tickAttached && _context.ModelView != null)
            {
                _context.ModelView.SecondsRate.OnTick += OnSecondTick;
                _tickAttached = true;
            }
        }

        // PORTED_RVA: 0x6090f90
        private void DetachTick()
        {
            if (_tickAttached && _context.ModelView != null)
            {
                _context.ModelView.SecondsRate.OnTick -= OnSecondTick;
                _tickAttached = false;
            }
        }

        // PORTED_RVA: 0x6091038
        private void OnSecondTick()
        {
            if (_runs.Count == 0)
            {
                DetachTick();
                return;
            }
            foreach (CompanionDescription description in _service.Description.All)
            {
                if (TryGetProducer(_runs, description.Id, out Producer brain))
                {
                    brain.Context.Set(CompanionBlackboard.ExhaustedKey, _service.IsExhausted(description.Id));
                }
            }
        }

        // PORTED_RVA: 0x6090eac
        private static void Stop(Dictionary<string, BrainRun> runs, string companionId)
        {
            if (runs.Remove(companionId, out BrainRun run))
            {
                run.Scope.End();
            }
        }

        // PORTED_RVA: 0x608ecbc
        private void WriteState(string companionId)
        {
            if (!TryGetProducer(_runs, companionId, out Producer brain) || !_service.TryGetDescription(companionId, out CompanionDescription description))
            {
                return;
            }
            brain.Context.Set(CompanionBlackboard.ModeKey, _service.GetMode(companionId));
            brain.Context.Set(CompanionBlackboard.ExhaustedKey, _service.IsExhausted(companionId));
            if (CompanionBlackboard.IsDeclared(brain.Description, CompanionBlackboard.PartyWeaponKey))
            {
                brain.Context.Set(CompanionBlackboard.PartyWeaponKey, _service.GetPartyWeapon(companionId));
            }
            foreach (string skillId in description.Skills.Keys)
            {
                string skillKey = CompanionBlackboard.SkillKeyPrefix + skillId;
                if (CompanionBlackboard.IsDeclared(brain.Description, skillKey))
                {
                    brain.Context.Set(skillKey, _service.IsSkillUnlocked(companionId, skillId));
                }
            }
        }

        // PORTED_RVA: 0x6090514
        private Dictionary<string, object> BuildState(CompanionDescription description, bool hasBody)
        {
            string companionId = description.Id;
            Dictionary<string, object> state = CompanionBlackboard.BuildDefaultState(description);
            state[CompanionBlackboard.HasBodyKey] = hasBody;
            state[CompanionBlackboard.ModeKey] = _service.GetMode(companionId);
            state[CompanionBlackboard.ExhaustedKey] = _service.IsExhausted(companionId);
            if (_context.References.Producers != null && _context.References.Producers.TryGetValue(description.BrainProducerId, out IProducerDescription producerDescription))
            {
                if (CompanionBlackboard.IsDeclared(producerDescription, CompanionBlackboard.PartyWeaponKey))
                {
                    state[CompanionBlackboard.PartyWeaponKey] = _service.GetPartyWeapon(companionId);
                }
                foreach (string skillId in description.Skills.Keys)
                {
                    string skillKey = CompanionBlackboard.SkillKeyPrefix + skillId;
                    if (CompanionBlackboard.IsDeclared(producerDescription, skillKey))
                    {
                        state[skillKey] = _service.IsSkillUnlocked(companionId, skillId);
                    }
                }
            }
            return state;
        }

        // PORTED_RVA: 0x6090368
        private string FindBodyUid(string companionId)
        {
            LocationModel location = _context.Location;
            if (location == null)
            {
                return null;
            }
            if (!_spawner.TryGetBody(companionId, out CharacterModel body))
            {
                return null;
            }
            if (!location.Characters.TryGetIndex(body, out string uid))
            {
                return null;
            }
            return uid;
        }

        // PORTED_RVA: 0x608e1f0
        private bool TryGetProducer(string companionId, out Producer producer)
        {
            return TryGetProducer(_runs, companionId, out producer);
        }

        // PORTED_RVA: 0x608e9c4
        private bool TryGetProducer(Dictionary<string, BrainRun> runs, string companionId, out Producer producer)
        {
            producer = null;
            if (!runs.TryGetValue(companionId, out BrainRun run))
            {
                return false;
            }
            ProducerManager manager = _context.ProducerManager;
            if (manager == null)
            {
                return false;
            }
            producer = manager.Get(run.Handle);
            return producer != null;
        }
    }
}
