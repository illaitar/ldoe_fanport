// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.GlobalMapLocationPointContainer
using System;
using Assets.Core.Game.GlobalMap.GlobalMapPoint.Tutorial;
using Assets.Core.Manager;
using Extensions;
using TMPro;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public sealed class GlobalMapLocationPointContainer : MonoBehaviour, IGlobalMapPointContainer
    {
        [Space]
        [SerializeField]
        private GameObject _rootGo;

        [SerializeField]
        private Transform _rootTransform;

        [SerializeField]
        private ColliderButton _colliderButton;

        [Space]
        [SerializeField]
        private TextMeshPro _userNameLabel;

        [Space]
        [SerializeField]
        private GameObject _hordNotifyGo;

        [SerializeField]
        private TextMeshPro _hordNotifyLabel;

        [Space]
        [SerializeField]
        private TutorialPointContainer _tutorialPointContainer;

        [Space]
        [SerializeField]
        private Transform _defaultButtonsPositionTransform;

        [Space]
        [SerializeField]
        private GameObject _marker;

        private bool _timerRunning;

        private double _timerTs;

        private long _lastDif;

        // PORTED_RVA: 0x48573e0
        // PORTED_RVA: 0x485747c
        public event Action OnClick;

        // PORTED_RVA: 0x4857518
        public GameObject RootGo => _rootGo;

        // PORTED_RVA: 0x4857520
        public Transform RootTransform => _rootTransform;

        // PORTED_RVA: 0x4857528
        public TutorialPointContainer TutorialPointContainer => _tutorialPointContainer;

        // PORTED_RVA: 0x4857530
        // PORTED_RVA: 0x4857538
        public GlobalMapLocationMapPointContainer MapPointContainer { get; set; }

        // PORTED_RVA: 0x4853bac
        public Vector3 DefaultButtonsPosition => (_defaultButtonsPositionTransform != null)
            ? _defaultButtonsPositionTransform.position
            : (_rootTransform.position + new Vector3(0f, 0f, -2.5f));

        // PORTED_RVA: 0x4857540
        public void Init(Canvas canvas, Camera targetCamera)
        {
            _colliderButton.OnClick += ColliderButtonOnOnClick;
        }

        // PORTED_RVA: 0x48575cc
        public void InitMapPoint(Canvas canvas, Camera targetCamera)
        {
            MapPointContainer = CreateMapPointContainer(canvas, targetCamera);
        }

        // PORTED_RVA: 0x48576fc
        public void ReleaseMapPoint()
        {
            if (MapPointContainer != null)
            {
                MapPointContainer.Dispose();
                MapPointContainer = null;
            }
        }

        private void Awake()
        {
            if (!_timerRunning)
            {
                enabled = false;
            }
        }

        // PORTED_RVA: 0x4857794
        public void SetTimer(double targetTs)
        {
            _timerTs = targetTs;
            _timerRunning = true;
            enabled = true;
            InnerUpdate();
        }

        // PORTED_RVA: 0x48579dc
        private void ColliderButtonOnOnClick()
        {
            OnClick?.Invoke();
        }

        // PORTED_RVA: 0x48579f8
        public void SetActive(bool active)
        {
            if (MapPointContainer != null)
            {
                MapPointContainer.SetActive(active);
            }
        }

        // PORTED_RVA: 0x4857a8c
        public void Follow(Vector3 position)
        {
            if (MapPointContainer != null)
            {
                MapPointContainer.Follow(position);
            }
        }

        // PORTED_RVA: 0x4857b48
        public void SetUserName(string userName)
        {
            if (_userNameLabel != null)
            {
                _userNameLabel.text = TextHelper.CorrectName(_userNameLabel.font, userName);
            }
        }

        // PORTED_RVA: 0x4857c28
        private void Update()
        {
            InnerUpdate();
        }

        // PORTED_RVA: 0x48577a4
        private void InnerUpdate()
        {
            if (!_timerRunning)
            {
                enabled = false;
                return;
            }
            double num = _timerTs - GameManager.Instance.TsNow.Now;
            if (_hordNotifyGo != null)
            {
                _hordNotifyGo.SetSafeActive(num >= 0.0);
            }
            if (num < 0.0)
            {
                _timerTs = 0.0;
                _timerRunning = false;
                enabled = false;
                return;
            }
            long num2 = (long)num;
            if (_lastDif == num2)
            {
                return;
            }
            _lastDif = num2;
            if (_hordNotifyLabel != null)
            {
                _hordNotifyLabel.text = (num >= 3600.0) ? TextHelper.ParsTime(num) : TextHelper.ParsTimeDigits(num);
            }
        }

        // PORTED_RVA: 0x48575f4
        private static GlobalMapLocationMapPointContainer CreateMapPointContainer(Canvas canvas, Camera targetCamera)
        {
            GameManager instance = GameManager.Instance;
            GlobalMapLocationMapPointContainer globalMapLocationMapPointContainer = instance.CacheManager.Take<GlobalMapLocationMapPointContainer>(CacheType.Object, "map_point_location");
            globalMapLocationMapPointContainer.Init(canvas, targetCamera);
            globalMapLocationMapPointContainer.ManagerInit(instance);
            globalMapLocationMapPointContainer.SetCaption("farm_reset_notification");
            globalMapLocationMapPointContainer.SetActive(true);
            return globalMapLocationMapPointContainer;
        }

        // PORTED_RVA: 0x4857c2c
        public void SetMarkerActive(bool active)
        {
            if (_marker != null)
            {
                _marker.SetActive(active);
            }
        }

        // PORTED_RVA: 0x4857cc4
        public GlobalMapLocationPointContainer()
        {
        }
    }
}
