// PORTED_CLASS: Assets.Core.Game.Dialogs.Rituals.CommuneRitualsModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Game.Dialogs.Rituals
{
    public class CommuneRitualsModel
    {
        private readonly Player _player;
        private readonly CommuneRitualsDescription _description;
        private readonly PlayerStorageModel _storage;
        private double _startTs;
        private IList<string> _currentRituals;
        private readonly IGlobalTimer _globalTimer;

        // PORTED_RVA: 0x4ea1278
        // PORTED_RVA: 0x4ea2374
        public event Action Changed;

        // PORTED_RVA: 0x4ea24e8
        // PORTED_RVA: 0x4ea24f0
        public double EndTs { get; private set; }

        // PORTED_RVA: 0x4ea24f8
        public IList<string> Rituals => _currentRituals;

        // PORTED_RVA: 0x4ea0fb4
        public CommuneRitualsModel(GameManager manager, CommuneRitualsDescription description)
        {
            _player = manager.Player;
            _description = description;
            _globalTimer = _player.Context.GlobalTimersModelView.GlobalTimers[_description.GlobalTimerId];
            _storage = _player.PlayerStorages.GetModel(_description.ModelId);
            _startTs = _storage.PropertiesNode.GetDouble("start_ts", 0.0);
            EndTs = _globalTimer.GetEndOfPeriodByRelativeTs(TimeSpan.FromSeconds(_startTs)).TotalSeconds;
            _currentRituals = _storage.PropertiesNode.GetStringList("rituals");
            UpdateTimer();
        }

        // PORTED_RVA: 0x4ea2500
        private IList<string> GetNewRandomRituals(IList<string> previousRituals)
        {
            string[] newRituals = new string[_description.Cards.Count];
            List<string> candidates = new List<string>(previousRituals.Count);

            for (int i = 0; i < _description.Cards.Count; i++)
            {
                candidates.Clear();
                CommuneRitualsCardDescription card = _description.Cards[i];
                if (card.PredefinedRitualRequirement.Check(_player, _player.Context.Arguments))
                {
                    newRituals[i] = card.PredefinedRitualId;
                }
                else
                {
                    int index = i;
                    candidates.AddRange(card.RitualsDescriptions.Keys.Where(item => (index >= previousRituals.Count || item != previousRituals[index]) && !newRituals.Contains(item)));
                    if (candidates.Count > 0)
                    {
                        newRituals[i] = candidates.Random();
                    }
                    else
                    {
                        newRituals[i] = previousRituals[i];
                        int? swapIndex = _description.Cards
                            .Select((cardDescr, cardIndex) => new { cardDescr, cardIndex })
                            .FirstOrDefault(item => !item.cardDescr.PredefinedRitualRequirement.Check(_player, _player.Context.Arguments))
                            ?.cardIndex;
                        if (swapIndex.HasValue)
                        {
                            newRituals[i] = newRituals[swapIndex.Value];
                            newRituals[swapIndex.Value] = previousRituals[i];
                        }
                    }
                }
            }

            candidates.Clear();
            candidates.AddRange(newRituals);
            return candidates;
        }

        // PORTED_RVA: 0x4ea1d74
        public void UpdateTimer()
        {
            if (_startTs <= 0.0 || _player.TsNow.Now > EndTs)
            {
                Reset();
            }
        }

        // PORTED_RVA: 0x4ea2fc8
        private void Reset()
        {
            _description.UpdateReward.Award(_player, _player.Context.Arguments);
            _startTs = _player.TsNow.Now;
            EndTs = _globalTimer.GetEndOfPeriodByRelativeTs(TimeSpan.FromSeconds(_startTs)).TotalSeconds;
            _currentRituals = GetNewRandomRituals(_currentRituals);
            _storage.SetProperty("start_ts", _startTs);
            _storage.SetProperty("rituals", _currentRituals);
            Changed?.Invoke();
        }
    }
}
