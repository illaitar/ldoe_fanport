// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseButtonStateControllerBase`1
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public abstract class UseButtonStateControllerBase<TState> : ButtonStateController<TState> where TState : ButtonModelState
    {
        private const double UpdateDuration = 0.25;
        protected readonly int _showTrigger = Animator.StringToHash("Show");
        protected readonly int _hideTrigger = Animator.StringToHash("Hide");
        protected readonly CharacterModel _characterModel;
        protected readonly UseContainer _useContainer;
        protected bool _isAvalable;
        private bool _disposed;
        private double _elapsedTime;
        private int _currentAnimatorState;
        private int _nextAnimatorState;

        // PORTED_RVA: 0x7cf277c
        protected UseButtonStateControllerBase(TState state, UseContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _useContainer = container;
            _characterModel = (CharacterModel)locationObject;
            OnNewItemSelected(_characterModel.UseTarget.Item, true);
            _characterModel.UseTarget.Selected += OnUseTargetSelected;
        }

        // PORTED_RVA: 0x7cf2960
        private void OnUseTargetSelected(Selection<ILocationObject> self, ILocationObject olditem, ILocationObject newitem)
        {
            if (!_disposed)
            {
                OnNewItemSelected(newitem, false);
            }
        }

        // PORTED_RVA: 0x7cf2988
        protected virtual void OnNewItemSelected(ILocationObject newitem, bool immediate)
        {
            SetIcon(SetAvailable(newitem, immediate) ? GetIcon(newitem) : _useContainer.DefaultSprite);
        }

        // PORTED_RVA: 0x7cf29ec
        protected override void OnSelfEnable()
        {
            OnNewItemSelected(_characterModel.UseTarget.Item, false);
        }

        // PORTED_RVA: 0x7cf2a50
        protected virtual bool SetAvailable(ILocationObject newitem, bool immediate)
        {
            bool available = GetAvailable(newitem);
            if (_isAvalable != available || immediate)
            {
                _isAvalable = available;
                UpdateAnimatorState();
                return _isAvalable;
            }
            return available;
        }

        // PORTED_RVA: 0x7cf2ab8
        protected virtual bool GetAvailable(ILocationObject newitem)
        {
            return newitem != null;
        }

        // PORTED_RVA: 0x7cf2ac4
        protected virtual void UpdateAnimatorState()
        {
            if (Container.Animator.gameObject.activeInHierarchy)
            {
                _nextAnimatorState = _isAvalable ? _showTrigger : _hideTrigger;
            }
        }

        // PORTED_RVA: 0x7cf2b20
        protected void SetAnimatorState(int animatorState)
        {
            _nextAnimatorState = animatorState;
        }

        // PORTED_RVA: 0x7cf2b28
        protected virtual Sprite GetIcon(ILocationObject locationObject)
        {
            if (!ProducerInteractionUse.TryGetUseIcon(Context, locationObject, out string iconId))
            {
                iconId = Context.References.LocationObjectsViews[locationObject.LocationObjectId].GetUseIcon(Context, locationObject);
            }
            return _battleController.Manager.LoadManager.GetSprite(iconId);
        }

        // PORTED_RVA: 0x7cf2c94
        protected void SetIcon(Sprite icon)
        {
            if (_useContainer.IconSprite.sprite != icon)
            {
                _useContainer.IconSprite.sprite = icon;
            }
        }

        // PORTED_RVA: 0x7cf2d38
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x7cf2dc4
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x7cf2e30
        protected override void OnUpdate()
        {
            if (_currentAnimatorState != _nextAnimatorState)
            {
                _currentAnimatorState = _nextAnimatorState;
                Container.Animator.SetTrigger(_nextAnimatorState);
            }
        }

        // PORTED_RVA: 0x7cf2e6c
        protected override void OnDispose()
        {
            _characterModel.UseTarget.Selected -= OnUseTargetSelected;
            _disposed = true;
        }
    }
}
