#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public static class ChambaOleadasSetup
{
    const string WaveFolder = "Assets/3d/ScriptableObjects";

    [MenuItem("Chamba/Crear oleadas")]
    public static void Build()
    {
        GameObject normal = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/Enemigo.prefab");
        GameObject tanque = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/EnemigoGrande.prefab");
        GameObject rapido = BuildFastEnemy();
        TuneTank();

        WaveSO[] waves = {
            Wave(1, "Calentamiento", 1.5f, new[] { E(normal, 3) }),
            Wave(2, "Más gente", 1.5f, new[] { E(normal, 5) }),
            Wave(3, "Llegan los rápidos", 1.2f, new[] { E(normal, 3), E(rapido, 3) }),
            Wave(4, "El primer tanque", 1.2f, new[] { E(rapido, 4), E(tanque, 1) }),
            Wave(5, "Estampida", 1f, new[] { E(normal, 4), E(rapido, 4) }),
            Wave(6, "Doble tanque", 1f, new[] { E(normal, 3), E(rapido, 3), E(tanque, 2) }),
            Wave(7, "Oleada final", 0.8f, new[] { E(normal, 4), E(rapido, 4), E(tanque, 3) })
        };

        GameObject hudPrefab = BuildHudPrefab();
        var scene = EditorSceneManager.GetActiveScene();

        GameObject oldHud = GameObject.Find("HUDOleadas");
        if (oldHud != null) { Object.DestroyImmediate(oldHud); }
        GameObject hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, scene);
        hud.name = "HUDOleadas";

        GameObject oldManager = GameObject.Find("ManagerOleadas");
        if (oldManager != null) { Object.DestroyImmediate(oldManager); }
        GameObject manager = new GameObject("ManagerOleadas");
        WaveManager waveManager = manager.AddComponent<WaveManager>();

        List<Transform> positions = new List<Transform>();
        GameObject daySpawner = GameObject.Find("DaySpawner");
        if (daySpawner != null)
        {
            foreach (Transform child in daySpawner.transform) { positions.Add(child); }
        }

        SerializedObject so = new SerializedObject(waveManager);
        SerializedProperty wavesProp = so.FindProperty("waves");
        wavesProp.arraySize = waves.Length;
        for (int i = 0; i < waves.Length; i++) { wavesProp.GetArrayElementAtIndex(i).objectReferenceValue = waves[i]; }
        SerializedProperty posProp = so.FindProperty("spawnPositions");
        posProp.arraySize = positions.Count;
        for (int i = 0; i < positions.Count; i++) { posProp.GetArrayElementAtIndex(i).objectReferenceValue = positions[i]; }
        so.FindProperty("waveText").objectReferenceValue = hud.transform.Find("TextoOleada").GetComponent<Text>();
        so.FindProperty("endPanel").objectReferenceValue = hud.transform.Find("PanelFin").gameObject;
        so.ApplyModifiedPropertiesWithoutUndo();

        GameObject dayNight = GameObject.Find("DayNightManager");
        if (dayNight != null) { dayNight.SetActive(true); }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = manager;
        Debug.Log("Chamba: oleadas listas");
    }

    static WaveEntry E(GameObject prefab, int amount)
    {
        return new WaveEntry { enemyPrefab = prefab, amount = amount };
    }

    static WaveSO Wave(int number, string name, float spawnTime, WaveEntry[] entries)
    {
        string path = WaveFolder + "/Oleada" + number + ".asset";
        WaveSO existing = AssetDatabase.LoadAssetAtPath<WaveSO>(path);
        if (existing != null) { return existing; }

        WaveSO wave = ScriptableObject.CreateInstance<WaveSO>();
        wave.waveName = name;
        wave.timeBetweenSpawns = spawnTime;
        wave.chaseForever = true;
        wave.enemies = new List<WaveEntry>(entries);
        AssetDatabase.CreateAsset(wave, path);
        return wave;
    }

    static void SetEnemyStats(GameObject root, float health, float damage, float chase, float patrol, float dash, float attackTime)
    {
        Enemigo enemigo = root.GetComponent<Enemigo>();
        SerializedObject so = new SerializedObject(enemigo);
        so.FindProperty("health").floatValue = health;
        so.FindProperty("attackDamage").floatValue = damage;
        so.FindProperty("chaseSpeed").floatValue = chase;
        so.FindProperty("patrolSpeed").floatValue = patrol;
        so.FindProperty("dashSpeed").floatValue = dash;
        so.FindProperty("timeBetweenAttacks").floatValue = attackTime;
        so.ApplyModifiedPropertiesWithoutUndo();

        NavMeshAgent agent = root.GetComponent<NavMeshAgent>();
        if (agent != null) { agent.speed = chase; }
    }

    static GameObject BuildFastEnemy()
    {
        string path = "Assets/prefab/EnemigoRapido.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) { return existing; }

        AssetDatabase.CopyAsset("Assets/prefab/Enemigo.prefab", path);
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        root.name = "EnemigoRapido";
        root.transform.localScale = Vector3.one * 0.75f;
        SetEnemyStats(root, 50f, 4f, 6f, 3f, 16f, 0.7f);

        string matPath = "Assets/3d/EnemigoRapido.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) { s = Shader.Find("Standard"); }
            mat = new Material(s);
            Color c = new Color(1f, 0.75f, 0.1f);
            if (mat.HasProperty("_BaseColor")) { mat.SetColor("_BaseColor", c); }
            mat.color = c;
            AssetDatabase.CreateAsset(mat, matPath);
        }
        Renderer r = root.GetComponent<Renderer>();
        if (r != null) { r.sharedMaterial = mat; }

        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    static void TuneTank()
    {
        string path = "Assets/prefab/EnemigoGrande.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        Enemigo enemigo = root.GetComponent<Enemigo>();
        if (enemigo != null)
        {
            SerializedObject so = new SerializedObject(enemigo);
            so.FindProperty("chaseSpeed").floatValue = 2.5f;
            so.FindProperty("dashSpeed").floatValue = 9f;
            so.ApplyModifiedPropertiesWithoutUndo();
            NavMeshAgent agent = root.GetComponent<NavMeshAgent>();
            if (agent != null) { agent.speed = 2.5f; }
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        PrefabUtility.UnloadPrefabContents(root);
    }

    static GameObject BuildHudPrefab()
    {
        string path = "Assets/prefab/HUDOleadas.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) { return existing; }

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject root = new GameObject("HUDOleadas", typeof(RectTransform));
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;
        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        root.AddComponent<GraphicRaycaster>();

        Text waveText = NewText("TextoOleada", root.transform, font, "Oleada 1 / 7", 48);
        waveText.fontStyle = FontStyle.Bold;
        RectTransform wt = waveText.rectTransform;
        wt.anchorMin = new Vector2(0f, 1f);
        wt.anchorMax = new Vector2(1f, 1f);
        wt.pivot = new Vector2(0.5f, 1f);
        wt.anchoredPosition = new Vector2(0f, -30f);
        wt.sizeDelta = new Vector2(0f, 70f);
        Outline outline = waveText.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.8f);
        outline.effectDistance = new Vector2(2f, -2f);

        GameObject panel = new GameObject("PanelFin", typeof(RectTransform));
        panel.transform.SetParent(root.transform, false);
        RectTransform pr = panel.GetComponent<RectTransform>();
        pr.anchorMin = Vector2.zero;
        pr.anchorMax = Vector2.one;
        pr.offsetMin = Vector2.zero;
        pr.offsetMax = Vector2.zero;
        panel.AddComponent<Image>().color = new Color(0.05f, 0.04f, 0.07f, 0.85f);

        Text endText = NewText("TextoFin", panel.transform, font, "¡Sobreviviste las 7 oleadas!\nFin de la demo técnica", 64);
        endText.fontStyle = FontStyle.Bold;
        RectTransform et = endText.rectTransform;
        et.anchorMin = Vector2.zero;
        et.anchorMax = Vector2.one;
        et.offsetMin = Vector2.zero;
        et.offsetMax = Vector2.zero;

        panel.SetActive(false);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }

    static Text NewText(string name, Transform parent, Font font, string content, int size)
    {
        GameObject g = new GameObject(name, typeof(RectTransform));
        g.transform.SetParent(parent, false);
        Text t = g.AddComponent<Text>();
        t.font = font;
        t.text = content;
        t.fontSize = size;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.raycastTarget = false;
        return t;
    }
}
#endif
