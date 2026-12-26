// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicTableViewOptionsPanel
using UnityEngine;
using UnityEngine.UI;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic
{
    public class BasicTableViewOptionsPanel : MonoBehaviour, ITableViewOptionsPanel
    {
        [SerializeField]
        private Button _EnterClearingStateButton;
        [SerializeField]
        private Button _ExitClearingStateButton;
        [SerializeField]
        private GameObject _ClearingStateShownObject;
        [SerializeField]
        private GameObject _NoneStateShownObject;
        [SerializeField]
        private GameObject _LoadingGameObject;
        [SerializeField]
        private CanvasGroup _CanvasGroupToDisableOnLoad;
        private bool _IsClearing;
        private bool _IsLoading;

        public bool IsClearing
        {
            // PORTED_RVA: 0x904c8e0
            get => _IsClearing;
            // PORTED_RVA: 0x904c8e8
            set => SetIsClearing(value);
        }

        public bool IsLoading
        {
            // PORTED_RVA: 0x904ca5c
            get => _IsLoading;
            // PORTED_RVA: 0x904ca64
            set => SetIsLoading(value);
        }

        // PORTED_RVA: 0x904cb40
        private void Start()
        {
            if (_EnterClearingStateButton)
                _EnterClearingStateButton.onClick.AddListener(SetClearing);
            if (_ExitClearingStateButton)
                _ExitClearingStateButton.onClick.AddListener(SetNoClearing);

            SetIsClearing(false);
            SetIsLoading(false);
        }

        // PORTED_RVA: 0x904cca4
        private void Update()
        {
            if (_IsLoading && _LoadingGameObject)
                _LoadingGameObject.transform.Rotate(Vector3.forward, -270f * Time.deltaTime);
        }

        // PORTED_RVA: 0x904cdb4
        private void SetNoClearing()
        {
            SetIsClearing(false);
        }

        // PORTED_RVA: 0x904cdbc
        private void SetClearing()
        {
            SetIsClearing(true);
        }

        // PORTED_RVA: 0x904c8ec
        private void SetIsClearing(bool isClearing)
        {
            if (_EnterClearingStateButton)
                _EnterClearingStateButton.gameObject.SetActive(!isClearing);
            if (_ExitClearingStateButton)
                _ExitClearingStateButton.gameObject.SetActive(isClearing);
            if (_ClearingStateShownObject)
                _ClearingStateShownObject.gameObject.SetActive(isClearing);
            if (_NoneStateShownObject)
                _NoneStateShownObject.gameObject.SetActive(!isClearing);

            _IsClearing = isClearing;
        }

        // PORTED_RVA: 0x904ca68
        private void SetIsLoading(bool isLoading)
        {
            _IsLoading = isLoading;
            if (_LoadingGameObject)
                _LoadingGameObject.SetActive(_IsLoading);
            if (_CanvasGroupToDisableOnLoad)
                _CanvasGroupToDisableOnLoad.blocksRaycasts = !_IsLoading;
        }

        // PORTED_RVA: 0x904cdc4
        public BasicTableViewOptionsPanel()
        {
        }
    }
}
