using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

// Membangun ulang scene MiniGame sesuai langkah tutorial Roll-a-Ball (+ modifikasi).
// Menu: Tools > Roll-a-Ball > Build Scene. Bisa juga dari batch mode (-executeMethod).
public static class SceneBuilder
{
    const string ScenePath = "Assets/Scenes/MiniGame.unity";

    static void AddTag(string tag)
    {
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = tm.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tm.ApplyModifiedProperties();
    }

    static Material Mat(string name, Color c)
    {
        string p = "Assets/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(p);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")); AssetDatabase.CreateAsset(m, p); }
        m.color = c;
        EditorUtility.SetDirty(m);
        return m;
    }

    [MenuItem("Tools/Roll-a-Ball/Build Scene")]
    public static void Build()
    {
        AddTag("PickUp");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var bg = Mat("Background", new Color(0.13f, 0.45f, 0.75f));
        var wallMat = Mat("Wall", new Color(0.85f, 0.85f, 0.85f));
        var playerMat = Mat("Player", new Color(0.95f, 0.95f, 0.95f));
        var pickMat = Mat("PickUp", new Color(1f, 0.85f, 0.1f));

        // Ground (tutorial: Plane scale 2,1,2)
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(2, 1, 2);
        ground.GetComponent<Renderer>().sharedMaterial = bg;

        // Walls (tutorial: Play Area). Tinggi 1.1 m (tutorial: 1 m terlihat): sedikit lebih tinggi, tapi lompatan penuh di dekat dinding masih bisa membuat bola jatuh keluar.
        var walls = new GameObject("Walls");
        void Wall(string n, Vector3 pos, Vector3 scale)
        {
            var w = GameObject.CreatePrimitive(PrimitiveType.Cube);
            w.name = n; w.transform.SetParent(walls.transform);
            w.transform.position = pos; w.transform.localScale = scale;
            w.GetComponent<Renderer>().sharedMaterial = wallMat;
        }
        Wall("West Wall", new Vector3(-10, 0.55f, 0), new Vector3(0.5f, 1.1f, 20.5f));
        Wall("East Wall", new Vector3(10, 0.55f, 0), new Vector3(0.5f, 1.1f, 20.5f));
        Wall("North Wall", new Vector3(0, 0.55f, 10), new Vector3(20.5f, 1.1f, 0.5f));
        Wall("South Wall", new Vector3(0, 0.55f, -10), new Vector3(20.5f, 1.1f, 0.5f));

        // MODIFIKASI 3: obstacle
        var spinnerMat = Mat("Spinner", new Color(1f, 0.5f, 0.1f));
        var moverMat = Mat("MovingObstacle", new Color(0.85f, 0.15f, 0.2f));
        var pillarMat = Mat("Pillar", new Color(0.22f, 0.22f, 0.3f));
        var obstacles = new GameObject("Obstacles");

        GameObject Box(string n, Transform parent, Vector3 pos, Vector3 scale, Material m, PrimitiveType type = PrimitiveType.Cube)
        {
            var g = GameObject.CreatePrimitive(type);
            g.name = n; g.transform.SetParent(parent);
            g.transform.position = pos; g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = m;
            return g;
        }

        // 2 palang silang berputar (tinggi 0.5 m, bisa dilompati) di sisi kiri dan kanan
        foreach (var (x, dir) in new[] { (-7.2f, 1f), (7.2f, -1f) })
        {
            var sp = new GameObject(x < 0 ? "Spinner Left" : "Spinner Right");
            sp.transform.SetParent(obstacles.transform);
            sp.transform.position = new Vector3(x, 0.25f, 0);
            Box("Bar A", sp.transform, sp.transform.position, new Vector3(4f, 0.5f, 0.4f), spinnerMat);
            Box("Bar B", sp.transform, sp.transform.position, new Vector3(0.4f, 0.5f, 4f), spinnerMat);
            var rb = sp.AddComponent<Rigidbody>();
            rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.Interpolate;
            sp.AddComponent<Spinner>().degreesPerSecond = 90f * dir;
        }

        // 2 balok merah bergerak bolak-balik di dekat dinding utara dan selatan
        foreach (var (z, n) in new[] { (7.5f, "Moving Block North"), (-7.5f, "Moving Block South") })
        {
            var mb = Box(n, obstacles.transform, new Vector3(-7f, 0.5f, z), new Vector3(1.5f, 1f, 1f), moverMat);
            var rb = mb.AddComponent<Rigidbody>();
            rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.Interpolate;
            var mo = mb.AddComponent<MovingObstacle>();
            mo.offset = new Vector3(14f, 0, 0); mo.speed = z > 0 ? 3f : 4f;
        }

        // 4 pilar diam di sekitar titik awal
        foreach (var (x, z) in new[] { (2f, 2f), (-2f, 2f), (2f, -2f), (-2f, -2f) })
            Box("Pillar", obstacles.transform, new Vector3(x, 0.75f, z), new Vector3(0.8f, 0.75f, 0.8f), pillarMat, PrimitiveType.Cylinder);

        // Player
        var player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.transform.position = new Vector3(0, 0.5f, 0);
        player.GetComponent<Renderer>().sharedMaterial = playerMat;
        player.AddComponent<Rigidbody>();
        var pc = player.AddComponent<PlayerController>();
        var pi = player.AddComponent<PlayerInput>();
        pi.actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
        pi.defaultActionMap = "Player";
        pi.notificationBehavior = PlayerNotifications.SendMessages;

        // Camera
        var cam = Camera.main.gameObject;
        cam.transform.position = new Vector3(0, 10, -10);
        cam.transform.rotation = Quaternion.Euler(45, 0, 0);
        cam.AddComponent<CameraController>().player = player;

        // PickUp prefab
        var proto = GameObject.CreatePrimitive(PrimitiveType.Cube);
        proto.name = "PickUp";
        proto.tag = "PickUp";
        proto.transform.localScale = Vector3.one * 0.5f;
        proto.transform.rotation = Quaternion.Euler(45, 45, 45);
        proto.GetComponent<BoxCollider>().isTrigger = true;
        proto.GetComponent<Renderer>().sharedMaterial = pickMat;
        proto.AddComponent<Rotator>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(proto, "Assets/Prefabs/PickUp.prefab");
        Object.DestroyImmediate(proto);

        // 8 pick up di lantai (lingkaran) + 4 melayang yang hanya bisa diambil dengan lompat (MODIFIKASI 1)
        var parent = new GameObject("PickUp Parent");
        for (int i = 0; i < 12; i++)
        {
            bool high = i >= 8;
            float r = high ? 7f : 4.5f;
            float a = (high ? (i - 8) * 90f + 45f : i * 45f) * Mathf.Deg2Rad;
            var p = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent.transform);
            p.name = high ? "PickUp (Jump) " + (i - 7) : "PickUp " + (i + 1);
            p.transform.position = new Vector3(Mathf.Cos(a) * r, high ? 1.6f : 0.5f, Mathf.Sin(a) * r);
        }

        // UI
        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        TextMeshProUGUI Text(string n, string txt, Vector2 anchor, Vector2 pos, float size, TextAlignmentOptions align)
        {
            var go = new GameObject(n, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(canvasGo.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(900, 120);
            var t = go.GetComponent<TextMeshProUGUI>();
            t.text = txt; t.fontSize = size; t.alignment = align; t.color = Color.white;
            return t;
        }
        pc.countText = Text("CountText", "Count: 0", new Vector2(0, 1), new Vector2(30, -20), 48, TextAlignmentOptions.TopLeft);
        var timer = Text("TimerText", "Time: 45", new Vector2(1, 1), new Vector2(-30, -20), 48, TextAlignmentOptions.TopRight);
        var win = Text("WinText", "You Win!\n<size=40>Tekan R untuk main lagi</size>", new Vector2(0.5f, 0.5f), Vector2.zero, 96, TextAlignmentOptions.Center);
        var lose = Text("LoseText", "Game Over!\n<size=40>Tekan R untuk mencoba lagi</size>", new Vector2(0.5f, 0.5f), Vector2.zero, 96, TextAlignmentOptions.Center);
        win.gameObject.SetActive(false); lose.gameObject.SetActive(false);
        win.color = new Color(0.4f, 1f, 0.4f); lose.color = new Color(1f, 0.35f, 0.35f);
        ((RectTransform)win.transform).sizeDelta = ((RectTransform)lose.transform).sizeDelta = new Vector2(1200, 300);
        Text("HintText", "WASD/Panah: gerak   Space: lompat   R: restart", new Vector2(0.5f, 0), new Vector2(0, 20), 32, TextAlignmentOptions.Bottom);

        // GameManager (MODIFIKASI 2)
        var gm = new GameObject("GameManager").AddComponent<GameManager>();
        gm.player = pc; gm.timerText = timer;
        gm.winTextObject = win.gameObject; gm.loseTextObject = lose.gameObject;

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("[SceneBuilder] Scene built: " + ScenePath);
    }

    // Render tampilan kamera + UI ke PNG (untuk dokumentasi README).
    public static void Screenshot()
    {
        ShaderUtil.allowAsyncCompilation = false;
        EditorSceneManager.OpenScene(ScenePath);
        foreach (var n in new[] { "WinText", "LoseText" }) GameObject.Find(n)?.SetActive(false);
        var cam = Camera.main;
        var canvas = Object.FindFirstObjectByType<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 1;
        var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        cam.targetTexture = rt;
        Canvas.ForceUpdateCanvases();
        cam.Render();
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        tex.Apply();
        System.IO.Directory.CreateDirectory("Docs");
        System.IO.File.WriteAllBytes("Docs/screenshot.png", tex.EncodeToPNG());
        cam.targetTexture = null; RenderTexture.active = null;
        Debug.Log("[SceneBuilder] Screenshot saved");
    }

    public static void BuildMac()
    {
        var r = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Builds/RollABall.app", BuildTarget.StandaloneOSX, BuildOptions.None);
        Debug.Log("[SceneBuilder] Build result: " + r.summary.result);
    }
}
