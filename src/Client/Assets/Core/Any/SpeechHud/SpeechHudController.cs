// PORTED_CLASS: Assets.Core.Any.SpeechHud.SpeechHudController
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using Utils;

namespace Assets.Core.Any.SpeechHud
{
    public class SpeechHudController : SinglePoolItemController
    {
        public SpeechHudContainer Container;
        private float _showTimeCounter = 2f;
        private float _offset;
        private Transform _followTransform;
        private Canvas _canvas;
        private Camera _camera;
        private bool _isShow;
        private bool _updatePos;
        private readonly Dictionary<NotifyHudType, Color> _colors = new Dictionary<NotifyHudType, Color>();
        private List<string> _textList;
        private float _changeTime;
        private int _currentIndex;
        private float _changeListTime;

        // PORTED_RVA: 0x533fe80
        public void Init(GameManager manager, Transform followTransform, float offset, Canvas canvas, Camera cam)
        {
            ManagerInit(manager);
            _followTransform = followTransform;
            _offset = offset;
            _canvas = canvas;
            _camera = cam;
            _colors.Add(NotifyHudType.Good, Container.GoodColor);
            _colors.Add(NotifyHudType.Bad, Container.BadColor);
            _colors.Add(NotifyHudType.Neutral, Container.NeutralColor);
            Container.Label.Prepare();
            _updatePos = true;
        }

        // PORTED_RVA: 0x533fc44
        public void Show(string text, NotifyHudType type, float showTime)
        {
            Container.Label.text = TextHelper.NoParseText(text);
            Container.Label.color = _colors[type];
            if (!_isShow)
            {
                if (Container.AlphaAnimation.IsPlaying)
                {
                    Container.AlphaAnimation.Stop();
                }

                Container.AlphaAnimation.From = 0f;
                Container.AlphaAnimation.To = 1f;
                Container.AlphaAnimation.Play();
            }

            _showTimeCounter = showTime;
            _isShow = true;
            LateUpdate();
        }

        // PORTED_RVA: 0x533fd8c
        public void ShowList(List<string> list, NotifyHudType type, float showTime, float changeListTime)
        {
            _textList = list;
            _changeListTime = changeListTime;
            _changeTime = changeListTime;
            Show(_textList[0], type, showTime);
        }

        // PORTED_RVA: 0x534002c
        public void Hide(bool immediately = false)
        {
            Container.AlphaAnimation.From = 1f;
            Container.AlphaAnimation.To = 0f;
            Container.AlphaAnimation.Play(immediately);
            _textList = null;
            _isShow = false;
        }

        // PORTED_RVA: 0x533ffc4
        public void LateUpdate()
        {
            if (_isShow)
            {
                UpdateList();
                _showTimeCounter -= Time.deltaTime;
                if (_showTimeCounter < 0f)
                {
                    Hide();
                }
            }

            if (_updatePos)
            {
                UpdatePosition();
            }
        }

        // PORTED_RVA: 0x5340080
        private void UpdateList()
        {
            if (_textList == null)
            {
                return;
            }

            _changeTime -= Time.deltaTime;
            if (_changeTime >= 0f)
            {
                return;
            }

            _changeTime = _changeListTime;
            _currentIndex++;
            if (_currentIndex >= _textList.Count)
            {
                _currentIndex = 0;
            }

            Container.Label.text = _textList[_currentIndex];
        }

        // PORTED_RVA: 0x5340160
        private void UpdatePosition()
        {
            if (_followTransform == null)
            {
                return;
            }

            Vector3 position = _followTransform.position;
            position.y += _offset;
            CachedTransform.position = _canvas.PositionFromTransfToRectTransf(position, _camera);
            Vector3 localPosition = CachedTransform.localPosition;
            localPosition.y += 24f;
            CachedTransform.localPosition = localPosition;
        }

        // PORTED_RVA: 0x5340294
        public void SetOffset(float offset)
        {
            _offset = offset;
        }

        // PORTED_RVA: 0x534029c
        public override void Prepare()
        {
            _isShow = false;
            _updatePos = false;
            Container.Group.alpha = 0f;
            _colors.Clear();
            Container.Label.Release();
            base.Prepare();
        }

        // PORTED_RVA: 0x5340330
        private void OnDestroy()
        {
            _isShow = false;
            _updatePos = false;
            Container.AlphaAnimation.Stop();
        }

        // PORTED_RVA: 0x5340358
        public override void Dispose()
        {
            _isShow = false;
            _updatePos = false;
            Container.AlphaAnimation.Stop();
            Container.Label.Release();
            _textList = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x53403b8
        public SpeechHudController()
        {
        }
    }
}
