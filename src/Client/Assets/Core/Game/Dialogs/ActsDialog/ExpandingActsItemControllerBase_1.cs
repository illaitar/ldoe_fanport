// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ExpandingActsItemControllerBase`1
using System;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Manager;
using LdoeClient.Utils;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public abstract class ExpandingActsItemControllerBase<T> : BaseCoreController, IExpandingActsItem
        where T : class, IExpandingActsItemDescription
    {
        protected readonly ExpandingActsItemContainer _container;
        protected readonly GameManager _manager;
        protected readonly T _description;
        protected readonly Selection<T> _selection;
        private bool _isOpen;

        // PORTED_RVA: 0x6b46a8c
        // PORTED_RVA: 0x6b46b3c
        public event Action<IExpandingActsItem> ItemExpanded;

        // PORTED_RVA: 0x6b46bec
        public RectTransform Rect => _container.Rect;

        // PORTED_RVA: 0x6b46c04
        public IExpandingActsItemDescription Description => _description;

        // PORTED_RVA: 0x6b46c0c
        protected ExpandingActsItemControllerBase(ExpandingActsItemContainer container, GameManager manager, T description, Selection<T> selection)
        {
            _container = container;
            _manager = manager;
            _description = description;
            _selection = selection;
        }

        // PORTED_RVA: 0x6b46c80
        protected override void OnActivate()
        {
            Attach();
        }

        // PORTED_RVA: 0x6b46c90
        public void Show()
        {
            _container.SetActive(true);
            OnShow();
            if (!_description.AccessRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                DrawLockItem();
                _container.UpdateChangeStateButton(2);
                _container.Animator.SetTrigger(_container.ImmediateLockTrigger);
                _isOpen = false;
            }
            else if (_selection.Item == _description)
            {
                DrawOpenItem();
                _container.UpdateChangeStateButton(1, _description.ChangeStateButtonCloseTerm);
                _container.Animator.SetTrigger(_container.ImmediateOpenTrigger);
                _isOpen = true;
            }
            else
            {
                DrawCloseItem();
                _container.UpdateChangeStateButton(0, _description.ChangeStateButtonOpenTerm);
                _container.Animator.SetTrigger(_container.ImmediateCloseTrigger);
                _isOpen = false;
            }
        }

        protected abstract void OnAttach();
        protected abstract void OnDetach();

        // PORTED_RVA: 0x6b46ff8
        private void Attach()
        {
            _container.CloseOpenButton.onClick.AddListener(OnCloseOpenButtonClicked);
            if (_selection != null)
            {
                _selection.Selected += OnItemSelected;
            }

            OnAttach();
        }

        // PORTED_RVA: 0x6b470fc
        private void Detach()
        {
            _container.CloseOpenButton.onClick.RemoveListener(OnCloseOpenButtonClicked);
            if (_selection != null)
            {
                _selection.Selected -= OnItemSelected;
            }

            OnDetach();
        }

        // PORTED_RVA: 0x6b47200
        private void OnCloseOpenButtonClicked()
        {
            if (!_description.AccessRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                return;
            }

            if (_container.Animator.IsInTransition(0))
            {
                return;
            }

            _selection.Item = _isOpen ? null : _description;
        }

        // PORTED_RVA: 0x6b473d8
        private void OnItemSelected(Selection<T> self, T oldItem, T newItem)
        {
            if (oldItem == newItem)
            {
                return;
            }

            if (_description == oldItem)
            {
                DrawCloseItem();
                _container.UpdateChangeStateButton(0, _description.ChangeStateButtonOpenTerm);
                _container.Animator.ResetTrigger(_container.ExpandTrigger);
                _container.Animator.SetTrigger(_container.CloseTrigger);
                _isOpen = false;
            }

            if (_description == newItem)
            {
                DrawOpenItem();
                _container.UpdateChangeStateButton(1, _description.ChangeStateButtonCloseTerm);
                _container.Animator.ResetTrigger(_container.CloseTrigger);
                _isOpen = true;
                _container.StartAnimation(OnItemExpanded);
            }
        }

        // PORTED_RVA: 0x6b4763c
        private void OnItemExpanded()
        {
            ItemExpanded?.Invoke(this);
        }

        // PORTED_RVA: 0x6b4765c
        public void Hide()
        {
            _container.StopAnimation();
            _container.SetActive(false);
            OnHide();
        }

        // PORTED_RVA: 0x6b476a0
        protected override void OnDeactivate()
        {
            Detach();
            _container.StopAnimation();
        }

        protected abstract void OnShow();

        // PORTED_RVA: 0x6b476d0
        protected virtual void OnHide()
        {
        }

        protected abstract void DrawLockItem();
        protected abstract void DrawOpenItem();
        protected abstract void DrawCloseItem();
    }
}
