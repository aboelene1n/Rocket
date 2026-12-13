using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Pause menu that builds its own UI, so it works in every level without manual setup.
// Press Escape (or Start on a gamepad) to pause / resume.
// It is created automatically in scenes that contain a flight mission.
public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    FlightMission mission;

    static readonly Color OverlayColor = new Color(0.03f, 0.04f, 0.11f, 0.75f);
    static readonly Color PanelColor   = new Color(1f, 1f, 1f, 0.08f);
    static readonly Color Accent       = new Color(0.435f, 0.827f, 1f);      // #6FD3FF
    static readonly Color AccentDark   = new Color(0.227f, 0.561f, 0.8f);    // #3A8FCC
    static readonly Color DarkText     = new Color(0.043f, 0.055f, 0.11f);   // #0B0E1C

    GameObject menuRoot;
    GameObject firstButton;

    // ---------- automatic creation in every level ----------

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded += (scene, mode) => CreateIfNeeded(scene);
        CreateIfNeeded(SceneManager.GetActiveScene());
    }

    static void CreateIfNeeded(Scene scene)
    {
        // Always unpause when any scene loads (e.g. after "Restart" or "Level One").
        SetPaused(false);

        if (FindAnyObjectByType<FlightMission>() == null) return;
        if (FindAnyObjectByType<PauseMenu>() != null) return;

        new GameObject("PauseMenu").AddComponent<PauseMenu>();
    }

    // ---------- input ----------

    void Awake()
    {
        mission = FindAnyObjectByType<FlightMission>();
        EnsureEventSystem();
        BuildUI();
        menuRoot.SetActive(false);
    }

    void Update()
    {
        bool escape = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool start  = Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;

        if ((escape || start) && !mission.IsComplete)
        {
            if (IsPaused) Resume();
            else Pause();
        }
    }

    // ---------- button actions ----------

    public void Pause()
    {
        if (mission.IsComplete) return;
        SetPaused(true);
        menuRoot.SetActive(true);
        EventSystem.current.SetSelectedGameObject(firstButton);   // keyboard / gamepad navigation
    }

    public void Resume()
    {
        SetPaused(false);
        menuRoot.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void Restart()
    {
        SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToFirstLevel()
    {
        SetPaused(false);
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    static void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;   // stops physics, Invoke() and particles
        AudioListener.pause = paused;        // stops the engine sound
    }

    // ---------- UI building ----------

    void EnsureEventSystem()
    {
        if (EventSystem.current != null) return;

        var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        es.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        es.transform.SetParent(transform);
    }

    void BuildUI()
    {
        // Canvas
        var canvasGO = new GameObject("PauseCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(transform);
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;   // draw above everything
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Dark full-screen overlay (also blocks clicks on the game behind it)
        menuRoot = CreateImage("Overlay", canvasGO.transform, OverlayColor);
        Stretch(menuRoot.GetComponent<RectTransform>());

        // Centered glass panel
        var panel = CreateImage("Panel", menuRoot.transform, PanelColor);
        var panelRT = panel.GetComponent<RectTransform>();
        panelRT.sizeDelta = new Vector2(560, 640);
        var layout = panel.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = 28;
        layout.padding = new RectOffset(40, 40, 40, 40);
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        // Title
        var title = CreateText("Title", panel.transform, "PAUSED", 90, Color.white);
        title.GetComponent<RectTransform>().sizeDelta = new Vector2(480, 130);

        // Buttons
        firstButton = CreateButton(panel.transform, "RESUME", Resume, primary: true);
        CreateButton(panel.transform, "RESTART", Restart, primary: false);
        CreateButton(panel.transform, "LEVEL ONE", GoToFirstLevel, primary: false);
        CreateButton(panel.transform, "QUIT GAME", QuitGame, primary: false);
    }

    GameObject CreateButton(Transform parent, string label, UnityEngine.Events.UnityAction onClick, bool primary)
    {
        var go = CreateImage(label + " Button", parent, Color.white);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(380, 80);
        var image = go.GetComponent<Image>();
        image.color = primary ? Accent : new Color(1f, 1f, 1f, 0.12f);

        var button = go.AddComponent<Button>();
        var colors = button.colors;
        colors.normalColor      = Color.white;
        colors.highlightedColor = primary ? new Color(0.85f, 0.95f, 1f) : Accent;
        colors.selectedColor    = colors.highlightedColor;
        colors.pressedColor     = AccentDark;
        colors.fadeDuration     = 0.15f;
        button.colors = colors;
        button.onClick.AddListener(onClick);

        go.AddComponent<ButtonHoverEffect>();

        var text = CreateText("Text", go.transform, label, 38, primary ? DarkText : Color.white);
        Stretch(text.GetComponent<RectTransform>());
        text.raycastTarget = false;

        return go;
    }

    static GameObject CreateImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        return go;
    }

    static Text CreateText(string name, Transform parent, string content, float size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<Text>();
        tmp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tmp.text = content;
        tmp.fontSize = Mathf.RoundToInt(size);
        tmp.fontStyle = FontStyle.Bold;
        tmp.alignment = TextAnchor.MiddleCenter;
        tmp.color = color;
        return tmp;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
