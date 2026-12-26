// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker
{
    public class DateTimePickerAdapter : global::Com.ForbiddenByte.OSA.Core.OSA<global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.MyParams, global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.MyItemViewsHolder>
    {
        public event global::System.Action<int> OnSelectedValueChanged;
        public int SelectedValue { get; private set; }

        // PORTED_RVA: 0x904d3ec
        protected override void Start()
        {
            if (!IsInitialized)
                Init();
        }

        // PORTED_RVA: 0x904d434
        protected override void Update()
        {
            base.Update();
            if (!IsInitialized || VisibleItemsCount == 0)
                return;

            int middleIndex = VisibleItemsCount / 2;
            var middleVH = GetItemViewsHolder(middleIndex);
            int prevSelected = SelectedValue;
            SelectedValue = _Params.GetItemValueAtIndex(middleVH.ItemIndex);
            middleVH.background.CrossFadeColor(_Params.selectedColor, 0.1f, false, false);

            for (int i = 0; i < VisibleItemsCount; ++i)
            {
                if (i != middleIndex)
                    GetItemViewsHolder(i).background.CrossFadeColor(_Params.nonSelectedColor, 0.1f, false, false);
            }

            if (prevSelected != SelectedValue && OnSelectedValueChanged != null)
                OnSelectedValueChanged(SelectedValue);
        }

        // PORTED_RVA: 0x904d610
        protected override global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.MyItemViewsHolder CreateViewsHolder(int itemIndex)
        {
            var instance = new global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.MyItemViewsHolder();
            instance.Init(_Params.ItemPrefab, _Params.Content, itemIndex, true, true);
            return instance;
        }

        // PORTED_RVA: 0x904d6ac
        protected override void UpdateViewsHolder(global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.MyItemViewsHolder newOrRecycled)
        {
            newOrRecycled.titleText.text = _Params.GetItemValueAtIndex(newOrRecycled.ItemIndex).ToString() ?? "";
        }

        // PORTED_RVA: 0x904d75c
        private void ChangeItemsCountWithChecks(int newCount)
        {
            ResetItems(newCount < 5 ? 4 : newCount, false, false);
        }

        // PORTED_RVA: 0x904d780
        public DateTimePickerAdapter()
        {
        }
    }
}
