// PORTED_CLASS: Assets.Core.Game.Dialogs.UiToolkitDialogTweenController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Base;
using Common.ReactCore;
using UIToolkit.Library.Tweens;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class UiToolkitDialogTweenController : IController
    {
        private readonly IDialogModel _model;
        private readonly TweenAnimationElement _animations;
        private readonly string _openGroupId;
        private readonly string _hideGroupId;
        private TweenGroup _hide;

        // PORTED_RVA: 0x4d507ec
        public UiToolkitDialogTweenController(IDialogModel model, TweenAnimationElement animations, string openGroupId, string hideGroupId)
        {
            _model = model;
            _animations = animations;
            _openGroupId = openGroupId;
            _hideGroupId = hideGroupId;
        }

        // PORTED_RVA: 0x4d50860
        public void Activate()
        {
            if (_animations == null)
            {
                return;
            }

            _hide = _animations.GetGroup(_hideGroupId);
            _hide.StopAndReset();
            _model.Animated.Value = true;
            _animations.GetGroup(_openGroupId).Play();
        }

        // PORTED_RVA: 0x4d50990
        public void Deactivate()
        {
            if (_animations == null)
            {
                return;
            }

            _animations.GetGroup(_openGroupId).Stop();
            if (!_model.IsShow.Value && !_model.IsHidden.Value)
            {
                if (_animations.panel == null)
                {
                    _model.Close();
                    return;
                }

                _hide.Complete += OnHidden;
                _hide.Play();
            }
        }

        // PORTED_RVA: 0x4d50bd8
        private void OnHidden()
        {
            _hide.Complete -= OnHidden;
            _model.Close();
        }
    }
}
