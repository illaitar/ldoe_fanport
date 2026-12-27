// DISABLED_SCOPE: Sync multiplayer MiniChatView safe offline stub
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Core.Sync.Views.Chat
{
    public class MiniChatView : global::Assets.Core.Sync.Views.SimpleView
    {
        [global::UnityEngine.SerializeField]
        private global::Core.Sync.Views.Chat.ChatContentView _contentView;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.CanvasGroup _canvasGroup;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _panel;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Core.Sync.Views.Chat.ChatInputView _chatInputView;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Sync.Views.Ui.UiPointerObject _chatPointerObject;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Sync.Views.Ui.UiPointerObject _inputPointerObject;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Sync.Views.Ui.UiPointerObject _buttonPointerObject;
        private readonly global::UnityEngine.YieldInstruction _wait5sec;
        private readonly global::UnityEngine.YieldInstruction _endOfFrameWaiter;
        private const float _minAlpha = 0.1f;
        private const float _alphaSpeed = 0.5f;
        private global::UnityEngine.Coroutine _waitCoroutine;
        public global::Core.Sync.Views.Chat.ChatContentView ContentView => _contentView;
        public global::Assets.Core.Sync.Views.Ui.UiPointerObject ChatPointerObject => _chatPointerObject;
        public global::Assets.Core.Sync.Views.Ui.UiPointerObject InputPointerObject => _inputPointerObject;
        public global::Assets.Core.Sync.Views.Ui.UiPointerObject ButtonPointerObject => _buttonPointerObject;
        public global::Core.Sync.Views.Chat.ChatInputView ChatInputView => _chatInputView;
        public global::UnityEngine.RectTransform Panel => _panel;
        private void Awake() { }
        public string GetInputText() => string.Empty;
        public void ShowPassive() { }
        public void Show() { }
        private void StartWaitCoroutine() { }
        private void StopWaitCoroutine() { }
        private global::System.Collections.IEnumerator WaitCoroutine() { yield break; }
        public void SetInput(string input) { }
        public void Dispose() { }
        public MiniChatView() { }
    }
}
