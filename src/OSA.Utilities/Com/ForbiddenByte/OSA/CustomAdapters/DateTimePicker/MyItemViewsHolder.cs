// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.MyItemViewsHolder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker
{
    public class MyItemViewsHolder : global::Com.ForbiddenByte.OSA.Core.BaseItemViewsHolder
    {
        public global::UnityEngine.UI.Image background;
        public global::UnityEngine.UI.Text titleText;

        // PORTED_RVA: 0x904d7d8
        public override void CollectViews()
        {
            base.CollectViews();
            background = root.GetComponent<global::UnityEngine.UI.Image>();
            titleText = root.GetComponentInChildren<global::UnityEngine.UI.Text>();
        }

        // PORTED_RVA: 0x904d6a4
        public MyItemViewsHolder()
        {
        }
    }
}
