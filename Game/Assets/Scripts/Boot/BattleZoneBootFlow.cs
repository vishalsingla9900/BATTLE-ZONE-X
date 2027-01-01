using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using BattleZone.Backend;

namespace BattleZone.Boot
{
    public sealed class BattleZoneBootFlow : MonoBehaviour
    {
        private enum Screen { Splash, Island, Login, Lobby, Match }
        [SerializeField] private float splashSeconds = 2.5f;
        [SerializeField] private float islandSeconds = 3.5f;
        [SerializeField] private string gameTitle = "BATTLE ZONE X";
        private Canvas canvas;
        private Text heading;
        private Text detail;
        private Text status;
        private Button primary;
        private Button guest;
        private GameObject playerPreview;
        private Camera worldCamera;
        private Screen current;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateBootFlow()
        {
            if (FindObjectOfType<BattleZoneBootFlow>() != null) return;
            new GameObject("BZX Boot Flow").AddComponent<BattleZoneBootFlow>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            if (FindObjectOfType<EventSystem>() == null) new GameObject("BZX Event System", typeof(EventSystem), typeof(StandaloneInputModule));
            CreateWorldCamera();
            BuildUi();
            StartCoroutine(Sequence());
        }

        private IEnumerator Sequence()
        {
            Show(Screen.Splash);
            yield return new WaitForSeconds(splashSeconds);
            Show(Screen.Island);
            yield return new WaitForSeconds(islandSeconds);
            Show(Screen.Login);
        }

        private void BuildUi()
        {
            var canvasObject = new GameObject("BZX UI Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            heading = MakeText("Heading", 64, TextAnchor.MiddleCenter, new Vector2(.5f,.78f), new Vector2(.9f,.18f));
            detail = MakeText("Detail", 26, TextAnchor.MiddleCenter, new Vector2(.5f,.60f), new Vector2(.86f,.12f));
            status = MakeText("Status", 22, TextAnchor.MiddleCenter, new Vector2(.5f,.18f), new Vector2(.9f,.10f));
            primary = MakeButton("Continue", new Vector2(.5f,.32f), new Vector2(.30f,.09f), () => Show(Screen.Login));
            guest = MakeButton("Continue as Guest", new Vector2(.5f,.40f), new Vector2(.32f,.09f), StartGuestLogin);
            var background = new GameObject("Dark futuristic background", typeof(Image));
            background.transform.SetParent(canvas.transform, false);
            background.transform.SetAsFirstSibling();
            var bgRect = background.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero; bgRect.anchorMax = Vector2.one; bgRect.offsetMin = Vector2.zero; bgRect.offsetMax = Vector2.zero;
            background.GetComponent<Image>().color = new Color(.025f,.045f,.075f,.24f);
        }

        private Text MakeText(string name, int size, TextAnchor anchor, Vector2 position, Vector2 dimensions)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Outline));
            go.transform.SetParent(canvas.transform, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = position; rect.anchorMax = position; rect.sizeDelta = new Vector2(1920*dimensions.x,1080*dimensions.y);
            var text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size; text.alignment = anchor; text.color = new Color(.75f,.92f,1f); text.text = "";
            return text;
        }

        private Button MakeButton(string label, Vector2 position, Vector2 dimensions, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(canvas.transform, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = position; rect.anchorMax = position; rect.sizeDelta = new Vector2(1920*dimensions.x,1080*dimensions.y);
            go.GetComponent<Image>().color = new Color(.04f,.38f,.58f,.95f);
            var button = go.GetComponent<Button>(); button.onClick.AddListener(action);
            var labelText = MakeText(label+" Label", 25, TextAnchor.MiddleCenter, position, dimensions);
            labelText.text = label;
            labelText.transform.SetParent(go.transform, false);
            var labelRect = labelText.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero; labelRect.anchorMax = Vector2.one; labelRect.offsetMin = Vector2.zero; labelRect.offsetMax = Vector2.zero;
            return button;
        }

        private void Show(Screen screen)
        {
            current = screen;
            if (worldCamera != null)
            {
                bool showWorld = screen == Screen.Island || screen == Screen.Lobby || screen == Screen.Match;
                worldCamera.gameObject.SetActive(showWorld);
                if (screen == Screen.Island) { worldCamera.transform.position = new Vector3(0, 42, -68); worldCamera.transform.rotation = Quaternion.Euler(24, 0, 0); }
                if (screen == Screen.Lobby) { worldCamera.transform.position = new Vector3(0, 3.4f, -8.5f); worldCamera.transform.rotation = Quaternion.Euler(8, 0, 0); }
                if (screen == Screen.Match) { worldCamera.transform.position = new Vector3(0, 18, -28); worldCamera.transform.rotation = Quaternion.Euler(25, 0, 0); }
            }
            if (screen == Screen.Lobby) CreateLobbyPreview();
            primary.gameObject.SetActive(false);
            guest.gameObject.SetActive(false);
            status.text = "";
            switch (screen)
            {
                case Screen.Splash:
                    heading.text = gameTitle;
                    detail.text = "TACTICAL SURVIVAL • ISLAND OPERATIONS";
                    break;
                case Screen.Island:
                    heading.text = "THE ISLAND AWAITS";
                    detail.text = "A new battleground is loading";
                    break;
                case Screen.Login:
                    heading.text = gameTitle;
                    detail.text = "Choose how to enter the battlefield";
                    guest.gameObject.SetActive(true);
                    status.text = "Guest login is ready. Google sign-in appears only after Android OAuth setup.";
                    break;
                case Screen.Lobby:
                    heading.text = "OPERATIONS LOBBY";
                    detail.text = "Your operator is ready";
                    primary.gameObject.SetActive(true);
                    primary.GetComponentInChildren<Text>().text = "START MATCH";
                    primary.onClick.RemoveAllListeners();
                    primary.onClick.AddListener(() => Show(Screen.Match));
                    break;
                case Screen.Match:
                    heading.text = "MATCH TRAINING";
                    detail.text = "Gameplay systems are prototype-stage; online matchmaking is not enabled yet.";
                    primary.gameObject.SetActive(true);
                    primary.GetComponentInChildren<Text>().text = "RETURN TO LOBBY";
                    primary.onClick.RemoveAllListeners();
                    primary.onClick.AddListener(() => Show(Screen.Lobby));
                    break;
            }
        }

        private void CreateWorldCamera()
        {
            var go = new GameObject("BZX World Camera");
            worldCamera = go.AddComponent<Camera>();
            go.tag = "MainCamera";
            worldCamera.clearFlags = CameraClearFlags.Skybox;
            worldCamera.fieldOfView = 58f;
            go.transform.position = new Vector3(0, 42, -68);
            go.transform.rotation = Quaternion.Euler(24, 0, 0);
        }

        private void CreateLobbyPreview()
        {
            if (playerPreview != null) Destroy(playerPreview);
            playerPreview = new GameObject("Operator preview placeholder");
            playerPreview.transform.position = new Vector3(0, 1.2f, 0);
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Operator body placeholder";
            body.transform.SetParent(playerPreview.transform, false);
            body.transform.localScale = new Vector3(.7f, 1.2f, .45f);
            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Operator head placeholder";
            head.transform.SetParent(playerPreview.transform, false);
            head.transform.localPosition = new Vector3(0, 1.25f, 0);
            head.transform.localScale = Vector3.one * .48f;
            var material = new Material(Shader.Find("Standard"));
            material.color = new Color(.10f,.28f,.38f);
            body.GetComponent<Renderer>().sharedMaterial = material;
            head.GetComponent<Renderer>().sharedMaterial = material;
            playerPreview.AddComponent<BattleZone.Boot.LobbyPreviewRotator>();
        }

        private void StartGuestLogin()
        {
            status.text = "Connecting guest profile…";
            var client = GetComponent<GuestSessionClient>();
            if (client == null) client = gameObject.AddComponent<GuestSessionClient>();
            StartCoroutine(client.LoginAsGuest((ok, message) =>
            {
                status.text = message;
                if (ok) Show(Screen.Lobby);
            }));
        }
    }
}
