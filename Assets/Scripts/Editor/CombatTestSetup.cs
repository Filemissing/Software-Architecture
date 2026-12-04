using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class CombatTestSetup
{
    const string ScenePath = "Assets/Scenes/CombatTest.unity";
    const string CombatPrefabFolder = "Assets/Prefabs/Combat";
    const string InventoryPrefabPath = "Assets/Prefabs/Inventory.prefab";
    const string CardPrefabPath = "Assets/Prefabs/Cards/Card.prefab";
    const string EnemyPrefabPath = CombatPrefabFolder + "/Enemy.prefab";
    const string BarPrefabPath = CombatPrefabFolder + "/Combatant Bar.prefab";

    [MenuItem("Tools/Combat/Set Up Combat Test Scene")]
    static void Setup()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        EnsureFolder(CombatPrefabFolder);

        SetStarterDeck(nameof(Strike), nameof(Defend));

        AddCostLabelToCardPrefab();

        // combatants
        CombatManager combatManager = Object.FindFirstObjectByType<CombatManager>();
        if (combatManager == null)
        {
            Debug.LogError("[CombatTestSetup] No CombatManager in the scene.");
            return;
        }

        EnemyCombat enemyPrefab = CreateEnemyPrefab(out Transform spawnPoint);

        SerializedObject managerObject = new SerializedObject(combatManager);
        managerObject.FindProperty("enemyPresenter").objectReferenceValue = enemyPrefab;
        if (spawnPoint != null) managerObject.FindProperty("enemySpawnPoint").objectReferenceValue = spawnPoint;
        managerObject.FindProperty("startCombatOnStart").boolValue = true;
        managerObject.ApplyModifiedPropertiesWithoutUndo();

        // UI
        EnsureEventSystem();
        CreateHUD(CreateCombatantBarPrefab());

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Debug.Log("[CombatTestSetup] CombatTest scene is set up, press Play to test.");
    }

    // cards
    static void SetStarterDeck(string strike, string defend)
    {
        var deck = new List<string>();
        for (int i = 0; i < 5; i++) deck.Add(strike);
        for (int i = 0; i < 5; i++) deck.Add(defend);

        GameObject root = PrefabUtility.LoadPrefabContents(InventoryPrefabPath);

        SerializedProperty startingDeck = new SerializedObject(root.GetComponent<Inventory>()).FindProperty("startingDeck");
        startingDeck.arraySize = deck.Count;
        for (int i = 0; i < deck.Count; i++) startingDeck.GetArrayElementAtIndex(i).stringValue = deck[i];
        startingDeck.serializedObject.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, InventoryPrefabPath);
        PrefabUtility.UnloadPrefabContents(root);

        Inventory sceneInventory = Object.FindFirstObjectByType<Inventory>();
        if (sceneInventory != null && PrefabUtility.IsPartOfPrefabInstance(sceneInventory))
            PrefabUtility.RevertObjectOverride(sceneInventory, InteractionMode.AutomatedAction);
    }

    static void AddCostLabelToCardPrefab()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(CardPrefabPath);
        CardPresenter presenter = root.GetComponent<CardPresenter>();

        if (presenter.cost == null)
        {
            Image badge = CreateImage(root.transform, "Cost Badge", new Color(0.1f, 0.1f, 0.15f, 0.95f));
            SetRect(badge.rectTransform, new Vector2(0, 1), new Vector2(0.5f, 0.5f), new Vector2(15, -15), new Vector2(64, 64));

            TMP_Text costText = CreateText(badge.transform, "Cost", "1", 40, TextAlignmentOptions.Center);
            Stretch(costText.rectTransform);
            costText.fontStyle = FontStyles.Bold;

            presenter.cost = costText;
            PrefabUtility.SaveAsPrefabAsset(root, CardPrefabPath);
        }

        PrefabUtility.UnloadPrefabContents(root);
    }

    // combatants
    static EnemyCombat CreateEnemyPrefab(out Transform spawnPoint)
    {
        GameObject existingSpawnPoint = GameObject.Find("Enemy Spawn Point");
        spawnPoint = existingSpawnPoint != null ? existingSpawnPoint.transform : null;

        EnemyCombat existingPrefab = AssetDatabase.LoadAssetAtPath<EnemyCombat>(EnemyPrefabPath);
        if (existingPrefab != null) return existingPrefab;

        EnemyCombat sceneEnemy = null;
        foreach (EnemyCombat enemy in Object.FindObjectsByType<EnemyCombat>(FindObjectsSortMode.None))
            if (!PrefabUtility.IsPartOfPrefabInstance(enemy)) sceneEnemy = enemy;

        if (sceneEnemy == null)
        {
            Debug.LogError("[CombatTestSetup] No Enemy object in the scene to make a prefab from.");
            return null;
        }

        if (sceneEnemy.GetComponent<BoxCollider>() == null) sceneEnemy.gameObject.AddComponent<BoxCollider>();

        if (spawnPoint == null)
        {
            spawnPoint = new GameObject("Enemy Spawn Point").transform;
            spawnPoint.SetParent(sceneEnemy.transform.parent, false);
            spawnPoint.position = sceneEnemy.transform.position;

            GameObject combatants = GameObject.Find("---Combattants---");
            if (combatants != null) spawnPoint.SetParent(combatants.transform, true);
        }

        sceneEnemy.name = "Enemy";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(sceneEnemy.gameObject, EnemyPrefabPath);
        Object.DestroyImmediate(sceneEnemy.gameObject);

        return prefab.GetComponent<EnemyCombat>();
    }

    // UI
    static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null) return;

        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem));

        System.Type inputModule = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputModule != null) eventSystem.AddComponent(inputModule);
        else eventSystem.AddComponent<StandaloneInputModule>();
    }

    static CombatantBar CreateCombatantBarPrefab()
    {
        CombatantBar existing = AssetDatabase.LoadAssetAtPath<CombatantBar>(BarPrefabPath);
        if (existing != null)
        {
            AddPowersTextToBarPrefab();
            return AssetDatabase.LoadAssetAtPath<CombatantBar>(BarPrefabPath);
        }

        GameObject root = new GameObject("Combatant Bar", typeof(RectTransform));
        RectTransform rootRect = (RectTransform)root.transform;
        rootRect.sizeDelta = new Vector2(180, 22);
        rootRect.pivot = new Vector2(0.5f, 1);

        Image background = CreateImage(root.transform, "Background", new Color(0.15f, 0.05f, 0.05f, 0.9f));
        Stretch(background.rectTransform);

        Image fill = CreateImage(background.transform, "Fill", new Color(0.8f, 0.15f, 0.15f));
        Stretch(fill.rectTransform);

        TMP_Text health = CreateText(root.transform, "Health", "0/0", 18, TextAlignmentOptions.Center);
        Stretch(health.rectTransform);

        Image blockBadge = CreateImage(root.transform, "Block", new Color(0.2f, 0.45f, 0.85f));
        SetRect(blockBadge.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(-4, 0), new Vector2(36, 36));
        TMP_Text blockText = CreateText(blockBadge.transform, "Amount", "0", 20, TextAlignmentOptions.Center);
        Stretch(blockText.rectTransform);
        blockText.fontStyle = FontStyles.Bold;

        TMP_Text intent = CreateText(root.transform, "Intent", "", 24, TextAlignmentOptions.Bottom);
        intent.rectTransform.sizeDelta = new Vector2(260, 40);
        intent.rectTransform.pivot = new Vector2(0.5f, 0);
        intent.color = new Color(1f, 0.85f, 0.4f);
        intent.fontStyle = FontStyles.Bold;

        CombatantBar bar = root.AddComponent<CombatantBar>();
        SerializedObject barObject = new SerializedObject(bar);
        barObject.FindProperty("fill").objectReferenceValue = fill.rectTransform;
        barObject.FindProperty("healthText").objectReferenceValue = health;
        barObject.FindProperty("blockRoot").objectReferenceValue = blockBadge.gameObject;
        barObject.FindProperty("blockText").objectReferenceValue = blockText;
        barObject.FindProperty("intentText").objectReferenceValue = intent;
        barObject.FindProperty("powersText").objectReferenceValue = CreatePowersText(root.transform);
        barObject.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, BarPrefabPath);
        Object.DestroyImmediate(root);

        return prefab.GetComponent<CombatantBar>();
    }

    static void AddPowersTextToBarPrefab()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(BarPrefabPath);
        SerializedObject barObject = new SerializedObject(root.GetComponent<CombatantBar>());
        SerializedProperty powersText = barObject.FindProperty("powersText");

        if (powersText.objectReferenceValue == null)
        {
            powersText.objectReferenceValue = CreatePowersText(root.transform);
            barObject.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, BarPrefabPath);
        }

        PrefabUtility.UnloadPrefabContents(root);
    }

    static TMP_Text CreatePowersText(Transform parent)
    {
        TMP_Text powers = CreateText(parent, "Powers", "", 16, TextAlignmentOptions.Top);
        SetRect(powers.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 1), new Vector2(0, -4), new Vector2(260, 24));
        powers.color = new Color(0.85f, 0.85f, 1f);
        return powers;
    }

    static void CreateHUD(CombatantBar barPrefab)
    {
        if (Object.FindFirstObjectByType<CombatHUD>() != null) return;

        GameObject canvasObject = new GameObject("Combat HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        GameObject uiParent = GameObject.Find("---UI---");
        if (uiParent != null) canvasObject.transform.SetParent(uiParent.transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1; // below the cards

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        Transform parent = canvasObject.transform;

        TMP_Text energy = CreateHUDText(parent, "Energy", new Vector2(0, 0), new Vector2(0, 0), new Vector2(40, 110), 36, TextAlignmentOptions.BottomLeft);
        energy.color = new Color(1f, 0.8f, 0.3f);
        TMP_Text draw = CreateHUDText(parent, "Draw Pile", new Vector2(0, 0), new Vector2(0, 0), new Vector2(40, 40), 30, TextAlignmentOptions.BottomLeft);
        TMP_Text discard = CreateHUDText(parent, "Discard Pile", new Vector2(1, 0), new Vector2(1, 0), new Vector2(-40, 40), 30, TextAlignmentOptions.BottomRight);
        TMP_Text exhaust = CreateHUDText(parent, "Exhaust Pile", new Vector2(1, 0), new Vector2(1, 0), new Vector2(-40, 85), 24, TextAlignmentOptions.BottomRight);
        exhaust.color = new Color(0.7f, 0.7f, 0.7f);
        TMP_Text turn = CreateHUDText(parent, "Turn", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -30), 40, TextAlignmentOptions.Top);

        Image buttonImage = CreateImage(parent, "End Turn Button", new Color(0.25f, 0.35f, 0.6f));
        buttonImage.raycastTarget = true;
        SetRect(buttonImage.rectTransform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-40, 140), new Vector2(220, 70));
        Button button = buttonImage.gameObject.AddComponent<Button>();
        TMP_Text buttonText = CreateText(buttonImage.transform, "Text", "End Turn", 32, TextAlignmentOptions.Center);
        Stretch(buttonText.rectTransform);

        CombatHUD hud = canvasObject.AddComponent<CombatHUD>();
        SerializedObject hudObject = new SerializedObject(hud);
        hudObject.FindProperty("combatantBarPrefab").objectReferenceValue = barPrefab;
        hudObject.FindProperty("energyText").objectReferenceValue = energy;
        hudObject.FindProperty("drawPileText").objectReferenceValue = draw;
        hudObject.FindProperty("discardPileText").objectReferenceValue = discard;
        hudObject.FindProperty("exhaustPileText").objectReferenceValue = exhaust;
        hudObject.FindProperty("turnText").objectReferenceValue = turn;
        hudObject.FindProperty("endTurnButton").objectReferenceValue = button;
        hudObject.ApplyModifiedPropertiesWithoutUndo();
    }

    // helpers
    static TMP_Text CreateHUDText(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 position, float size, TextAlignmentOptions alignment)
    {
        TMP_Text text = CreateText(parent, name, name, size, alignment);
        SetRect(text.rectTransform, anchor, pivot, position, new Vector2(400, 60));
        return text;
    }

    static TMP_Text CreateText(Transform parent, string name, string content, float size, TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = size;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false; // don't block card dragging
        return text;
    }

    static Image CreateImage(Transform parent, string name, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        Image image = go.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    static void SetRect(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;

        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
