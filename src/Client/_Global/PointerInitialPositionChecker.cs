// PORTED_CLASS: PointerInitialPositionChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class PointerInitialPositionChecker
{
    private bool _pointerOverGameObjectOnInitialClick;

    // PORTED_RVA: 0x44bc930
    public PointerInitialPositionChecker()
    {
    }

    // PORTED_RVA: 0x44bc8b8
    public void LateUpdate()
    {
        if (global::UnityEngine.Input.GetMouseButtonDown(0))
        {
            _pointerOverGameObjectOnInitialClick = global::Assets.Core.Game.Battle.Touch.TouchController.IsAnyFingerOverUIElement();
        }
    }

    // PORTED_RVA: 0x44bc928
    public bool PointerWasOverGameObjectOnInitialClick()
    {
        return _pointerOverGameObjectOnInitialClick;
    }
}
