// PORTED_CLASS: Assets.Core.Game.News.NewsWebViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Factory;
using Assets.Core.Manager;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.News
{
    public class NewsWebViewController
    {
        private const string _nameOfLocalHtml = "web/reload_news.html";
        private const string _nameOfPreloaderHtml = "web/preloader.html";
        private readonly NewsInfoLoader _newsInfoLoader;
        private readonly GameManager _manager;
        private readonly RectTransform _webViewRect;
        private GameObject _webViewGameObject;
        private UniWebView _uniWebView;
        private readonly NewsTransactionsHelper _newsTransactionsHelper;
        private readonly NewsCookies _cookies;
        private string _loadRequest;
        private string _hideShopButtonsParameter;
        private int _countNews;
        private int _offset;
        private int _leftOffset;

        // PORTED_RVA: 0x48771e8
        // PORTED_RVA: 0x4877374
        public event Action OnClose;

        // PORTED_RVA: 0x4878c10
        public GameManager Manager => _manager;

        // PORTED_RVA: 0x4878c18
        public UniWebView WebView => _uniWebView;

        // PORTED_RVA: 0x4878c20
        public string LoadRequest => _loadRequest;

        // PORTED_RVA: 0x4876e80
        public NewsWebViewController(GameManager manager, RectTransform webViewRect)
        {
            _manager = manager;
            _webViewRect = webViewRect;
            _cookies = new NewsCookies();
            _newsInfoLoader = new NewsInfoLoader();
            _newsInfoLoader.OnSuccess += NewsInfoLoaderSuccess;
            _newsInfoLoader.OnFailure += NewsInfoLoaderFailure;
            _newsInfoLoader.OnStartLoad += NewsInfoLoaderOnStartLoad;
            _newsTransactionsHelper = new NewsTransactionsHelper(manager);
            _hideShopButtonsParameter = string.Empty;
        }

        // PORTED_RVA: 0x4878c28
        private void SetUrlSchemas()
        {
            _uniWebView.RemoveUrlScheme("http");
            _uniWebView.RemoveUrlScheme("https");
            _uniWebView.AddUrlScheme("msg");
        }

        // PORTED_RVA: 0x48774ac
        public void Start()
        {
            ClearWebView();
            InitWebView();
            _newsInfoLoader.Load();
        }

        // PORTED_RVA: 0x4878d50
        private void InitWebView()
        {
            UniWebView.SetJavaScriptEnabled(true);
            UniWebView.SetAllowJavaScriptOpenWindow(true);
            CreateWebViewGameObject();
            AddWebViewListeners();
            _uniWebView.ReferenceRectTransform = _webViewRect;
            _cookies.Load();
        }

        // PORTED_RVA: 0x4878da8
        private void CreateWebViewGameObject()
        {
            _webViewGameObject = new GameObject("UniWebView");
            _uniWebView = _webViewGameObject.AddComponent<UniWebView>();
            _uniWebView.CleanCache();
            _uniWebView.BackgroundColor = new Color(0f, 0f, 0f, 0f);
            _webViewGameObject.transform.SetParent(_webViewRect);
            _uniWebView.SetZoomEnabled(false);
            SetUrlSchemas();
        }

        // PORTED_RVA: 0x4878ed4
        private void AddWebViewListeners()
        {
            _uniWebView.OnPageFinished += UniWebViewOnPageFinished;
            _uniWebView.OnMessageReceived += UniWebViewOnMessageReceived;
            _uniWebView.OnKeyCodeReceived += UniWebViewOnKeyCodeReceived;
        }

        // PORTED_RVA: 0x487901c
        private void UniWebViewOnKeyCodeReceived(UniWebView webview, int keycode)
        {
            if (keycode == 4)
            {
                OnClose?.Invoke();
            }
        }

        // PORTED_RVA: 0x4879040
        private void SaveAllNews()
        {
            if (_cookies == null || _newsInfoLoader?.RemoteNewsData == null)
            {
                return;
            }

            _cookies.Add(_newsInfoLoader.RemoteNewsData.GetNotViewedNews(_manager));
            _cookies.Save();
        }

        // PORTED_RVA: 0x487936c
        private void NewsInfoLoaderSuccess(RemoteNewsData remoteNewsData)
        {
            if (remoteNewsData != null)
            {
                LoadNewsRemoteHtml(remoteNewsData);
            }
        }

        // PORTED_RVA: 0x48794d8
        private void NewsInfoLoaderFailure()
        {
            ShowLocalHtmlPage();
        }

        // PORTED_RVA: 0x48796b4
        private void NewsInfoLoaderOnStartLoad()
        {
            string url = UniWebViewHelper.StreamingAssetURLForPath(_nameOfPreloaderHtml);
            _uniWebView.Load(url);
            _uniWebView.Show();
        }

        // PORTED_RVA: 0x48794dc
        private void ShowLocalHtmlPage()
        {
            string baseUrl = UniWebViewHelper.StreamingAssetURLForPath(_nameOfLocalHtml);
            string caption = LocalizationManager.GetTermTranslation("ui_news_load_failed_caption");
            string btn = LocalizationManager.GetTermTranslation("ui_news_try_again_button");
            string query = string.Empty;
            if (!string.IsNullOrEmpty(caption) && !string.IsNullOrEmpty(btn))
            {
                query = "?msg=" + caption + "&btn=" + btn;
            }

            _uniWebView.Load(baseUrl + query);
            _uniWebView.Show();
        }

        // PORTED_RVA: 0x4879378
        private void LoadNewsRemoteHtml(RemoteNewsData remoteNewsData)
        {
            _loadRequest = GetUrlRequest(remoteNewsData);
            string history = _countNews > 0
                ? string.Format("&count_news={0}&offset={1}&left_offset={2}", _countNews, _offset, _leftOffset)
                : string.Empty;
            _uniWebView.Load(NewsWebViewUtility.GetHostUrl() + _loadRequest + _hideShopButtonsParameter + history);
        }

        // PORTED_RVA: 0x48797bc
        private void BuildNewsAction(UniWebViewMessage message)
        {
            INewsWebViewAction action = FactoryManager.Factory.Build<INewsWebViewAction>(message.Path, new object[] { this });
            action.Save(_cookies, message.Args["id"]);
            action.Execute(message.Args["resource"]);
            GetViewHistory(message);
        }

        // PORTED_RVA: 0x4879a38
        private void GetViewHistory(UniWebViewMessage message)
        {
            if (message.Args.TryGetValue("count_news", out string countNews))
            {
                int.TryParse(countNews, out _countNews);
            }

            if (message.Args.TryGetValue("offset", out string offset))
            {
                int.TryParse(offset, out _offset);
            }

            if (message.Args.TryGetValue("left_offset", out string leftOffset))
            {
                int.TryParse(leftOffset, out _leftOffset);
            }
        }

        // PORTED_RVA: 0x4879744
        private string GetUrlRequest(RemoteNewsData remoteNewsData)
        {
            return NewsWebViewUtility.GetRequest(NewsWebViewUtility.GetLangCode(), NewsWebViewUtility.GetFormatDate(_manager), string.Empty, string.Empty);
        }

        // PORTED_RVA: 0x48774ec
        public void SetActiveShopButtons(bool isActive)
        {
            _hideShopButtonsParameter = isActive ? string.Empty : "&hide_shop_buttons=true";
        }

        // PORTED_RVA: 0x4879d90
        private void UniWebViewOnPageFinished(UniWebView webView, int statusCode, string url)
        {
            SetUrlSchemas();
            _uniWebView.Show();
        }

        // PORTED_RVA: 0x4879dc8
        private void UniWebViewOnMessageReceived(UniWebView webView, UniWebViewMessage message)
        {
            BuildNewsAction(message);
        }

        // PORTED_RVA: 0x4877410
        public void Detach()
        {
            _newsTransactionsHelper.Detach();
            _newsInfoLoader.Dispose();
            ClearWebView();
            _countNews = 0;
            _offset = 0;
            _leftOffset = 0;
            _cookies.Save();
        }

        // PORTED_RVA: 0x4878ccc
        private void ClearWebView()
        {
            RemoveWebViewListeners();
            UnityEngine.Object.Destroy(_uniWebView);
            UnityEngine.Object.Destroy(_webViewGameObject);
            _uniWebView = null;
        }

        // PORTED_RVA: 0x4879dec
        private void RemoveWebViewListeners()
        {
            if (_uniWebView == null)
            {
                return;
            }

            _uniWebView.OnPageFinished -= UniWebViewOnPageFinished;
            _uniWebView.OnMessageReceived -= UniWebViewOnMessageReceived;
            _uniWebView.OnKeyCodeReceived -= UniWebViewOnKeyCodeReceived;
        }

        // PORTED_RVA: 0x48775f0
        public void Dispose()
        {
            _newsInfoLoader.OnSuccess -= NewsInfoLoaderSuccess;
            _newsInfoLoader.OnFailure -= NewsInfoLoaderFailure;
            _newsInfoLoader.OnStartLoad -= NewsInfoLoaderOnStartLoad;
            _newsTransactionsHelper.Detach();
            _newsInfoLoader.Dispose();
            ClearWebView();
        }
    }
}
