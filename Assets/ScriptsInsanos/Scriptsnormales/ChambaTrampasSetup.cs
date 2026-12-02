#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

public static class ChambaTrampasSetup
{
    const string Folder = "Assets/3d/Chamba";
    static System.Random rng;
    static GameObject arbolPrefab;
    static GameObject[] variantes;
    static Vector3[] trapSpots = { new Vector3(0f, 0f, 10f), new Vector3(8f, 0f, 21f), new Vector3(9.2f, 0f, 29f) };

    static Material tronco, hojas1, hojas2, hojas3, roca, camino, trampaMat, puasMat, posMat, troncoCorte;

    [MenuItem("Chamba/Armar nivel de trampas")]
    public static void Build()
    {
        rng = new System.Random(7);
        arbolPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/Arbol.prefab");
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/3d", "Chamba");

        tronco      = GetMat("Tronco",        new Color(0.40f, 0.26f, 0.15f));
        troncoCorte = GetMat("TroncoCorte",   new Color(0.78f, 0.60f, 0.38f));
        hojas1      = GetMat("Hojas1",        new Color(0.18f, 0.45f, 0.20f));
        hojas2      = GetMat("Hojas2",        new Color(0.13f, 0.36f, 0.17f));
        hojas3      = GetMat("Hojas3",        new Color(0.30f, 0.55f, 0.22f));
        roca        = GetMat("Roca",          new Color(0.52f, 0.52f, 0.50f));
        camino      = GetMat("Camino",        new Color(0.55f, 0.42f, 0.27f));
        trampaMat   = GetMat("Trampa",        new Color(0.45f, 0.30f, 0.18f));
        puasMat     = GetMat("Puas",          new Color(0.80f, 0.80f, 0.85f));
        posMat      = GetMat("PosicionTrampa",new Color(1f, 0.82f, 0.15f));

        GameObject trapPrefab = BuildTrapPrefab();
        variantes = new GameObject[] {
            TreePrefab("ArbolRedondo"), TreePrefab("ArbolAlto"), TreePrefab("Arbusto")
        };

        GameObject old = GameObject.Find("NivelChamba");
        if (old != null) Object.DestroyImmediate(old);
        GameObject root = new GameObject("NivelChamba");

        GameObject suelo = Child(root, "Sendero (visual)");
        Patch(suelo, "Campamento (tierra)", new Vector3(2f, 0f, 1f), 9f);
        Ground(suelo, "Sendero 1",            new Vector3(0f, 0f, 14f),    new Vector3(3.5f, 1f, 18f));
        Ground(suelo, "Curva",                new Vector3(5f, 0f, 21f),    new Vector3(13.5f, 1f, 3.5f));
        Ground(suelo, "Sendero 2",            new Vector3(10f, 0f, 28f),   new Vector3(3.5f, 1f, 14f));
        Patch(suelo, "Claro de los enemigos (tierra)", new Vector3(5f, 0f, 41.5f), 11f);

        GameObject bosque = Child(root, "Bosque (colliders)");
        TreeWall(bosque, new Vector2(-11, -11), new Vector2(11, -11));
        TreeWall(bosque, new Vector2(-11, -11), new Vector2(-11, 8));
        TreeWall(bosque, new Vector2(11, -11),  new Vector2(11, 8));
        TreeWall(bosque, new Vector2(-11, 8),   new Vector2(-3, 8));
        TreeWall(bosque, new Vector2(3, 8),     new Vector2(11, 8));
        TreeWall(bosque, new Vector2(-3, 8),    new Vector2(-3, 24));
        TreeWall(bosque, new Vector2(3, 8),     new Vector2(3, 18));
        TreeWall(bosque, new Vector2(3, 18),    new Vector2(13, 18));
        TreeWall(bosque, new Vector2(-3, 24),   new Vector2(7, 24));
        TreeWall(bosque, new Vector2(13, 18),   new Vector2(13, 34));
        TreeWall(bosque, new Vector2(7, 24),    new Vector2(7, 34));
        TreeWall(bosque, new Vector2(-6, 34),   new Vector2(7, 34));
        TreeWall(bosque, new Vector2(13, 34),   new Vector2(16, 34));
        TreeWall(bosque, new Vector2(-6, 34),   new Vector2(-6, 48));
        TreeWall(bosque, new Vector2(16, 34),   new Vector2(16, 48));
        TreeWall(bosque, new Vector2(-6, 48),   new Vector2(16, 48));

        GameObject relleno = Child(root, "Bosque de relleno (visual)");
        Rect[] areas = {
            new Rect(-11, -11, 22, 19), new Rect(-3, 8, 6, 16), new Rect(-3, 18, 16, 6),
            new Rect(7, 24, 6, 10), new Rect(-6, 34, 22, 14)
        };
        Vector2[] tusArboles = { new Vector2(17.6f, 12f), new Vector2(-24.2f, 12.3f), new Vector2(-19f, 13f),
                                 new Vector2(19.4f, 16.2f), new Vector2(20.4f, 11.5f), new Vector2(-22.2f, 13.7f) };
        for (float x = -24f; x <= 28f; x += 3.2f)
        for (float z = -20f; z <= 58f; z += 3.2f)
        {
            Vector2 p = new Vector2(x + R(-1f, 1f), z + R(-1f, 1f));
            bool skip = false;
            foreach (Rect a in areas)
            {
                Rect big = new Rect(a.x - 1.8f, a.y - 1.8f, a.width + 3.6f, a.height + 3.6f);
                if (big.Contains(p)) { skip = true; break; }
            }
            foreach (Vector2 ta in tusArboles) if (Vector2.Distance(ta, p) < 3f) skip = true;
            if (!skip) Tree(relleno, new Vector3(p.x, 0f, p.y));
        }

        GameObject talables = Child(root, "Arboles talables (tuyos)");
        Vector3[] talableSpots = {
            new Vector3(-8f, 0f, -8f), new Vector3(8.5f, 0f, -8.5f), new Vector3(-8.5f, 0f, 0.5f),
            new Vector3(8.5f, 0f, 4.5f), new Vector3(-3f, 0f, 45f), new Vector3(13.5f, 0f, 38f)
        };
        if (arbolPrefab != null)
        {
            foreach (Vector3 s in talableSpots)
            {
                float k = R(0.9f, 1.2f);
                GameObject a = (GameObject)PrefabUtility.InstantiatePrefab(arbolPrefab, talables.transform);
                a.transform.position = new Vector3(s.x, k, s.z);
                a.transform.rotation = Quaternion.Euler(0f, R(0f, 360f), 0f);
                a.transform.localScale = Vector3.Scale(arbolPrefab.transform.localScale, Vector3.one * k);
            }
        }

        GameObject obst = Child(root, "Obstaculos (colliders)");
        Rocks(obst, "Rocas 1", new Vector3(-1.9f, 0f, 10.2f));
        Rocks(obst, "Rocas 2", new Vector3(2.1f, 0f, 9.6f));
        Log(obst,   "Tronco caido 1", new Vector3(5f, 0f, 22.6f), 0f, 3f);
        Log(obst,   "Tronco caido 2", new Vector3(11.4f, 0f, 29f), 90f, 3.2f);

        GameObject posiciones = Child(root, "Posiciones de trampas");
        TrapPos(posiciones, "Posicion de trampa 1", new Vector3(0f, 0f, 10f), trapPrefab);
        TrapPos(posiciones, "Posicion de trampa 2", new Vector3(8f, 0f, 21f),   trapPrefab);
        TrapPos(posiciones, "Posicion de trampa 3", new Vector3(9.2f, 0f, 29f),  trapPrefab);

        GameObject materiales = Child(root, "Materiales");
        Wood(materiales, "Leña 1", new Vector3(-6f, 0f, -4f));
        Wood(materiales, "Leña 2", new Vector3(6f, 0f, -5f));
        Wood(materiales, "Leña 3", new Vector3(-5f, 0f, 4f));

        Campfire(root, new Vector3(3f, 0f, 2f));

        GameObject enemigo = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/Enemigo.prefab");
        if (enemigo != null)
        {
            GameObject e = (GameObject)PrefabUtility.InstantiatePrefab(enemigo, root.transform);
            e.name = "Enemigo de prueba";
            e.transform.position = new Vector3(-1.5f, 1f, 16.5f);
        }

        Vector3[] spawnSpots = {
            new Vector3(-2f, 0f, 42f), new Vector3(4f, 0f, 45f), new Vector3(11f, 0f, 42f),
            new Vector3(1f, 0f, 38f),  new Vector3(13f, 0f, 45f)
        };
        MoveSpawnPoints("DaySpawner", spawnSpots);
        MoveSpawnPoints("NightSpawner", spawnSpots);

        PlayerController pc = Object.FindFirstObjectByType<PlayerController>();
        if (pc != null && pc.GetComponent<PlayerHealth>() == null) pc.gameObject.AddComponent<PlayerHealth>();

        EditorSceneManager.MarkSceneDirty(root.scene);
        EditorSceneManager.SaveScene(root.scene);
        Selection.activeGameObject = root;
        Debug.Log("Chamba: nivel de bosque armado");
    }

    static float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);

    static GameObject Child(GameObject parent, string name)
    {
        GameObject g = new GameObject(name);
        g.transform.SetParent(parent.transform);
        return g;
    }

    static GameObject Prim(PrimitiveType t, GameObject parent, string name, Vector3 pos, Vector3 scale, Material m, bool keepCollider = false)
    {
        GameObject g = GameObject.CreatePrimitive(t);
        g.name = name;
        if (!keepCollider) Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(parent.transform);
        g.transform.position = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = m;
        return g;
    }

    static void Blocker(GameObject g, Vector3 center, Vector3 size)
    {
        BoxCollider c = g.AddComponent<BoxCollider>();
        c.center = center; c.size = size;
        NavMeshObstacle o = g.AddComponent<NavMeshObstacle>();
        o.shape = NavMeshObstacleShape.Box;
        o.center = center; o.size = size;
        o.carving = true;
    }

    static Material GetMat(string name, Color c)
    {
        string path = Folder + "/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            m = new Material(s);
            AssetDatabase.CreateAsset(m, path);
        }
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.1f);
        m.color = c;
        EditorUtility.SetDirty(m);
        return m;
    }

    static void Ground(GameObject parent, string name, Vector3 center, Vector3 size)
    {
        Prim(PrimitiveType.Cube, parent, name, center + Vector3.up * 0.01f, new Vector3(size.x, 0.02f, size.z), camino);
    }

    static void Patch(GameObject parent, string name, Vector3 center, float diameter)
    {
        Prim(PrimitiveType.Cylinder, parent, name, center + Vector3.up * 0.01f, new Vector3(diameter, 0.01f, diameter), camino);
    }

    static void TreeWall(GameObject parent, Vector2 a, Vector2 b)
    {
        Vector3 A = new Vector3(a.x, 0, a.y), B = new Vector3(b.x, 0, b.y);
        float len = Vector3.Distance(A, B);
        GameObject wall = Child(parent, "Muro de arboles");
        wall.transform.position = (A + B) / 2f;
        wall.transform.rotation = Quaternion.LookRotation((B - A).normalized);
        Blocker(wall, new Vector3(0, 1.5f, 0), new Vector3(1.4f, 3f, len + 1f));

        int n = Mathf.Max(2, Mathf.RoundToInt(len / 1.7f) + 1);
        for (int i = 0; i < n; i++)
        {
            Vector3 p = Vector3.Lerp(A, B, i / (float)(n - 1)) + new Vector3(R(-0.3f, 0.3f), 0, R(-0.3f, 0.3f));
            Tree(wall, p, 0.75f, false);
        }
    }

    static void Tree(GameObject parent, Vector3 p, float size = 1f, bool permitirTuyo = true)
    {
        bool nearTrap = false;
        foreach (Vector3 ts in trapSpots) if (Vector3.Distance(new Vector3(p.x, 0, p.z), ts) < 4f) nearTrap = true;

        if (permitirTuyo && arbolPrefab != null && !nearTrap && rng.NextDouble() < 0.35)
        {
            float k = R(0.8f, 1.5f) * size;
            GameObject a = (GameObject)PrefabUtility.InstantiatePrefab(arbolPrefab, parent.transform);
            a.transform.position = new Vector3(p.x, k, p.z);
            a.transform.rotation = Quaternion.Euler(0f, R(0f, 360f), 0f);
            a.transform.localScale = Vector3.Scale(arbolPrefab.transform.localScale, Vector3.one * k);
            return;
        }

        GameObject prefab = variantes[rng.Next(variantes.Length)];
        GameObject v = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent.transform);
        v.transform.position = p;
        v.transform.rotation = Quaternion.Euler(0f, R(0f, 360f), 0f);
        v.transform.localScale = Vector3.one * R(0.8f, 1.3f) * size;
    }

    static GameObject TreePrefab(string name)
    {
        string path = "Assets/prefab/" + name + ".prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;

        GameObject t = new GameObject(name);
        Vector3 o = Vector3.zero;
        if (name == "ArbolRedondo")
        {
            Prim(PrimitiveType.Cylinder, t, "Tronco", o + Vector3.up * 1f,   new Vector3(0.45f, 1f, 0.45f), tronco);
            Prim(PrimitiveType.Sphere,   t, "Copa",   o + Vector3.up * 2.6f, new Vector3(2.3f, 2.0f, 2.3f), hojas1);
            Prim(PrimitiveType.Sphere,   t, "Copa arriba", o + new Vector3(0.2f, 3.5f, -0.1f), Vector3.one * 1.4f, hojas3);
        }
        else if (name == "ArbolAlto")
        {
            Prim(PrimitiveType.Cylinder, t, "Tronco", o + Vector3.up * 1.3f, new Vector3(0.35f, 1.3f, 0.35f), tronco);
            Prim(PrimitiveType.Sphere,   t, "Copa abajo",  o + Vector3.up * 2.4f, new Vector3(1.9f, 1.3f, 1.9f), hojas2);
            Prim(PrimitiveType.Sphere,   t, "Copa medio",  o + Vector3.up * 3.3f, new Vector3(1.5f, 1.2f, 1.5f), hojas2);
            Prim(PrimitiveType.Sphere,   t, "Copa arriba", o + Vector3.up * 4.1f, new Vector3(1.0f, 1.0f, 1.0f), hojas1);
        }
        else
        {
            Prim(PrimitiveType.Sphere, t, "Hoja", o + new Vector3(0f, 0.55f, 0f),      new Vector3(1.6f, 1.2f, 1.6f), hojas3);
            Prim(PrimitiveType.Sphere, t, "Hoja", o + new Vector3(0.7f, 0.4f, 0.3f),   new Vector3(1.1f, 0.9f, 1.1f), hojas1);
            Prim(PrimitiveType.Sphere, t, "Hoja", o + new Vector3(-0.6f, 0.35f, -0.4f), new Vector3(1.0f, 0.8f, 1.0f), hojas2);
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(t, path);
        Object.DestroyImmediate(t);
        return prefab;
    }

    static void Rocks(GameObject parent, string name, Vector3 p)
    {
        GameObject g = Child(parent, name);
        g.transform.position = p;
        Prim(PrimitiveType.Sphere, g, "Roca", p + new Vector3(0, 0.45f, 0), new Vector3(1.6f, 1.0f, 1.3f), roca);
        Prim(PrimitiveType.Sphere, g, "Roca", p + new Vector3(0.5f, 0.3f, 0.6f), new Vector3(1.0f, 0.7f, 0.9f), roca);
        Prim(PrimitiveType.Sphere, g, "Roca", p + new Vector3(-0.5f, 0.25f, -0.5f), new Vector3(0.8f, 0.55f, 0.8f), roca);
        Blocker(g, new Vector3(0, 0.6f, 0), new Vector3(1.8f, 1.2f, 1.8f));
    }

    static void Log(GameObject parent, string name, Vector3 p, float yRot, float length)
    {
        GameObject g = Child(parent, name);
        g.transform.position = p;
        g.transform.rotation = Quaternion.Euler(0, yRot, 0);
        GameObject c = Prim(PrimitiveType.Cylinder, g, "Tronco", p + Vector3.up * 0.4f, new Vector3(0.8f, length / 2f, 0.8f), tronco);
        c.transform.rotation = Quaternion.Euler(0, yRot, 90f);
        Blocker(g, new Vector3(0, 0.5f, 0), new Vector3(length, 1f, 1f));
    }

    static void Wood(GameObject parent, string name, Vector3 p)
    {
        GameObject g = Child(parent, name);
        g.transform.position = p + Vector3.up;
        for (int i = 0; i < 3; i++)
        {
            GameObject l = Prim(PrimitiveType.Cylinder, g, "Leño", p + new Vector3(0, 0.2f + i * 0.0f, (i - 1) * 0.42f), new Vector3(0.4f, 0.6f, 0.4f), tronco);
            l.transform.rotation = Quaternion.Euler(0, 0, 90f);
        }
        GameObject top = Prim(PrimitiveType.Cylinder, g, "Leño", p + new Vector3(0, 0.55f, -0.2f), new Vector3(0.4f, 0.6f, 0.4f), troncoCorte);
        top.transform.rotation = Quaternion.Euler(0, 0, 90f);
        SphereCollider sc = g.AddComponent<SphereCollider>();
        sc.isTrigger = true; sc.radius = 1.2f;
        g.AddComponent<ResourcePickup>();
    }

    static void Campfire(GameObject parent, Vector3 p)
    {
        GameObject g = Child(parent, "Fogata");
        g.transform.position = p;
        for (int i = 0; i < 6; i++)
        {
            float a = i * 60f * Mathf.Deg2Rad;
            Prim(PrimitiveType.Sphere, g, "Piedra", p + new Vector3(Mathf.Cos(a) * 0.7f, 0.15f, Mathf.Sin(a) * 0.7f), new Vector3(0.45f, 0.3f, 0.45f), roca);
        }
        GameObject l1 = Prim(PrimitiveType.Cylinder, g, "Leño", p + Vector3.up * 0.2f, new Vector3(0.2f, 0.5f, 0.2f), tronco);
        l1.transform.rotation = Quaternion.Euler(0, 45, 90);
        GameObject l2 = Prim(PrimitiveType.Cylinder, g, "Leño", p + Vector3.up * 0.25f, new Vector3(0.2f, 0.5f, 0.2f), tronco);
        l2.transform.rotation = Quaternion.Euler(0, -45, 90);
        Prim(PrimitiveType.Sphere, g, "Fuego", p + Vector3.up * 0.45f, new Vector3(0.5f, 0.6f, 0.5f), GetMat("Fuego", new Color(1f, 0.55f, 0.1f)));
        Blocker(g, new Vector3(0, 0.4f, 0), new Vector3(1.6f, 0.8f, 1.6f));
    }

    static void TrapPos(GameObject parent, string name, Vector3 pos, GameObject trapPrefab)
    {
        GameObject tp = new GameObject(name);
        tp.transform.SetParent(parent.transform);
        tp.transform.position = pos;

        BoxCollider col = tp.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(2f, 0.4f, 2f);
        col.center = new Vector3(0f, 0.2f, 0f);

        GameObject marker = Prim(PrimitiveType.Cylinder, tp, "Marcador", pos + new Vector3(0f, 0.04f, 0f), new Vector3(1.8f, 0.03f, 1.8f), posMat);

        TrapPosition script = tp.AddComponent<TrapPosition>();
        SerializedObject so = new SerializedObject(script);
        so.FindProperty("trapPrefab").objectReferenceValue = trapPrefab;
        so.FindProperty("marker").objectReferenceValue = marker;
        so.FindProperty("cost").intValue = 5;
        so.ApplyModifiedPropertiesWithoutUndo();
        UnityEditorInternal.ComponentUtility.MoveComponentUp(script);
    }

    static void MoveSpawnPoints(string spawnerName, Vector3[] spots)
    {
        GameObject sp = GameObject.Find(spawnerName);
        if (sp == null) return;
        Transform t = sp.transform;
        for (int i = 0; i < t.childCount; i++)
        {
            t.GetChild(i).position = spots[i % spots.Length];
        }
    }

    static GameObject BuildTrapPrefab()
    {
        GameObject t = new GameObject("Trampa");
        t.AddComponent<Trap>();

        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.name = "Base";
        Object.DestroyImmediate(b.GetComponent<Collider>());
        b.transform.SetParent(t.transform);
        b.transform.localPosition = new Vector3(0f, 0.08f, 0f);
        b.transform.localScale = new Vector3(1.9f, 0.16f, 1.9f);
        b.GetComponent<Renderer>().sharedMaterial = trampaMat;

        for (int x = -1; x <= 1; x++)
        for (int z = -1; z <= 1; z++)
        {
            GameObject s = GameObject.CreatePrimitive(PrimitiveType.Cube);
            s.name = "Pua";
            Object.DestroyImmediate(s.GetComponent<Collider>());
            s.transform.SetParent(t.transform);
            s.transform.localPosition = new Vector3(x * 0.55f, 0.35f, z * 0.55f);
            s.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
            s.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
            s.GetComponent<Renderer>().sharedMaterial = puasMat;
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(t, "Assets/prefab/Trampa.prefab");
        Object.DestroyImmediate(t);
        return prefab;
    }
}
#endif
