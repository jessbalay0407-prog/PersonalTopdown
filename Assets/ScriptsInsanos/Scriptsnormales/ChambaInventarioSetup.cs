#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class ChambaInventarioSetup
{
    [MenuItem("Chamba/Crear menu de inventario")]
    public static void Build()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject slotPrefab = BuildSlotPrefab(font);
        GameObject menuPrefab = BuildMenuPrefab(font, slotPrefab);
        GameObject pickupPrefab = BuildPickupPrefab();

        var scene = EditorSceneManager.GetActiveScene();

        GameObject oldMenu = GameObject.Find("MenuInventario");
        if (oldMenu != null) { Object.DestroyImmediate(oldMenu); }
        GameObject menu = (GameObject)PrefabUtility.InstantiatePrefab(menuPrefab, scene);
        menu.name = "MenuInventario";

        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        GameObject oldItems = GameObject.Find("ObjetosInventario");
        if (oldItems != null) { Object.DestroyImmediate(oldItems); }
        GameObject itemsRoot = new GameObject("ObjetosInventario");

        string[] itemPaths = {
            "Assets/3d/ScriptableObjects/Espada.asset", "Assets/3d/ScriptableObjects/Hacha.asset",
            "Assets/3d/ScriptableObjects/Casco.asset", "Assets/3d/ScriptableObjects/Armadura.asset"
        };
        Vector3[] spots = {
            new Vector3(-2f, 1f, -5f), new Vector3(1f, 1f, -6.5f),
            new Vector3(4f, 1f, -5f), new Vector3(-3f, 1f, 1f)
        };

        for (int i = 0; i < itemPaths.Length; i++)
        {
            ItemSO item = AssetDatabase.LoadAssetAtPath<ItemSO>(itemPaths[i]);
            if (item == null) { continue; }

            GameObject p = (GameObject)PrefabUtility.InstantiatePrefab(pickupPrefab, itemsRoot.transform);
            p.name = "Objeto " + item.itemName;
            p.transform.position = spots[i];

            SerializedObject so = new SerializedObject(p.GetComponent<ItemPickup>());
            so.FindProperty("item").objectReferenceValue = item;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = menu;
        Debug.Log("Chamba: menu de inventario listo");
    }

    static RectTransform NewUI(string name, Transform parent)
    {
        GameObject g = new GameObject(name, typeof(RectTransform));
        if (parent != null) { g.transform.SetParent(parent, false); }
        return g.GetComponent<RectTransform>();
    }

    static Text NewText(string name, Transform parent, Font font, string content, int size, TextAnchor anchor)
    {
        RectTransform rt = NewUI(name, parent);
        Text t = rt.gameObject.AddComponent<Text>();
        t.font = font;
        t.text = content;
        t.fontSize = size;
        t.alignment = anchor;
        t.color = Color.white;
        return t;
    }

    static void Stretch(RectTransform rt, float left, float right, float top, float bottom)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
    }

    static GameObject BuildSlotPrefab(Font font)
    {
        string path = "Assets/prefab/SlotInventario.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) { return existing; }

        RectTransform root = NewUI("SlotInventario", null);
        root.sizeDelta = new Vector2(500f, 48f);
        Image bg = root.gameObject.AddComponent<Image>();
        LayoutElement le = root.gameObject.AddComponent<LayoutElement>();
        le.preferredHeight = 48f;

        Text label = NewText("Texto", root, font, "Objeto", 22, TextAnchor.MiddleLeft);
        Stretch(label.rectTransform, 16f, 16f, 0f, 0f);
        label.raycastTarget = false;

        InventorySlot slot = root.gameObject.AddComponent<InventorySlot>();
        SerializedObject so = new SerializedObject(slot);
        so.FindProperty("label").objectReferenceValue = label;
        so.FindProperty("background").objectReferenceValue = bg;
        so.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root.gameObject, path);
        Object.DestroyImmediate(root.gameObject);
        return prefab;
    }

    static GameObject BuildMenuPrefab(Font font, GameObject slotPrefab)
    {
        string path = "Assets/prefab/MenuInventario.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) { return existing; }

        GameObject root = new GameObject("MenuInventario", typeof(RectTransform));
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        root.AddComponent<GraphicRaycaster>();

        RectTransform panel = NewUI("Panel", root.transform);
        panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0.5f);
        panel.sizeDelta = new Vector2(620f, 720f);
        panel.gameObject.AddComponent<Image>().color = new Color(0.08f, 0.07f, 0.1f, 0.88f);

        Text title = NewText("Titulo", panel, font, "INVENTARIO", 40, TextAnchor.MiddleCenter);
        title.fontStyle = FontStyle.Bold;
        title.rectTransform.anchorMin = new Vector2(0f, 1f);
        title.rectTransform.anchorMax = new Vector2(1f, 1f);
        title.rectTransform.pivot = new Vector2(0.5f, 1f);
        title.rectTransform.anchoredPosition = new Vector2(0f, -20f);
        title.rectTransform.sizeDelta = new Vector2(0f, 60f);

        Text help = NewText("Ayuda", panel, font, "I: abrir / cerrar      Click derecho: equipar", 20, TextAnchor.MiddleCenter);
        help.color = new Color(0.85f, 0.85f, 0.85f);
        help.rectTransform.anchorMin = new Vector2(0f, 0f);
        help.rectTransform.anchorMax = new Vector2(1f, 0f);
        help.rectTransform.pivot = new Vector2(0.5f, 0f);
        help.rectTransform.anchoredPosition = new Vector2(0f, 16f);
        help.rectTransform.sizeDelta = new Vector2(0f, 40f);

        RectTransform list = NewUI("Lista", panel);
        Stretch(list, 30f, 30f, 100f, 70f);
        VerticalLayoutGroup layout = list.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 8f;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        InventoryUI ui = root.AddComponent<InventoryUI>();
        SerializedObject so = new SerializedObject(ui);
        so.FindProperty("panel").objectReferenceValue = panel.gameObject;
        so.FindProperty("slotContainer").objectReferenceValue = list;
        so.FindProperty("slotPrefab").objectReferenceValue = slotPrefab.GetComponent<InventorySlot>();
        so.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }

    static GameObject BuildPickupPrefab()
    {
        string path = "Assets/prefab/ObjetoPickUp.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) { return existing; }

        string matPath = "Assets/3d/ObjetoBrillo.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) { s = Shader.Find("Standard"); }
            mat = new Material(s);
            Color c = new Color(1f, 0.78f, 0.25f);
            if (mat.HasProperty("_BaseColor")) { mat.SetColor("_BaseColor", c); }
            if (mat.HasProperty("_EmissionColor")) { mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", c * 0.6f); }
            mat.color = c;
            AssetDatabase.CreateAsset(mat, matPath);
        }

        GameObject root = new GameObject("ObjetoPickUp");
        SphereCollider col = root.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 0.9f;
        root.AddComponent<ItemPickup>();

        GameObject gem = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gem.name = "Visual";
        Object.DestroyImmediate(gem.GetComponent<Collider>());
        gem.transform.SetParent(root.transform);
        gem.transform.localPosition = Vector3.zero;
        gem.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
        gem.transform.localScale = Vector3.one * 0.45f;
        gem.GetComponent<Renderer>().sharedMaterial = mat;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }
}
#endif
