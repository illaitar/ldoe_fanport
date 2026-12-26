// PORTED_CLASS: InfoPageDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

public class InfoPageDialogContainer : global::UnityEngine.MonoBehaviour
{
    [field: global::UnityEngine.SerializeField]
    public global::TMPro.CustomText HeaderCaption { get; private set; }
    [field: global::UnityEngine.SerializeField]
    public global::I2.Loc.Localize SubTitle { get; private set; }
    [field: global::UnityEngine.SerializeField]
    public global::I2.Loc.Localize BottomTip { get; private set; }
    [field: global::UnityEngine.SerializeField]
    public global::Assets.Core.Game.UI.State.StateRectTransform BottomTipState { get; private set; }
    [field: global::UnityEngine.SerializeField]
    public global::Assets.Core.Game.UI.State.StateGroup CloseButtonsInteractableState { get; private set; }
    [field: global::UnityEngine.SerializeField]
    public global::TMPro.CustomText InteractableDelayTimerAmount { get; private set; }
    [field: global::UnityEngine.SpaceAttribute]
    [field: global::UnityEngine.SerializeField]
    public global::I2.Loc.Localize FirstText { get; private set; }
    [field: global::UnityEngine.SerializeField]
    public global::UnityEngine.UI.Image FirstImage { get; private set; }
    [field: global::UnityEngine.SpaceAttribute]
    [field: global::UnityEngine.SerializeField]
    public global::I2.Loc.Localize SecondText { get; private set; }
    [field: global::UnityEngine.SerializeField]
    public global::UnityEngine.UI.Image SecondImage { get; private set; }
    [field: global::UnityEngine.SpaceAttribute]
    [field: global::UnityEngine.SerializeField]
    public global::I2.Loc.Localize ThirdText { get; private set; }
    [field: global::UnityEngine.SerializeField]
    public global::UnityEngine.UI.Image ThirdImage { get; private set; }

    // PORTED_RVA: 0x44c7ea4
    public InfoPageDialogContainer()
    {
    }

    // PORTED_RVA: 0x44c7828
    public void UpdateSubtitle(string subtitle)
    {
        bool empty = string.IsNullOrEmpty(subtitle);
        SubTitle.gameObject.SetSafeActive(!empty);
        if (!empty)
        {
            SubTitle.Term = subtitle;
        }
    }

    // PORTED_RVA: 0x44c789c
    public void UpdateBottomTip(string bottomTip)
    {
        bool empty = string.IsNullOrEmpty(bottomTip);
        BottomTip.gameObject.SetSafeActive(!empty);
        BottomTipState.State = empty ? 0 : 1;
        if (!empty)
        {
            BottomTip.Term = bottomTip;
        }
    }
}
