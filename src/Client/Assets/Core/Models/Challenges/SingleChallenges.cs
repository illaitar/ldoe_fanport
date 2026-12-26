// PORTED_CLASS: Assets.Core.Models.Challenges.SingleChallenges
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Challenges.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Extensions;

namespace Assets.Core.Models.Challenges
{
    public class SingleChallenges : global::Assets.Core.Models.Entity.Entity
    {
        private double _startTs;
        private int _updateDelay;
        private string _descriptionId;
        private string _questId;
        private readonly IRandomModel _randomModel;
        private ChallengeProgressObserver _challengeProgressObserver;

        public event Action<SingleChallengesStates> StateChanged;

        public SingleChallenge Challenge { get; }
        public double WaiteTs { get; private set; }
        public SingleChallengesStates State { get; private set; }
        public SingleChallengeTournamentDescription Description { get; private set; }

        // PORTED_RVA: 0x5e607e4
        public SingleChallenges(string id, EntityContext context, IDictionary<string, object> initNode)
            : base(id, context)
        {
            _randomModel = _context.Player.RandomModels["single_challenges"];
            State = (SingleChallengesStates)(int)initNode.GetDouble("state", 0.0);
            _descriptionId = initNode.GetString("description_id", "");
            if (!string.IsNullOrEmpty(_descriptionId))
            {
                Description = _context.References.SingleChallenges.Tournaments[_descriptionId];
            }

            IDictionary<string, object> challengeNode = initNode.TryGetNode("challenge");
            Challenge = new SingleChallenge("challenge", _context, challengeNode);
        }

        // PORTED_RVA: 0x5e609fc
        public void Init()
        {
            switch (State)
            {
                case SingleChallengesStates.None:
                case SingleChallengesStates.FindTournament:
                    FindTournament();
                    break;
                case SingleChallengesStates.StartDelay:
                    if (Description != null && !Description.Requirement.Check(_context.Player))
                    {
                        FinalizeChallenge();
                    }
                    else
                    {
                        SetStartTs();
                    }
                    break;
                case SingleChallengesStates.Waite:
                    if (Description != null && !Description.Requirement.Check(_context.Player))
                    {
                        FinalizeChallenge();
                    }
                    else
                    {
                        WaiteTs = _context.TsNow.Now + Challenge.Description.WaitTime;
                    }
                    break;
                case SingleChallengesStates.Process:
                    _challengeProgressObserver = new ChallengeProgressObserver(_context);
                    _challengeProgressObserver.Init();
                    break;
            }
        }

        // PORTED_RVA: 0x5e61118
        public void Update()
        {
            if (State == SingleChallengesStates.None)
            {
                return;
            }

            if (State == SingleChallengesStates.FindTournament)
            {
                FindTournament();
            }

            if (State == SingleChallengesStates.StartDelay && !Challenge.IsCompleted && _startTs < _context.TsNow.Now && Description.StartRequirement.Check(_context.Player))
            {
                SetState(SingleChallengesStates.Prepare);
            }

            if (State == SingleChallengesStates.Prepare)
            {
                if (!Challenge.IsInitialized)
                {
                    InitializeChallenge();
                }

                if (Challenge.CheckPrepared())
                {
                    WaiteTs = _context.TsNow.Now + Challenge.Description.WaitTime;
                    Challenge.ResetQuest();
                    SetState(SingleChallengesStates.Waite);
                }
            }

            if (State == SingleChallengesStates.Waite && WaiteTs < _context.TsNow.Now)
            {
                Challenge.Start();
                _updateDelay = 0;
                _challengeProgressObserver = new ChallengeProgressObserver(_context);
                _challengeProgressObserver.Init();
                SetState(SingleChallengesStates.Process);
            }

            if (State == SingleChallengesStates.Process)
            {
                if (_context.TsNow.Now <= Challenge.EndTs)
                {
                    if (_updateDelay > 0)
                    {
                        _updateDelay--;
                        return;
                    }

                    _updateDelay = 10;
                    Challenge.Update();
                }
                else
                {
                    _challengeProgressObserver.Dispose();
                    Challenge.FinalizeChallenge();
                    FinalizeChallenge();
                }
            }
        }

        // PORTED_RVA: 0x5e60c9c
        private void FindTournament()
        {
            foreach (KeyValuePair<string, SingleChallengeTournamentDescription> pair in _context.References.SingleChallenges.Tournaments)
            {
                if (pair.Value.Requirement.Check(_context.Player))
                {
                    Description = pair.Value;
                    _descriptionId = pair.Key;
                    SetStartTs();
                    SetState(SingleChallengesStates.StartDelay);
                    return;
                }
            }

            SetState(SingleChallengesStates.None);
        }

        // PORTED_RVA: 0x5e60ff4
        private void SetStartTs()
        {
            _startTs = _context.TsNow.Now + UnityEngine.Random.Range(Description.StartDelay[0], Description.StartDelay[1]);
        }

        // PORTED_RVA: 0x5e615c0
        private void InitializeChallenge()
        {
            List<string> available = new List<string>();
            foreach (string challengeId in Description.Challenges)
            {
                SingleChallengeDescription description = _context.References.SingleChallenges.Challenges[challengeId];
                if (description.Requirement.Check(_context.Player))
                {
                    available.Add(description.Id);
                }
            }

            string selectedId = available[_randomModel.FromRange(0, available.Count, true)];
            Challenge.Init(selectedId);
            MarkChanged();
        }

        // PORTED_RVA: 0x5e61588
        private void SetState(SingleChallengesStates state)
        {
            State = state;
            MarkChanged();
            StateChanged?.Invoke(State);
            Update();
        }

        // PORTED_RVA: 0x5e60f20
        private void FinalizeChallenge()
        {
            Description.Reward.Award(_context.Player);
            SetState(SingleChallengesStates.FindTournament);
        }

        // PORTED_RVA: 0x5e619b8
        private void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5e61a80
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("state", (int)State);
            writer.NextValue();
            writer.WriteKeyValue("description_id", _descriptionId);
            writer.NextValue();
            writer.WriteKeyValue("challenge", Challenge);
            writer.WriteDictionaryEnd();
        }
    }
}
