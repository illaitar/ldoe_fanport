// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.Basic.BasicHeaderValueViewsHolder
using frame8.Logic.Misc.Other.Extensions;
using UnityEngine;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.Basic
{
    public class BasicHeaderValueViewsHolder : TupleValueViewsHolder
    {
        private RectTransform _ArrowRT;

        // PORTED_RVA: 0x9046ad8
        public override void CollectViews()
        {
            base.CollectViews();

            _ArrowRT = root.GetComponentAtPath<RectTransform>("SortArrow");
        }

        // PORTED_RVA: 0x9046b58
        public override void UpdateViews(object value, ITableColumns columnsProvider)
        {
            string title = (string)value;
            if (columnsProvider.GetColumnState(ItemIndex).CurrentlyReadOnly)
                title += "\n<color=#00000030><size=10>Read-only</size></color>";

            TextComponent.text = title;
            UpdateArrowFromSortType(columnsProvider.GetColumnState(ItemIndex).CurrentSortingType);
        }

        // PORTED_RVA: 0x9046e18
        private void UpdateArrowFromSortType(TableValueSortType type)
        {
            if (!_ArrowRT)
                return;

            float scale = type == TableValueSortType.NONE ? 0.5f : 1f;
            float zRot = type == TableValueSortType.NONE ? 0f : (type == TableValueSortType.ASCENDING ? 90f : -90f);

            _ArrowRT.localScale = Vector3.one * scale;
            var euler = _ArrowRT.localRotation.eulerAngles;
            euler.z = zRot;
            _ArrowRT.localRotation = Quaternion.Euler(euler);
        }

        // PORTED_RVA: 0x9046fc4
        public BasicHeaderValueViewsHolder()
        {
        }
    }
}
