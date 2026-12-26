// PORTED_CLASS: Assets.Core.Any.SpeechHud.SpeechController
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Any.SpeechHud
{
    public class SpeechController : ControllerBase
    {
        private Canvas _canvas;
        private Camera _camera;
        private GameManager _manager;
        private Dictionary<Transform, Speech> _speechItems = new Dictionary<Transform, Speech>();
        private Dictionary<Transform, Coroutine> _speechCoroutines = new Dictionary<Transform, Coroutine>();
        private readonly string[] _statusCheckArray = new string[]
        {
            "cold",
            "radiation_new",
            "spore_poisoning"
        };

        // PORTED_RVA: 0x533e9a8
        public void Init(GameManager manager, Canvas canvas, Camera cam)
        {
            _manager = manager;
            _canvas = canvas;
            _camera = cam;
        }

        // PORTED_RVA: 0x533e9ec
        public void ShowSpeech(Transform target, NotifyHudType type, NotifyHudPriority priority, string text, float duration, float offset = 2f, bool doTranslateTerm = true, bool needUpdateOffset = false)
        {
            AddOrUpdateSpeech(target, offset, needUpdateOffset, out Speech speech);
            if (doTranslateTerm)
            {
                text = LocalizationManager.GetTermTranslation(text);
            }

            speech.Add(type, priority, text, duration);
            CheckPriority(speech, target, priority);
        }

        // PORTED_RVA: 0x533edbc
        public void ShowSpeechList(Transform target, NotifyHudType type, NotifyHudPriority priority, List<string> texts, float duration, float offset = 2f, bool needUpdateOffset = false, float changeTime = 1f)
        {
            AddOrUpdateSpeech(target, offset, needUpdateOffset, out Speech speech);
            speech.Add(type, priority, texts, duration, changeTime);
            CheckPriority(speech, target, priority);
        }

        // PORTED_RVA: 0x533eb08
        private void AddOrUpdateSpeech(Transform target, float offset, bool needUpdateOffset, out Speech speech)
        {
            if (CheckStatusActiveState())
            {
                offset += 0.5f;
            }

            if (_speechItems.ContainsKey(target))
            {
                speech = _speechItems[target];
                if (needUpdateOffset)
                {
                    speech.SetOffset(offset);
                }

                return;
            }

            SpeechHudController hud = _manager.CacheManager.Take<SpeechHudController>(CacheType.Object, "speech_hud");
            hud.Init(_manager, target, offset, _canvas, _camera);
            speech = new Speech(hud);
            _speechItems.Add(target, speech);
        }

        // PORTED_RVA: 0x533ecc8
        private void CheckPriority(Speech speech, Transform target, NotifyHudPriority priority)
        {
            if (speech.CurrentSpeechInfo != null && priority > speech.CurrentSpeechInfo.Priority)
            {
                StopSpeech(target);
            }
            else if (_speechCoroutines.ContainsKey(target))
            {
                return;
            }

            _speechCoroutines.Add(target, StartCoroutine(ShowSpeechItem(target)));
        }

        // PORTED_RVA: 0x533ee50
        private bool CheckStatusActiveState()
        {
            for (int i = 0; i < _statusCheckArray.Length; i++)
            {
                string status = _statusCheckArray[i];
                Player player = _manager.Player;
                if (player.Character.Stats.ContainsKey(status))
                {
                    IAmount statCritical = player.Character.AvatarDescription.StatCriticals[status];
                    IAmount statDamage = player.Character.AvatarDescription.StatDamage[status];
                    LimitedResource resource = player.Character.Stats.Get<LimitedResource>(status);
                    float amount = (float)resource.GetAmount();
                    if (amount - (int)statDamage.Generate(player, player.Context.Arguments) >= 0f
                        || amount >= (float)statCritical.Generate(player, player.Context.Arguments))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x533f2c8
        public void StopSpeech(Transform target, bool immediately = false)
        {
            if (_speechCoroutines.TryGetValue(target, out Coroutine coroutine))
            {
                StopCoroutine(coroutine);
                _speechCoroutines.Remove(target);
            }

            if (_speechItems.TryGetValue(target, out Speech speech))
            {
                speech.Hud.Hide(immediately);
            }
        }

        // PORTED_RVA: 0x533f45c
        public Speech GetSpeech(Transform target)
        {
            _speechItems.TryGetValue(target, out Speech speech);
            return speech;
        }

        // PORTED_RVA: 0x533f3cc
        private IEnumerator ShowSpeechItem(Transform target)
        {
            Speech speech = _speechItems[target];
            while (speech.Pop(out SpeechItemInfo info))
            {
                if (info.IsSingleSpeech)
                {
                    speech.Hud.Show(info.Text, info.Type, info.Duration);
                }
                else
                {
                    speech.Hud.ShowList(info.TextList, info.Type, info.Duration, info.ChangeTime);
                }

                yield return new WaitForSeconds(info.Duration);
            }

            _speechCoroutines.Remove(target);
        }

        // PORTED_RVA: 0x533f4cc
        public bool IsSpeechShown(Transform speechTransform)
        {
            return _speechCoroutines.ContainsKey(speechTransform);
        }

        // PORTED_RVA: 0x533f524
        public override void Dispose()
        {
            foreach (KeyValuePair<Transform, Coroutine> item in _speechCoroutines)
            {
                StopCoroutine(item.Value);
            }

            _speechCoroutines.Clear();
            _speechCoroutines = null;

            foreach (KeyValuePair<Transform, Speech> item in _speechItems)
            {
                item.Value.Dispose();
            }

            _speechItems.Clear();
            _speechItems = null;
        }

        // PORTED_RVA: 0x533f7ec
        public SpeechController()
        {
        }
    }
}
