// PORTED_CLASS: CheatOptions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.ComponentModel;
using System.Diagnostics;
using Client.Game.Visual;
using UnityEngine;

public class CheatOptions : INotifyPropertyChanged
{
    private int _seasonIndex;
    private const string _cheatsProviderId = "CheatOptions";
    private static CheatOptions _current;

    // PORTED_RVA: 0x44a4458
    // PORTED_RVA: 0x44a44f4
    public event CheatOptionsPropertyChanged PropertyChanged;

    // PORTED_RVA: 0x44a4640
    // PORTED_RVA: 0x44a46dc
    private event PropertyChangedEventHandler InterfacePropertyChangedEventHandler;

    event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
    {
        // PORTED_RVA: 0x44a4778
        add => InterfacePropertyChangedEventHandler += value;
        // PORTED_RVA: 0x44a477c
        remove => InterfacePropertyChangedEventHandler -= value;
    }

    [Category("Gameplay/Seasons Switcher")]
    [DisplayName("Current State:")]
    [DisplayTooltip("Текущий индекс сезона (только для чтения). Изменяется кнопками «Next Season» и «Previous Season».")]
    [SortOption(1)]
    public int State
    {
        // PORTED_RVA: 0x44a4394
        get => _seasonIndex;
    }

    public static CheatOptions Current
    {
        // PORTED_RVA: 0x44a43a0
        get => _current;
    }

    // PORTED_RVA: 0x44a42cc
    [Category("Gameplay/Seasons Switcher")]
    [DisplayName("Next Season")]
    [DisplayTooltip("Переключает визуальное состояние сезона на индекс +1 (визуальный сезон локации, не Battle Pass).")]
    public void SeasonSwitcherStateForward()
    {
        _seasonIndex++;
        SeasonLocationStateStorage.SetSeasonState(_seasonIndex);
    }

    // PORTED_RVA: 0x44a4330
    [Category("Gameplay/Seasons Switcher")]
    [DisplayName("Previous Season")]
    [DisplayTooltip("Переключает визуальное состояние сезона на индекс -1 (визуальный сезон локации, не Battle Pass).")]
    public void SeasonSwitcherStateBackward()
    {
        _seasonIndex--;
        SeasonLocationStateStorage.SetSeasonState(_seasonIndex);
    }

    // PORTED_RVA: 0x44a439c
    [Conditional("LDOE_DEVELOP")]
    public void UpdateAdminEffects()
    {
    }

    // PORTED_RVA: 0x44a43e8
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void OnStartup()
    {
        _current = new CheatOptions();
    }

    // PORTED_RVA: 0x44a4590
    public void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, propertyName);
        InterfacePropertyChangedEventHandler?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // PORTED_RVA: 0x44a4450
    public CheatOptions()
    {
    }
}
