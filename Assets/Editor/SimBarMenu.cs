using UnityEngine;
using UnityEditor;
using System.IO;

public static class SimBarMenu
{
    private static string MarketPath => "Assets/kenney_mini-market/Models/FBX format";
    private static string ArcadePath => "Assets/kenney_mini-arcade/Models/FBX format";
    private static string ModelPath => "Assets/Model";

    private static T LoadModel<T>(string relativePath) where T : Object
    {
        return AssetDatabase.LoadAssetAtPath<T>(relativePath);
    }

    [MenuItem("GameObject/SimBar/Setup Isometric Scene", false, 10)]
    private static void SetupIsometricScene(MenuCommand menuCommand)
    {
        GameObject root = new GameObject("SimBar_IsometricScene");
        GameObjectUtility.SetParentAndAlign(root, menuCommand.context as GameObject);

        GameObject cameraRig = new GameObject("CameraRig");
        cameraRig.transform.SetParent(root.transform);
        cameraRig.transform.localPosition = new Vector3(0, 12f, -12f);
        cameraRig.transform.localRotation = Quaternion.Euler(35.264f, 45f, 0f);

        Camera cam = cameraRig.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 7f;
        cam.backgroundColor = new Color(0.12f, 0.1f, 0.14f);
        cam.cullingMask = ~0;

        GameObject light = new GameObject("DirectionalLight");
        light.transform.SetParent(cameraRig.transform);
        light.transform.localRotation = Quaternion.Euler(50f, -30f, 0f);
        Light lt = light.AddComponent<Light>();
        lt.type = LightType.Directional;
        lt.color = new Color(1f, 0.95f, 0.85f);
        lt.intensity = 1.2f;
        lt.shadows = LightShadows.Soft;

        Selection.activeGameObject = cameraRig;
    }

    [MenuItem("GameObject/SimBar/Create Cozy Room (Square Isometric)", false, 11)]
    private static void CreateCozyRoom(MenuCommand menuCommand)
    {
        GameObject room = new GameObject("CozyRoom_Square");
        GameObjectUtility.SetParentAndAlign(room, menuCommand.context as GameObject);

        float mapSize = 12f;
        float wallHeight = 2.5f;
        float thickness = 0.2f;

        GameObject floor = new GameObject("Floor");
        floor.transform.SetParent(room.transform);
        floor.transform.localPosition = Vector3.zero;
        floor.transform.localScale = new Vector3(mapSize, 0.1f, mapSize);
        floor.AddComponent<BoxCollider>();

        GameObject walls = new GameObject("Walls");
        walls.transform.SetParent(room.transform);

        CreateWall(walls.transform, new Vector3(0, wallHeight / 2f, -mapSize / 2f), new Vector3(mapSize + thickness * 2, wallHeight, thickness), "Wall_Back");
        CreateWall(walls.transform, new Vector3(0, wallHeight / 2f, mapSize / 2f), new Vector3(mapSize + thickness * 2, wallHeight, thickness), "Wall_Front");
        CreateWall(walls.transform, new Vector3(-mapSize / 2f, wallHeight / 2f, 0), new Vector3(thickness, wallHeight, mapSize), "Wall_Left");
        CreateWall(walls.transform, new Vector3(mapSize / 2f, wallHeight / 2f, 0), new Vector3(thickness, wallHeight, mapSize), "Wall_Right");

        GameObject bar = CreateBarCounterInternal();
        bar.transform.SetParent(room.transform);
        bar.transform.localPosition = new Vector3(0, 0, -mapSize / 2f + 1f);
        bar.transform.localScale = Vector3.one * 1.1f;

        GameObject stage = CreateStageInternal();
        stage.transform.SetParent(room.transform);
        stage.transform.localPosition = new Vector3(0, 0, mapSize / 2f - 1.5f);
        stage.transform.localScale = Vector3.one * 1.2f;

        GameObject tables = new GameObject("Tables");
        tables.transform.SetParent(room.transform);
        CreateTableSetInternal(tables.transform, mapSize);

        GameObject spawn = new GameObject("CustomerSpawnPoint");
        spawn.transform.SetParent(room.transform);
        spawn.transform.localPosition = new Vector3(-mapSize / 2f + 1f, 0, mapSize / 2f - 1f);
        spawn.AddComponent<CustomerSpawner>();

        GameObject exit = new GameObject("CustomerExitPoint");
        exit.transform.SetParent(room.transform);
        exit.transform.localPosition = new Vector3(mapSize / 2f - 1f, 0, mapSize / 2f - 1f);

        GameObject lights = new GameObject("WarmLights");
        lights.transform.SetParent(room.transform);
        CreateWarmLight(lights.transform, new Vector3(0, 3f, 0), 1.8f, 12f);
        CreateWarmLight(lights.transform, new Vector3(-3f, 2.5f, -3f), 1.2f, 9f);
        CreateWarmLight(lights.transform, new Vector3(3f, 2.5f, 3f), 1.2f, 9f);
        CreateWarmLight(lights.transform, new Vector3(0, 2f, 0), 0.8f, 14f);

        GameObject deco = new GameObject("Deco");
        deco.transform.SetParent(room.transform);
        CreateDecoColumnsInternal(deco.transform);

        Selection.activeGameObject = room;
    }

    private static void CreateWall(Transform parent, Vector3 pos, Vector3 size, string name)
    {
        GameObject wall = new GameObject(name);
        wall.transform.SetParent(parent);
        wall.transform.localPosition = pos;
        wall.transform.localScale = size;
        wall.AddComponent<BoxCollider>();
    }

    [MenuItem("GameObject/SimBar/Create Bar Counter", false, 12)]
    private static void CreateBarCounter(MenuCommand menuCommand)
    {
        GameObject bar = CreateBarCounterInternal();
        GameObjectUtility.SetParentAndAlign(bar, menuCommand.context as GameObject);
        Selection.activeGameObject = bar;
    }

    private static GameObject CreateBarCounterInternal()
    {
        GameObject bar = new GameObject("BarCounter");
        bar.AddComponent<BoxCollider>();
        bar.AddComponent<BarCounter>();

        var floorModel = LoadModel<GameObject>(Path.Combine(MarketPath, "floor.fbx"));
        if (floorModel != null)
        {
            GameObject floor = (GameObject)PrefabUtility.InstantiatePrefab(floorModel, bar.transform);
            floor.transform.localPosition = new Vector3(0, 0.2f, 0);
            floor.transform.localScale = Vector3.one * 1.5f;
        }

        var shelfModel = LoadModel<GameObject>(Path.Combine(MarketPath, "shelf-boxes.fbx"));
        if (shelfModel != null)
        {
            GameObject shelf = (GameObject)PrefabUtility.InstantiatePrefab(shelfModel, bar.transform);
            shelf.transform.localPosition = new Vector3(0, 0.8f, -0.4f);
        }

        var freezerModel = LoadModel<GameObject>(Path.Combine(MarketPath, "freezer.fbx"));
        if (freezerModel != null)
        {
            GameObject freezer = (GameObject)PrefabUtility.InstantiatePrefab(freezerModel, bar.transform);
            freezer.transform.localPosition = new Vector3(-1.5f, 0.5f, 0f);
        }

        var cashModel = LoadModel<GameObject>(Path.Combine(MarketPath, "cash-register.fbx"));
        if (cashModel != null)
        {
            GameObject cash = (GameObject)PrefabUtility.InstantiatePrefab(cashModel, bar.transform);
            cash.transform.localPosition = new Vector3(1.5f, 0.6f, 0.2f);
        }

        return bar;
    }

    [MenuItem("GameObject/SimBar/Create Stage", false, 13)]
    private static void CreateStage(MenuCommand menuCommand)
    {
        GameObject stage = CreateStageInternal();
        GameObjectUtility.SetParentAndAlign(stage, menuCommand.context as GameObject);
        Selection.activeGameObject = stage;
    }

    private static GameObject CreateStageInternal()
    {
        GameObject stage = new GameObject("Stage");
        stage.AddComponent<Stage>();

        var guitarModel = LoadModel<GameObject>(Path.Combine(ModelPath, "Guitar Playing.fbx"));
        if (guitarModel != null)
        {
            GameObject guitar = (GameObject)PrefabUtility.InstantiatePrefab(guitarModel, stage.transform);
            guitar.transform.localPosition = new Vector3(-0.8f, 0, -0.5f);
            guitar.transform.localRotation = Quaternion.Euler(0, 30f, 0);
        }

        var singingModel = LoadModel<GameObject>(Path.Combine(ModelPath, "Singing.fbx"));
        if (singingModel != null)
        {
            GameObject singer = (GameObject)PrefabUtility.InstantiatePrefab(singingModel, stage.transform);
            singer.transform.localPosition = new Vector3(0.8f, 0, -0.5f);
            singer.transform.localRotation = Quaternion.Euler(0, -30f, 0);
        }

        var floorModel = LoadModel<GameObject>(Path.Combine(ArcadePath, "floor.fbx"));
        if (floorModel != null)
        {
            GameObject stageFloor = (GameObject)PrefabUtility.InstantiatePrefab(floorModel, stage.transform);
            stageFloor.transform.localPosition = new Vector3(0, -0.1f, 0.3f);
            stageFloor.transform.localScale = Vector3.one * 2f;
        }

        return stage;
    }

    [MenuItem("GameObject/SimBar/Create Table Set", false, 14)]
    private static void CreateTableSet(MenuCommand menuCommand)
    {
        GameObject tablesParent = new GameObject("TableSet");
        GameObjectUtility.SetParentAndAlign(tablesParent, menuCommand.context as GameObject);
        CreateTableSetInternal(tablesParent.transform, 12f);
        Selection.activeGameObject = tablesParent;
    }

    private static void CreateTableSetInternal(Transform parent, float mapSize)
    {
        var tableModel = LoadModel<GameObject>(Path.Combine(ArcadePath, "air-hockey.fbx"));
        if (tableModel == null)
        {
            tableModel = LoadModel<GameObject>(Path.Combine(MarketPath, "display-bread.fbx"));
        }

        Vector3[] positions = {
            new Vector3(-2.5f, 0, -2.5f),
            new Vector3(2.5f, 0, -2.5f),
            new Vector3(-2.5f, 0, 2.5f),
            new Vector3(2.5f, 0, 2.5f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject table = new GameObject($"Table_{i + 1}");
            table.transform.SetParent(parent);
            table.transform.localPosition = positions[i];
            table.AddComponent<Table>();
            table.AddComponent<BoxCollider>();

            if (tableModel != null)
            {
                GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(tableModel, table.transform);
                model.transform.localPosition = Vector3.zero;
                model.transform.localScale = Vector3.one * 0.8f;
            }
        }
    }

    [MenuItem("GameObject/SimBar/Create Customer Spawn Point", false, 15)]
    private static void CreateSpawnPoint(MenuCommand menuCommand)
    {
        GameObject spawn = new GameObject("CustomerSpawnPoint");
        GameObjectUtility.SetParentAndAlign(spawn, menuCommand.context as GameObject);
        spawn.AddComponent<CustomerSpawner>();
        Selection.activeGameObject = spawn;
    }

    [MenuItem("GameObject/SimBar/Create Warm Light", false, 16)]
    private static void CreateWarmLight(MenuCommand menuCommand)
    {
        GameObject light = new GameObject("WarmLight");
        GameObjectUtility.SetParentAndAlign(light, menuCommand.context as GameObject);
        Light lt = light.AddComponent<Light>();
        lt.color = new Color(1f, 0.85f, 0.6f);
        lt.intensity = 1.2f;
        lt.range = 10f;
        lt.shadows = LightShadows.Soft;
        Selection.activeGameObject = light;
    }

    [MenuItem("GameObject/SimBar/Create Deco Columns", false, 17)]
    private static void CreateDecoColumns(MenuCommand menuCommand)
    {
        GameObject columnsParent = new GameObject("DecoColumns");
        GameObjectUtility.SetParentAndAlign(columnsParent, menuCommand.context as GameObject);
        CreateDecoColumnsInternal(columnsParent.transform);
        Selection.activeGameObject = columnsParent;
    }

    private static void CreateDecoColumnsInternal(Transform parent)
    {
        var columnModel = LoadModel<GameObject>(Path.Combine(MarketPath, "column.fbx"));
        if (columnModel == null)
        {
            columnModel = LoadModel<GameObject>(Path.Combine(ArcadePath, "column.fbx"));
        }

        if (columnModel != null)
        {
            Vector3[] positions = {
                new Vector3(-4.5f, 0, -4.5f), new Vector3(4.5f, 0, -4.5f),
                new Vector3(-4.5f, 0, 4.5f), new Vector3(4.5f, 0, 4.5f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject col = (GameObject)PrefabUtility.InstantiatePrefab(columnModel, parent);
                col.transform.localPosition = positions[i];
            }
        }
    }

    private static void CreateWarmLight(Transform parent, Vector3 localPos, float intensity, float range)
    {
        GameObject light = new GameObject("WarmLight");
        light.transform.SetParent(parent);
        light.transform.localPosition = localPos;
        Light lt = light.AddComponent<Light>();
        lt.type = LightType.Point;
        lt.color = new Color(1f, 0.85f, 0.6f);
        lt.intensity = intensity;
        lt.range = range;
        lt.shadows = LightShadows.Soft;
    }
}
