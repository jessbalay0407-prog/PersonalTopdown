#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ChambaBuildSetup
{
    const string SceneFolder = "Assets/Scenes";
    const string TextureFolder = "Assets/3d/Texturas";

    [MenuItem("Chamba/Crear escenas y texturas del build")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) { return; }

        string current = SceneManager.GetActiveScene().path;

        SetupTexture(TextureFolder + "/CursorChamba.png", TextureImporterType.Cursor);
        SetupTexture(TextureFolder + "/IconoChamba.png", TextureImporterType.Default);

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SceneFolder + "/MenuPrincipal.unity") == null)
        {
            BuildMenuScene();
        }

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SceneFolder + "/Creditos.unity") == null)
        {
            BuildCreditsScene();
        }

        if (!string.IsNullOrEmpty(current))
        {
            EditorSceneManager.OpenScene(current);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Escenas del build listas: MenuPrincipal, SampleScene, Creditos");
    }

    [MenuItem("Chamba/Agregar escenas al perfil de build activo")]
    public static void AddScenesToProfile()
    {
        BuildProfile profile = BuildProfile.GetActiveBuildProfile();
        if (profile == null)
        {
            Debug.LogWarning("No hay un perfil de build activo");
            return;
        }

        profile.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(SceneFolder + "/MenuPrincipal.unity", true),
            new EditorBuildSettingsScene(SceneFolder + "/SampleScene.unity", true),
            new EditorBuildSettingsScene(SceneFolder + "/Creditos.unity", true)
        };

        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
        Debug.Log("Escenas agregadas al perfil " + profile.name);
    }

    [MenuItem("Chamba/Hacer build con el perfil activo")]
    public static void MakeBuild()
    {
        BuildProfile profile = BuildProfile.GetActiveBuildProfile();
        if (profile == null)
        {
            Debug.LogWarning("No hay un perfil de build activo");
            return;
        }

        BuildPlayerWithProfileOptions options = new BuildPlayerWithProfileOptions();
        options.buildProfile = profile;
        options.locationPathName = "Build/Siete Noches en el Bosque.exe";
        options.options = BuildOptions.None;

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("Resultado del build: " + report.summary.result + " en " + report.summary.outputPath);
    }

    static void SetupTexture(string path, TextureImporterType type)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) { return; }

        importer.textureType = type;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.isReadable = true;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.SaveAndReimport();
    }

    static void BuildMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        MenuPrincipal menu = BaseScene(out Transform canvas, out Font font);

        NewText("Titulo", canvas, font, "Siete Noches en el Bosque", 64, new Vector2(0f, 220f), new Vector2(1200f, 120f));
        NewText("Subtitulo", canvas, font, "Demo técnica - Proyecto final", 28, new Vector2(0f, 140f), new Vector2(1000f, 60f));

        NewButton("BotonJugar", canvas, font, "Jugar", new Vector2(0f, 20f), menu.Jugar);
        NewButton("BotonCreditos", canvas, font, "Créditos", new Vector2(0f, -80f), menu.Creditos);
        NewButton("BotonSalir", canvas, font, "Salir", new Vector2(0f, -180f), menu.Salir);

        EditorSceneManager.SaveScene(scene, SceneFolder + "/MenuPrincipal.unity");
    }

    static void BuildCreditsScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        MenuPrincipal menu = BaseScene(out Transform canvas, out Font font);

        NewText("Titulo", canvas, font, "Créditos", 64, new Vector2(0f, 230f), new Vector2(1000f, 120f));
        NewText("Texto", canvas, font,
            "Diseño, programación y nivel\nJessica Badillo\n\nProyecto final de Programación\nSesiones prácticas SP01 a SP10\n\nHecho en Unity",
            30, new Vector2(0f, 20f), new Vector2(1000f, 320f));

        NewButton("BotonVolver", canvas, font, "Volver al menú", new Vector2(0f, -230f), menu.VolverAlMenu);

        EditorSceneManager.SaveScene(scene, SceneFolder + "/Creditos.unity");
    }

    static MenuPrincipal BaseScene(out Transform canvasTransform, out Font font)
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.14f, 0.16f, 0.32f);
        cameraObject.AddComponent<AudioListener>();

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();

        GameObject manager = new GameObject("MenuManager");
        MenuPrincipal menu = manager.AddComponent<MenuPrincipal>();

        GameObject canvasObject = new GameObject("Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        canvasTransform = canvasObject.transform;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return menu;
    }

    static Text NewText(string name, Transform parent, Font font, string content, int size, Vector2 position, Vector2 boxSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = boxSize;

        Text text = go.AddComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(0.98f, 0.93f, 0.78f);
        text.raycastTarget = false;
        return text;
    }

    static void NewButton(string name, Transform parent, Font font, string label, Vector2 position, UnityAction action)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(360f, 80f);

        Image image = go.AddComponent<Image>();
        image.color = new Color(0.38f, 0.67f, 0.33f);

        Button button = go.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(0.85f, 0.95f, 0.8f);
        colors.pressedColor = new Color(0.6f, 0.75f, 0.55f);
        button.colors = colors;
        UnityEventTools.AddPersistentListener(button.onClick, action);

        Text text = NewText("Texto", go.transform, font, label, 36, Vector2.zero, rect.sizeDelta);
        text.color = new Color(0.08f, 0.06f, 0.11f);
    }
}
#endif
