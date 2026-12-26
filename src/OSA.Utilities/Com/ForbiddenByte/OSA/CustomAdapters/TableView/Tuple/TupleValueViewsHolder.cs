// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.TupleValueViewsHolder
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input;
using frame8.Logic.Misc.Other.Extensions;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple
{
    public abstract class TupleValueViewsHolder : BaseItemViewsHolder
    {
        private TableViewText _TextComponent;
        private Button _Button;
        private ContentSizeFitter _CSF;
        private UnityAction<object> _ValueChangedFromInput;

        public bool HasPendingTransversalSizeChanges { get; set; }

        public ContentSizeFitter CSF
        {
            // PORTED_RVA: 0x90467a8
            get => _CSF;
        }

        public TableViewText TextComponent
        {
            // PORTED_RVA: 0x90467b0
            get => _TextComponent;
        }

        // PORTED_RVA: 0x90467b8
        public override void CollectViews()
        {
            base.CollectViews();

            _Button = root.GetComponent<Button>();
            _CSF = root.GetComponent<ContentSizeFitter>();
            root.GetComponentAtPath("TextPanel/Text", out _TextComponent);
        }

        // PORTED_RVA: 0x9046898
        public virtual void SetClickListener(UnityAction action)
        {
            if (!_Button)
                return;

            if (action == null)
                _Button.onClick.RemoveAllListeners();
            else
                _Button.onClick.AddListener(action);
        }

        // PORTED_RVA: 0x9046958
        public virtual void SetValueChangedFromInputListener(UnityAction<object> action)
        {
            _ValueChangedFromInput = action;
        }

        public abstract void UpdateViews(object value, ITableColumns columnsProvider);

        // PORTED_RVA: 0x9046960
        public virtual void ProcessUnhandledClick()
        {
        }

        // PORTED_RVA: 0x9046964
        public override void MarkForRebuild()
        {
            if (_CSF)
                _CSF.enabled = true;
        }

        // PORTED_RVA: 0x90469e8
        public override void UnmarkForRebuild()
        {
            if (_CSF)
                _CSF.enabled = false;
        }

        // PORTED_RVA: 0x9046a6c
        protected void NotifyValueChangedFromInput(object newValue)
        {
            if (_ValueChangedFromInput != null)
                _ValueChangedFromInput(newValue);
        }

        // PORTED_RVA: 0x9046a88
        protected TupleValueViewsHolder()
        {
        }
    }
}
