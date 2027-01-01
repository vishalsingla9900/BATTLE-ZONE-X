using System.Collections;
using UnityEngine;
using UnityEngine.UI;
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
            background.GetComponent<Image>().color = new Color(.025f,.045f,.075f,1f);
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
            labelText.transform.SetAsLastSibling();
            return button;
        }

        private void Show(Screen screen)
        {
            current = screen;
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
