// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.MyParams
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker
{
    [global::System.Serializable]
    public class MyParams : global::Com.ForbiddenByte.OSA.CustomParams.BaseParamsWithPrefab
    {
        public int startItemNumber;
        public int increment = 1;
        public global::UnityEngine.Color selectedColor;
        public global::UnityEngine.Color nonSelectedColor;

        // PORTED_RVA: 0x904d604
        public int GetItemValueAtIndex(int index)
        {
            return startItemNumber + increment * index;
        }

        // PORTED_RVA: 0x904d7c8
        public MyParams()
        {
        }
    }
}
