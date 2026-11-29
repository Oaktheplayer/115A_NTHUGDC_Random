using System.Collections.Generic;
using System.IO;
using System.Linq;
using Combat;
using Enemy;
using Juice;
using RandomLab;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 一鍵產生「遊戲中的隨機」社課用的 prefab 和 5 個場景。
/// 選單：Random Lab/Build All。重跑會覆蓋 Assets/Scenes/Random 和 Prefabs/Random 裡的東西。
/// </summary>
public static class RandomLabSetup
{
    private const string PrefabDir = "Assets/EducationalContent/Prefabs/Random";
    private const string SceneDir = "Assets/Scenes/Random";
    private const string BaseScene = "Assets/Scenes/BaseScene.unity";
    private const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
    private const string ChannelPath = "Assets/EducationalContent/Data/EnemyKilledChannel.asset";
    private const string Prefabs = "Assets/EducationalContent/Prefabs";

    [MenuItem("Random Lab/Build All")]
    public static void BuildAll()
    {
        Directory.CreateDirectory(PrefabDir);
        Directory.CreateDirectory(SceneDir);
        AssetDatabase.Refresh();

        BuildPickup<AmmoPickup>("AmmoPickup", "Assets/kenney_desert-shooter-pack_1.0/PNG/Interface/Tiles/tile_0021.png", new Color(1f, 0.9f, 0.4f));
        BuildPickup<HealthPickup>("HealthPickup", "Assets/kenney_desert-shooter-pack_1.0/PNG/Interface/Tiles/tile_0019.png", new Color(1f, 0.35f, 0.45f));
        BuildDamagePopup();
        BuildDummy(AssetDatabase.LoadAssetAtPath<DamagePopup>($"{PrefabDir}/DamagePopup.prefab"));
        BuildHud();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        
        var scenes = new List<string>
        {
            BuildScene("01_Seed", s => SetupCritScene(s, seeded: true)),
            BuildScene("02_Crit", s => SetupCritScene(s, seeded: false)),
            BuildScene("03_AmmoDrop", s => SetupLootScene(s, LootDropper.DropMode.ShuffleBag, LootDropper.RareMode.Off)),
            BuildScene("04_Rare", s => SetupLootScene(s, LootDropper.DropMode.ShuffleBag, LootDropper.RareMode.Pity)),
            BuildScene("05_Dynamic", s => SetupLootScene(s, LootDropper.DropMode.DynamicWeighted, LootDropper.RareMode.Off)),
        };

        // 場景要在 Build Settings 裡，R 重來和 GameManager 的 Restart（用 buildIndex）才會動
        var build = EditorBuildSettings.scenes.Where(s => !s.path.StartsWith(SceneDir)).ToList();
        build.AddRange(scenes.Select(p => new EditorBuildSettingsScene(p, true)));
        EditorBuildSettings.scenes = build.ToArray();

        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(scenes[0]);
        Debug.Log("[RandomLab] Build All done: " + string.Join(", ", scenes));
    }

    // ───────────── Prefabs ─────────────

    private static Sprite LoadSprite(string path)
    {
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
    }

    private static T BuildPickup<T>(string name, string spritePath, Color color) where T : ContactPickup
    {
        var go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite(spritePath);
        sr.color = color;
        sr.sortingOrder = 5;
        if (sr.sprite != null)
            go.transform.localScale = Vector3.one * (0.6f / sr.sprite.bounds.size.x);

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = sr.sprite != null ? sr.sprite.bounds.extents.x : 0.3f;

        var pickup = go.AddComponent<T>();
        var so = new SerializedObject(pickup);
        so.FindProperty("pickupEffect").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<ParticleSystem>($"{Prefabs}/Juice/HitSpark.prefab");
        so.ApplyModifiedPropertiesWithoutUndo();

        go.AddComponent<PickupBob>();

        var prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/{name}.prefab");
        Object.DestroyImmediate(go);
        return prefab.GetComponent<T>();
    }

    private static DamagePopup BuildDamagePopup()
    {
        var go = new GameObject("DamagePopup");
        var tmp = go.AddComponent<TextMeshPro>();
        tmp.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        tmp.fontSize = 5f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.rectTransform.sizeDelta = new Vector2(3f, 1f);
        tmp.sortingOrder = 100;
        var popup = go.AddComponent<DamagePopup>();
        var so = new SerializedObject(popup);
        so.FindProperty("text").objectReferenceValue = tmp;
        so.ApplyModifiedPropertiesWithoutUndo();

        var prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/DamagePopup.prefab");
        Object.DestroyImmediate(go);
        return prefab.GetComponent<DamagePopup>();
    }

    private static TrainingDummy BuildDummy(DamagePopup popup)
    {
        var go = new GameObject("TrainingDummy") { tag = WeaponOwner.EnemyTag };

        // 外觀借用 EnemyKnife 的 Sprite，染成木頭色
        var knife = AssetDatabase.LoadAssetAtPath<GameObject>($"{Prefabs}/EnemyKnife.prefab");
        var srcSr = knife != null ? knife.GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault(r => r.sprite != null) : null;
        var visual = new GameObject("Sprite");
        visual.transform.SetParent(go.transform, false);
        var sr = visual.AddComponent<SpriteRenderer>();
        if (srcSr != null)
        {
            sr.sprite = srcSr.sprite;
            visual.transform.localScale = srcSr.transform.lossyScale * 1.4f;
            sr.sortingLayerID = srcSr.sortingLayerID;
            sr.sortingOrder = srcSr.sortingOrder;
        }
        sr.color = new Color(0.75f, 0.55f, 0.35f);

        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
        var col = go.AddComponent<CircleCollider2D>();
        col.radius = sr.sprite != null ? sr.bounds.extents.x * 0.8f : 0.5f;

        var health = go.AddComponent<Health>();
        var hso = new SerializedObject(health);
        hso.FindProperty("maxValue").intValue = 1000;
        hso.FindProperty("destroyOnDeath").boolValue = false;
        hso.ApplyModifiedPropertiesWithoutUndo();

        var dummy = go.AddComponent<TrainingDummy>();
        var dso = new SerializedObject(dummy);
        dso.FindProperty("sprite").objectReferenceValue = sr;
        dso.FindProperty("popupPrefab").objectReferenceValue = popup;
        dso.ApplyModifiedPropertiesWithoutUndo();

        var prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/TrainingDummy.prefab");
        Object.DestroyImmediate(go);
        return prefab.GetComponent<TrainingDummy>();
    }

    private static GameObject BuildHud()
    {
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);

        var root = new GameObject("RandomLabHUD", typeof(RectTransform));
        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // 左上：統計面板
        var panel = new GameObject("StatsPanel", typeof(RectTransform));
        panel.transform.SetParent(root.transform, false);
        var prt = (RectTransform)panel.transform;
        prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0f, 1f);
        prt.anchoredPosition = new Vector2(20f, -110f); // 讓出左上角原本的 Enemies 計數
        prt.sizeDelta = new Vector2(680f, 520f);
        var bg = panel.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.55f);
        bg.raycastTarget = false;

        var textGo = new GameObject("Text", typeof(RectTransform));
        textGo.transform.SetParent(panel.transform, false);
        var trt = (RectTransform)textGo.transform;
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(16f, 12f);
        trt.offsetMax = new Vector2(-16f, -12f);
        var text = textGo.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSize = 28f;
        text.alignment = TextAlignmentOptions.TopLeft;
        text.raycastTarget = false;
        text.text = "Stats";

        var statsPanel = panel.AddComponent<RollStatsPanel>();
        var sso = new SerializedObject(statsPanel);
        sso.FindProperty("text").objectReferenceValue = text;
        sso.ApplyModifiedPropertiesWithoutUndo();

        // 右上：備彈
        var reserveGo = new GameObject("ReserveText", typeof(RectTransform));
        reserveGo.transform.SetParent(root.transform, false);
        var rrt = (RectTransform)reserveGo.transform;
        rrt.anchorMin = rrt.anchorMax = rrt.pivot = new Vector2(1f, 1f);
        rrt.anchoredPosition = new Vector2(-30f, -30f);
        rrt.sizeDelta = new Vector2(400f, 60f);
        var rtext = reserveGo.AddComponent<TextMeshProUGUI>();
        rtext.font = font;
        rtext.fontSize = 36f;
        rtext.fontStyle = FontStyles.Bold;
        rtext.alignment = TextAlignmentOptions.TopRight;
        rtext.raycastTarget = false;
        reserveGo.AddComponent<AmmoReserveDisplay>();

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabDir}/RandomLabHUD.prefab");
        Object.DestroyImmediate(root);
        return prefab;
    }

    // ───────────── Scenes ─────────────

    private static string BuildScene(string name, System.Action<UnityEngine.SceneManagement.Scene> setup)
    {
        string path = $"{SceneDir}/{name}.unity";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CopyAsset(BaseScene, path);
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        setup(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return path;
    }

    private static GameObject FindRoot(UnityEngine.SceneManagement.Scene scene, string name)
    {
        return scene.GetRootGameObjects().FirstOrDefault(g => g.name == name);
    }

    private static GameObject Player(UnityEngine.SceneManagement.Scene scene)
    {
        return scene.GetRootGameObjects().FirstOrDefault(g => g.CompareTag("Player"));
    }

    /// <summary>移掉 BaseScene 原本擺好的敵人和地上的武器。</summary>
    private static void ClearPlacedEnemies(UnityEngine.SceneManagement.Scene scene)
    {
        foreach (var go in scene.GetRootGameObjects())
        {
            if (go.GetComponent<EnemyController>() != null || go.GetComponent<WeaponPickup>() != null)
                Object.DestroyImmediate(go);
        }
    }

    private static T AddSceneObject<T>(string name, Vector3 position = default) where T : Component
    {
        var go = new GameObject(name);
        go.transform.position = position;
        return go.AddComponent<T>();
    }

    private static void SetHudSource(GameObject hud, Component source)
    {
        var panel = hud.GetComponentInChildren<RollStatsPanel>(true);
        var so = new SerializedObject(panel);
        so.FindProperty("source").objectReferenceValue = source;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetupCritScene(UnityEngine.SceneManagement.Scene scene, bool seeded)
    {
        // 每個場景都重新從路徑載入：OpenScene 之後，之前拿到的 prefab 參照可能已經失效
        var dummyPrefab = AssetDatabase.LoadAssetAtPath<TrainingDummy>($"{PrefabDir}/TrainingDummy.prefab");
        var hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabDir}/RandomLabHUD.prefab");
        ClearPlacedEnemies(scene);

        var dummy = ((GameObject)PrefabUtility.InstantiatePrefab(dummyPrefab.gameObject, scene)).GetComponent<TrainingDummy>();
        dummy.transform.position = new Vector3(5f, 0f, 0f);

        var player = Player(scene);
        var crit = player.AddComponent<CritRoller>();

        var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, scene);
        SetHudSource(hud, crit);

        if (seeded)
        {
            AddSceneObject<SeedController>("SeedController");
            var thief = AddSceneObject<RandomThief>("RandomThief (打開它試試看)");
            thief.gameObject.SetActive(false);
        }
    }

    private static void SetupLootScene(UnityEngine.SceneManagement.Scene scene,
        LootDropper.DropMode dropMode, LootDropper.RareMode rareMode)
    {
        var hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabDir}/RandomLabHUD.prefab");
        var ammo = AssetDatabase.LoadAssetAtPath<AmmoPickup>($"{PrefabDir}/AmmoPickup.prefab");
        var heal = AssetDatabase.LoadAssetAtPath<HealthPickup>($"{PrefabDir}/HealthPickup.prefab");
        ClearPlacedEnemies(scene);

        var player = Player(scene);
        player.AddComponent<AmmoReserve>();
        player.AddComponent<CritRoller>(); // 25% 純隨機，打起來有變化；這幾關不看它的統計

        var spawner = AddSceneObject<EnemySpawner>("EnemySpawner");
        var sso = new SerializedObject(spawner);
        var list = sso.FindProperty("prefabs");
        string[] enemies = { "EnemyKnife", "EnemyPistol", "EnemyKnife", "EnemyPDW" };
        list.arraySize = enemies.Length;
        for (int i = 0; i < enemies.Length; i++)
        {
            var e = AssetDatabase.LoadAssetAtPath<EnemyController>($"{Prefabs}/{enemies[i]}.prefab");
            list.GetArrayElementAtIndex(i).objectReferenceValue = e;
        }
        sso.FindProperty("maxAlive").intValue = 4;
        sso.ApplyModifiedPropertiesWithoutUndo();

        var dropper = AddSceneObject<LootDropper>("LootDropper");
        var dso = new SerializedObject(dropper);
        dso.FindProperty("channel").objectReferenceValue = AssetDatabase.LoadAssetAtPath<EnemyKilledChannel>(ChannelPath);
        dso.FindProperty("dropMode").enumValueIndex = (int)dropMode;
        dso.FindProperty("rareMode").enumValueIndex = (int)rareMode;
        dso.FindProperty("rarePrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>($"{Prefabs}/PDW.prefab");
        var entries = dso.FindProperty("entries");
        for (int i = 0; i < entries.arraySize; i++)
        {
            var entry = entries.GetArrayElementAtIndex(i);
            var kind = (LootKind)entry.FindPropertyRelative("kind").enumValueIndex;
            entry.FindPropertyRelative("prefab").objectReferenceValue = kind switch
            {
                LootKind.Ammo => ammo.gameObject,
                LootKind.Health => heal.gameObject,
                _ => null
            };
        }
        dso.ApplyModifiedPropertiesWithoutUndo();

        var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, scene);
        SetHudSource(hud, dropper);
    }
}
