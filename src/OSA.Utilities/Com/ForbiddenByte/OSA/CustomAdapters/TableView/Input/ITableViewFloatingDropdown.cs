// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input.ITableViewFloatingDropdown
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input
{
    public interface ITableViewFloatingDropdown
    {
        event global::System.Action Closed;
        global::UnityEngine.Events.UnityEvent<int> onValueChanged { get; }
        int value { get; set; }
        int OptionsCount { get; }
        void ClearOptions();
        void AddOptions(global::System.Collections.Generic.List<string> options);
        void Show();
        void Hide();
    }
}
