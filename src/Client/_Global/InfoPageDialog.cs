// PORTED_CLASS: InfoPageDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class InfoPageDialog : global::Assets.Core.Game.Dialogs.ModalDialogController
{
    [global::UnityEngine.SerializeField]
    private global::InfoPageDialogContainer _container;
    private global::Assets.Core.Any.SimpleCancellationToken _animationCancellationToken = new global::Assets.Core.Any.SimpleCancellationToken();
    private global::Assets.Core.Game.Features.InfoView.InfoDialogDescription _infoDialogDescription;
    private global::System.Collections.Generic.IDictionary<string, object> _innerParams;
    private string _contentView;
    private string _analyticsCategory;
    private string _analyticsAction;

    // PORTED_RVA: 0x44c7af0
    public InfoPageDialog()
    {
    }

    // PORTED_RVA: 0x44c6dbc
    protected override void OnShow()
    {
        int delay = GetParam<int>("close_button_interactable_delay", 0) - 1;
        _container.CloseButtonsInteractableState.State = delay < 1 ? 1 : 0;
        if (delay > 0)
        {
            UpdateTimerAmount(delay);
            _animationCancellationToken = new global::Assets.Core.Any.SimpleCancellationToken();
            SetCloseButtonsInteractableWithDelay(delay, _animationCancellationToken);
        }

        _infoDialogDescription = GetParam<global::Assets.Core.Game.Features.InfoView.InfoDialogDescription>("infoDialogDescription", null);
        _innerParams = _infoDialogDescription.Params;
        _container.HeaderCaption.text = global::I2.Loc.LocalizationManager.GetTermTranslation(_infoDialogDescription.HeaderCaptionTerm);
        _container.UpdateSubtitle(string.IsNullOrEmpty(_infoDialogDescription.SubTitleCaptionTerm) ? string.Empty : _infoDialogDescription.SubTitleCaptionTerm);
        _container.UpdateBottomTip(string.IsNullOrEmpty(_infoDialogDescription.BottomCaptionTerm) ? string.Empty : _infoDialogDescription.BottomCaptionTerm);

        _container.FirstText.Term = string.Format("{0}", _innerParams["first_term"]);
        _container.FirstImage.sprite = _manager.LoadManager.GetSprite(string.Format("{0}", _innerParams["first_image"]));
        _container.SecondText.Term = string.Format("{0}", _innerParams["second_term"]);
        _container.SecondImage.sprite = _manager.LoadManager.GetSprite(string.Format("{0}", _innerParams["second_image"]));
        _container.ThirdText.Term = string.Format("{0}", _innerParams["third_term"]);
        _container.ThirdImage.sprite = _manager.LoadManager.GetSprite(string.Format("{0}", _innerParams["third_image"]));
    }

    // PORTED_RVA: 0x44c74f0
    private void UpdateTimerAmount(int timeLeftMilliseconds)
    {
        int seconds = (int)(timeLeftMilliseconds * 0.001f);
        string text = string.Format("{0}{1}", seconds, global::I2.Loc.LocalizationManager.GetTermTranslation("time_seconds"));
        _container.InteractableDelayTimerAmount.text = string.Format(text, "", "", "", "");
    }

    // PORTED_RVA: 0x44c7758
    private async void SetCloseButtonsInteractableWithDelay(int delayMilliseconds, global::Assets.Core.Any.SimpleCancellationToken cancellationToken)
    {
        int counter = delayMilliseconds;
        UpdateTimerAmount(counter);
        while (counter > 0)
        {
            await global::System.Threading.Tasks.Task.Delay(250);
            if (cancellationToken.IsCancelled)
            {
                return;
            }
            counter -= 250;
            UpdateTimerAmount(counter);
        }

        if (!cancellationToken.IsCancelled)
        {
            _container.CloseButtonsInteractableState.State = 1;
        }
    }

    // PORTED_RVA: 0x44c7a54
    protected override void OnNativeReturn()
    {
        CallBackgroundButtonClick();
    }

    // PORTED_RVA: 0x44c7a5c
    protected override global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, object>> GetResult()
    {
        return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Default<(bool, object)>();
    }
}
