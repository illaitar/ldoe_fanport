// PORTED_CLASS: Assets.Core.Manager.Ads.AdsUnityEditor.Core.AdsTestHelper
namespace Assets.Core.Manager.Ads.AdsUnityEditor.Core
{
    internal sealed class AdsTestHelper
    {
        private static global::System.EventHandler<global::Assets.Core.Manager.Ads.AdsUnityEditor.Core.AdsFinishEventArgs> _showCompletionHandler;

        // PORTED_RVA: 0x5b4c0d0
        public static global::System.ValueTuple<global::UnityEngine.GameObject, global::UnityEngine.GameObject> CreateRoot()
        {
            global::UnityEngine.GameObject parent = new global::UnityEngine.GameObject("Ads Placeholder");
            global::UnityEngine.GameObject canvas = global::UnityEngine.Screen.width < global::UnityEngine.Screen.height
                ? CreateCanvas(parent, "Canvas(Portrait)", 1200, 1600)
                : CreateCanvas(parent, "Canvas(Landscape)", 1600, 1200);
            return new global::System.ValueTuple<global::UnityEngine.GameObject, global::UnityEngine.GameObject>(canvas, parent);
        }

        // PORTED_RVA: 0x5b4cbe4
        public static global::UnityEngine.GameObject CreateCanvas(global::UnityEngine.GameObject parentGameObject, string gameObjectName, int width, int height)
        {
            global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject(gameObjectName);
            global::UnityEngine.Canvas canvas = gameObject.AddComponent<global::UnityEngine.Canvas>();
            global::UnityEngine.UI.CanvasScaler canvasScaler = gameObject.AddComponent<global::UnityEngine.UI.CanvasScaler>();
            gameObject.AddComponent<global::UnityEngine.UI.GraphicRaycaster>();
            gameObject.transform.SetParent(parentGameObject.transform);
            canvas.renderMode = global::UnityEngine.RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32767;
            canvasScaler.uiScaleMode = global::UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasScaler.screenMatchMode = global::UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            canvasScaler.matchWidthOrHeight = width > height ? 0f : 1f;
            canvasScaler.referenceResolution = new global::UnityEngine.Vector2(width, height);
            if (global::UnityEngine.EventSystems.EventSystem.current == null)
            {
                new global::UnityEngine.GameObject("EventSystem", typeof(global::UnityEngine.EventSystems.EventSystem), typeof(global::UnityEngine.EventSystems.StandaloneInputModule));
            }

            gameObject.SetActive(true);
            return gameObject;
        }

        // PORTED_RVA: 0x5b4cf10
        public static void CreateImage(global::UnityEngine.GameObject canvasGameObject, int width, int height)
        {
            global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("Image");
            gameObject.transform.SetParent(canvasGameObject.transform);
            gameObject.transform.localPosition = global::UnityEngine.Vector3.zero;
            global::UnityEngine.UI.Image image = gameObject.AddComponent<global::UnityEngine.UI.Image>();
            image.color = new global::UnityEngine.Color(0.34901962f, 0.26666668f, 0.26666668f, 1f);
            image.GetComponent<global::UnityEngine.RectTransform>().sizeDelta = new global::UnityEngine.Vector2(width, height);
        }

        // PORTED_RVA: 0x5b4d0a8
        public static void CreateButton(global::UnityEngine.GameObject canvasGameObject, int x, int y, int width, int height, global::UnityEngine.Vector2 anchorMin, global::UnityEngine.Vector2 anchorMax, string buttonText, global::UnityEngine.Events.UnityAction onButtonClick)
        {
            global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject(buttonText);
            gameObject.transform.SetParent(canvasGameObject.transform);
            gameObject.transform.localPosition = new global::UnityEngine.Vector3(x, y, 0f);
            global::UnityEngine.RectTransform rectTransform = gameObject.AddComponent<global::UnityEngine.RectTransform>();
            global::UnityEngine.UI.Button button = gameObject.AddComponent<global::UnityEngine.UI.Button>();
            global::UnityEngine.UI.Image image = gameObject.AddComponent<global::UnityEngine.UI.Image>();
            rectTransform.sizeDelta = new global::UnityEngine.Vector2(width, height);
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            button.onClick.AddListener(onButtonClick);
            button.targetGraphic = image;
            image.sprite = global::UnityEngine.Resources.Load<global::UnityEngine.Sprite>("UI/Skin/UISprite.psd");
            image.type = global::UnityEngine.UI.Image.Type.Sliced;
            global::UnityEngine.GameObject textGo = new global::UnityEngine.GameObject("Text");
            textGo.transform.SetParent(gameObject.transform);
            textGo.transform.localPosition = global::UnityEngine.Vector3.zero;
            global::UnityEngine.UI.Text text = textGo.AddComponent<global::UnityEngine.UI.Text>();
            text.text = buttonText;
            text.fontSize = 20;
            text.font = global::UnityEngine.Resources.GetBuiltinResource<global::UnityEngine.Font>("LegacyRuntime.ttf");
            text.alignment = global::UnityEngine.TextAnchor.MiddleCenter;
            text.color = global::UnityEngine.Color.black;
        }

        // PORTED_RVA: 0x5b4c1d8
        // PORTED_RVA: 0x5b4d610
        // PORTED_RVA: 0x5b4d62c
        // PORTED_RVA: 0x5b4d648
        public static void CreatePlaceholder(global::UnityEngine.GameObject canvasGameObject, int textureWidth, int textureHeight, global::System.Action closeAction, global::System.Action skipAction, global::System.Action dropAction)
        {
            CreateImage(canvasGameObject, textureWidth, textureHeight);
            CreateButton(canvasGameObject, -100, -50, 150, 50, global::UnityEngine.Vector2.one, global::UnityEngine.Vector2.one, "Close", () => closeAction?.Invoke());
            CreateButton(canvasGameObject, 100, -50, 150, 50, global::UnityEngine.Vector2.up, global::UnityEngine.Vector2.up, "Skip", () => skipAction?.Invoke());
            CreateButton(canvasGameObject, 0, -50, 150, 50, new global::UnityEngine.Vector2(0.5f, 1f), new global::UnityEngine.Vector2(0.5f, 1f), "Drop", () => dropAction?.Invoke());
        }

        // PORTED_RVA: 0x5b4c47c
        public static global::UnityEngine.UI.Text CreateText(global::UnityEngine.GameObject canvasGameObject, int textureWidth, int textureHeight, int fontSize = 20)
        {
            global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("Label");
            gameObject.transform.SetParent(canvasGameObject.transform, false);
            global::UnityEngine.RectTransform rectTransform = gameObject.AddComponent<global::UnityEngine.RectTransform>();
            rectTransform.sizeDelta = new global::UnityEngine.Vector2(textureWidth, textureHeight);
            rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
            global::UnityEngine.UI.Text text = gameObject.AddComponent<global::UnityEngine.UI.Text>();
            text.fontSize = fontSize;
            text.font = global::UnityEngine.Resources.GetBuiltinResource<global::UnityEngine.Font>("LegacyRuntime.ttf");
            text.alignment = global::UnityEngine.TextAnchor.MiddleCenter;
            text.color = global::UnityEngine.Color.white;
            text.raycastTarget = false;
            return text;
        }

        // PORTED_RVA: 0x5b4d4b8
        // PORTED_RVA: 0x5b4d66c
        // PORTED_RVA: 0x5b4d6f8
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Assets.Core.Manager.Ads.AdsShowResult> ShowAdsPlaceholder(string id, string actionId, float time = 0f)
        {
            global::UnityEngine.GameObject go = new global::UnityEngine.GameObject("AdsEditorPlaceHolderObject");
            go.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave | global::UnityEngine.HideFlags.HideInInspector;
            global::Assets.Core.Manager.Ads.AdsUnityEditor.Core.AdsPlaceholder adsPlaceholder = go.AddComponent<global::Assets.Core.Manager.Ads.AdsUnityEditor.Core.AdsPlaceholder>();
            _showCompletionHandler = (sender, args) =>
            {
                adsPlaceholder.OnFinish -= _showCompletionHandler;
                global::UnityEngine.Object.Destroy(go);
            };
            adsPlaceholder.OnFinish += _showCompletionHandler;
            adsPlaceholder.Show(id, actionId, time);
            while (!adsPlaceholder.State.isFinished)
            {
                await global::System.Threading.Tasks.Task.Yield();
            }

            return adsPlaceholder.State.result;
        }

        // PORTED_RVA: 0x5b4d5b4
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _showCompletionHandler = null;
        }

        // PORTED_RVA: 0x5b4d608
        public AdsTestHelper()
        {
        }
    }
}
