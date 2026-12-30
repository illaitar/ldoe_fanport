// PORTED_CLASS: Assets.Core.Game.Start.ScreenLoaderBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Threading.Tasks;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Start
{
    public abstract class ScreenLoaderBase : ControllerBase
    {
        [SerializeField]
        private VisualTreeAsset _visualTreeAsset;
        private const float _defaultWaitSceneLoadTime = 0.05f;
        private const float _maxShowAnimationWait = 0.15f;
        protected float Progress;
        protected float CurrentProgress;
        protected GameManager Manager;
        protected bool _isShown;
        protected LoadingCameraController _loadingScreenController;
        private Clickable _uidClickable;

        // PORTED_RVA: 0x4815530
        public virtual float WaitSceneLoadTime => _defaultWaitSceneLoadTime;

        // PORTED_RVA: 0x4815538
        protected virtual bool IsShowAnimationDone => true;

        // PORTED_RVA: 0x4815540
        // PORTED_RVA: 0x4815548
        protected LoadingScreenRoot View { get; private set; }

        // PORTED_RVA: 0x4815550
        public void Mount(VisualElement layerRoot)
        {
            TemplateContainer instance = _visualTreeAsset.Instantiate();
            instance.pickingMode = PickingMode.Ignore;
            instance.style.position = Position.Absolute;
            instance.style.left = 0f;
            instance.style.top = 0f;
            instance.style.right = 0f;
            instance.style.bottom = 0f;
            layerRoot.Add(instance);
            View = instance.Q<LoadingScreenRoot>();
        }

        // PORTED_RVA: 0x4815900
        public virtual void Init(GameManager manager)
        {
            Manager = manager;
            _loadingScreenController = manager.LoadingScreenController;
            _uidClickable = new Clickable(OnUidButtonClick);
            View.UidButton.AddManipulator(_uidClickable);
            CallInited();
        }

        // PORTED_RVA: 0x4815a08
        private void OnUidButtonClick()
        {
            if (Manager != null)
            {
                string uidSocket = Manager.GameSessionManager.UidSocket;
                if (!string.IsNullOrEmpty(uidSocket))
                {
                    UniClipboard.SetText(uidSocket);
                    SetVersionLabel(uidSocket);
                }
            }
        }

        // PORTED_RVA: 0x4815bbc
        public async IAwaiter<Unit> Show()
        {
            if (_isShown)
            {
                return Unit.unit;
            }

            _loadingScreenController.Show();
            UpdateProgress();
            OnShow();
            _isShown = true;
            await Task.Delay((int)(WaitSceneLoadTime * 1000f)).ContinueInMainThread();
            float deadline = Time.realtimeSinceStartup + _maxShowAnimationWait;
            await AsyncExtensions.WaitForConditionAsync(() => IsShowAnimationDone || (_isShown && Time.realtimeSinceStartup > deadline));
            return Unit.unit;
        }

        // PORTED_RVA: 0x4815c88
        public virtual void UpdateAlphaVersion(bool isAlpha)
        {
        }

        // PORTED_RVA: 0x4815c8c
        public virtual void SetOverlayMode(bool overlay)
        {
        }

        // PORTED_RVA: 0x4815c90
        protected virtual void OnShow()
        {
            SetVersion();
        }

        // PORTED_RVA: 0x4815c94
        private void SetVersion()
        {
            SetVersionLabel(GetVersionText(Manager.BundleVersionCode, Manager.IsAlphaVersion));
        }

        // PORTED_RVA: 0x4815e64
        public void SetVersionAtVeryStart(string bundleVersionCode, bool isAlpha = false)
        {
            SetVersionLabel(GetVersionText(bundleVersionCode, isAlpha));
        }

        // PORTED_RVA: 0x4815b84
        private void SetVersionLabel(string text)
        {
            View.VersionLabel.text = text;
        }

        // PORTED_RVA: 0x4815cd8
        private static string GetVersionText(string bundleVersionCode, bool isAlpha)
        {
            string prefix = (isAlpha ? "v." : "Beta v.") + Application.version;
            string suffix = string.Format(".{0}.{1}:{2}", bundleVersionCode, DateTime.UtcNow.Day, DateTime.UtcNow.Hour);
            return prefix + suffix;
        }

        // PORTED_RVA: 0x4815e88
        public virtual void Hide()
        {
            _loadingScreenController.Hide();
            ApplyProgress(1f);
            _isShown = false;
        }

        // PORTED_RVA: 0x4815fcc
        public virtual void SetProgress(float progress)
        {
            Progress = progress;
        }

        // PORTED_RVA: 0x4815fd4
        private void Update()
        {
            UpdateProgress();
            OnUpdate();
        }

        // PORTED_RVA: 0x4815ff8
        private void UpdateProgress()
        {
            if (Mathf.Approximately(CurrentProgress, Progress))
            {
                return;
            }

            CurrentProgress = Mathf.MoveTowards(CurrentProgress, Progress, Time.deltaTime * 3f);
            ApplyProgress(CurrentProgress);
        }

        // PORTED_RVA: 0x4815ebc
        protected void ApplyProgress(float progress)
        {
            View.ProgressFill.style.width = Length.Percent(Mathf.Clamp01(progress) * 100f);
        }

        // PORTED_RVA: 0x48160d4
        protected virtual void OnUpdate()
        {
        }

        // PORTED_RVA: 0x48160d8
        public override void Dispose()
        {
            StopAllCoroutines();
            View.UidButton.RemoveManipulator(_uidClickable);
            enabled = false;
        }

        // PORTED_RVA: 0x4816118
        protected ScreenLoaderBase()
        {
        }
    }
}
