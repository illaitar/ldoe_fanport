// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterSpeechController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterSpeechController : global::Assets.Core.Game.ControllerBase
    {
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        private global::System.Collections.Generic.List<global::Assets.Core.Models.Tuple.CustomTuple<string, float, int>> _items = new global::System.Collections.Generic.List<global::Assets.Core.Models.Tuple.CustomTuple<string, float, int>>();
        private global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewDescription _locationDescrView;
        private global::UnityEngine.Transform _cachedTransform;
        private global::System.Random _random = new global::System.Random();

        // PORTED_RVA: 0x4bbd808
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController)
        {
            _battleController = battleController;
            _manager = manager;
            string locationId = _manager.Player.GlobalMapMovement.GlobalMapLocationDescription.Id;
            _locationDescrView = global::Client.Models.References.References.Instance.GlobalMapsView["0"].Locations[locationId];
            _cachedTransform = _battleController.Characters[_battleController.Character].CachedTransform;
            for (int i = 0; i < _locationDescrView.Speeches.Count; i++)
            {
                global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewDescription.SpeechEntry entry = _locationDescrView.Speeches[i];
                _items.Add(new global::Assets.Core.Models.Tuple.CustomTuple<string, float, int>(entry.Text, entry.Duration, entry.Weight));
            }

            StartCoroutine(SpeechProcess());
        }

        // PORTED_RVA: 0x4bbdc60
        private global::System.Collections.IEnumerator SpeechProcess()
        {
            double totalWeight = 0.0;
            foreach (global::Assets.Core.Models.Tuple.CustomTuple<string, float, int> item in _items)
            {
                totalWeight += item.Item3;
            }

            int shownCount = 0;
            while (_items.Count > 0 && shownCount < _locationDescrView.SpeechMax)
            {
                double roll = totalWeight * _random.NextDouble();
                double accumulated = 0.0;
                for (int i = 0; i < _items.Count; i++)
                {
                    global::Assets.Core.Models.Tuple.CustomTuple<string, float, int> item = _items[i];
                    accumulated += item.Item3;
                    if (roll <= accumulated)
                    {
                        totalWeight -= item.Item3;
                        _items.RemoveAt(i);
                        shownCount++;
                        yield return new global::UnityEngine.WaitForSeconds(_locationDescrView.SpeechInterval);
                        _battleController.BattleUiController.Speech(
                            _cachedTransform,
                            global::Assets.Core.Any.NotifyHud.NotifyHudType.Neutral,
                            global::Assets.Core.Any.NotifyHud.NotifyHudPriority.Low,
                            item.Item1,
                            item.Item2);
                        yield return new global::UnityEngine.WaitForSeconds(item.Item2);
                        break;
                    }
                }
            }
        }

        // PORTED_RVA: 0x4bbdcf4
        public override void Dispose()
        {
            StopAllCoroutines();
            _manager = null;
            _battleController = null;
            _items?.Clear();
            _items = null;
            _locationDescrView = null;
            _cachedTransform = null;
            _random = null;
        }

        // PORTED_RVA: 0x4bbddc4
        public CharacterSpeechController()
        {
        }
    }
}
