// PORTED_CLASS: Assets.Core.Manager.Ads.AdsUnityEditor.Core.AdsPlaceholder
namespace Assets.Core.Manager.Ads.AdsUnityEditor.Core
{
    internal sealed class AdsPlaceholder : global::UnityEngine.MonoBehaviour
    {
        private const int Width = 1600;
        private const int Height = 1200;
        private const string DefaultText = "<size=30>ADS\n\nThis screen would\nbe your Ad\n\n</size><b>Everything seems to be working!</b>";
        private global::UnityEngine.GameObject _parent;
        private global::UnityEngine.GameObject _canvas;
        private global::UnityEngine.UI.Text _text;
        private float _completeAt;
        private string _id;
        private string _actionId;

        // PORTED_RVA: 0x5b4bd20
        // PORTED_RVA: 0x5b4bdd0
        internal event global::System.EventHandler<global::Assets.Core.Manager.Ads.AdsUnityEditor.Core.AdsFinishEventArgs> OnFinish;

        // PORTED_RVA: 0x5b4be80
        // PORTED_RVA: 0x5b4be88
        public (bool isFinished, global::Assets.Core.Manager.Ads.AdsShowResult result) State { get; private set; }

        // PORTED_RVA: 0x5b4be90
        private float RemainingSeconds
        {
            get
            {
                float remaining = _completeAt - global::UnityEngine.Time.unscaledTime;
                return remaining <= 0f ? 0f : remaining;
            }
        }

        // PORTED_RVA: 0x5b4bebc
        public void Show(string id, string actionId, float time)
        {
            _id = id;
            _actionId = actionId;
            State = (false, global::Assets.Core.Manager.Ads.AdsShowResult.Started);
            (_canvas, _parent) = global::Assets.Core.Manager.Ads.AdsUnityEditor.Core.AdsTestHelper.CreateRoot();
            global::Assets.Core.Manager.Ads.AdsUnityEditor.Core.AdsTestHelper.CreatePlaceholder(_canvas, Width, Height, CloseAction, SkipAction, DropAction);
            _text = global::Assets.Core.Manager.Ads.AdsUnityEditor.Core.AdsTestHelper.CreateText(_canvas, Width, Height, 20);
            _completeAt = global::UnityEngine.Time.unscaledTime + global::System.Math.Max(time, 0f);
        }

        // PORTED_RVA: 0x5b4c6d8
        private void LateUpdate()
        {
            if (!State.isFinished && RemainingSeconds <= 0f)
            {
                Finish(global::Assets.Core.Manager.Ads.AdsShowResult.Completed);
            }

            _text.text = $"{DefaultText}\nID:[{_id}]\nAction ID:[{_actionId}]\n\n{(RemainingSeconds > 0f ? string.Format("time: {0:0.0}", RemainingSeconds) : "")}";
        }

        // PORTED_RVA: 0x5b4c9dc
        private void DropAction()
        {
            Finish(global::Assets.Core.Manager.Ads.AdsShowResult.Failed);
            global::UnityEngine.Object.Destroy(gameObject);
        }

        // PORTED_RVA: 0x5b4ca54
        private void SkipAction()
        {
            Finish(global::Assets.Core.Manager.Ads.AdsShowResult.Skipped);
            global::UnityEngine.Object.Destroy(gameObject);
        }

        // PORTED_RVA: 0x5b4cacc
        private void CloseAction()
        {
            Finish(RemainingSeconds > 0f ? global::Assets.Core.Manager.Ads.AdsShowResult.Canceled : global::Assets.Core.Manager.Ads.AdsShowResult.Completed);
            global::UnityEngine.Object.Destroy(gameObject);
        }

        // PORTED_RVA: 0x5b4c928
        private void Finish(global::Assets.Core.Manager.Ads.AdsShowResult result)
        {
            State = (true, result);
            OnFinish?.Invoke(this, new global::Assets.Core.Manager.Ads.AdsUnityEditor.Core.AdsFinishEventArgs(result));
        }

        // PORTED_RVA: 0x5b4cb6c
        private void OnDestroy()
        {
            if (!State.isFinished)
            {
                Finish(global::Assets.Core.Manager.Ads.AdsShowResult.Failed);
            }

            global::UnityEngine.Object.Destroy(_parent);
        }

        // PORTED_RVA: 0x5b4cbdc
        public AdsPlaceholder()
        {
        }
    }
}
