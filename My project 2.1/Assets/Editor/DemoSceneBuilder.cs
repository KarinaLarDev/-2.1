using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Tools > Build Demo Scene: плоскость с невидимыми стенами, кубы-преграды
/// и персонаж из BaseCharacter.unitypackage (сначала импортируйте пакет).
/// </summary>
public static class DemoSceneBuilder
{
    private const string CharacterPrefabPath = "Assets/Prefabs/Character.prefab";

    [MenuItem("Tools/Build Demo Scene")]
    public static void Build()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterPrefabPath);
        if (prefab == null)
        {
            EditorUtility.DisplayDialog("Нет префаба персонажа",
                "Сначала импортируйте BaseCharacter.unitypackage (Assets > Import Package > Custom Package).",
                "OK");
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Земля: Plane 10x10 * 3 = 30x30
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(3f, 1f, 3f);

        // Невидимые стены (только коллайдеры, без рендера)
        const float half = 15f;
        CreateWall("Wall_North", new Vector3(0f, 2.5f, half + 0.5f), new Vector3(2f * half + 2f, 5f, 1f));
        CreateWall("Wall_South", new Vector3(0f, 2.5f, -half - 0.5f), new Vector3(2f * half + 2f, 5f, 1f));
        CreateWall("Wall_East", new Vector3(half + 0.5f, 2.5f, 0f), new Vector3(1f, 5f, 2f * half + 2f));
        CreateWall("Wall_West", new Vector3(-half - 0.5f, 2.5f, 0f), new Vector3(1f, 5f, 2f * half + 2f));

        // Видимые кубы-преграды
        var obstacles = new GameObject("Obstacles");
        CreateCube(obstacles.transform, new Vector3(4f, 0.5f, 3f), new Vector3(1f, 1f, 1f));
        CreateCube(obstacles.transform, new Vector3(6f, 1f, 3f), new Vector3(2f, 2f, 2f));
        CreateCube(obstacles.transform, new Vector3(-5f, 0.75f, 5f), new Vector3(3f, 1.5f, 1f));
        CreateCube(obstacles.transform, new Vector3(-3f, 1f, -6f), new Vector3(2f, 2f, 4f));
        CreateCube(obstacles.transform, new Vector3(9f, 0.5f, -8f), new Vector3(5f, 1f, 1f));
        CreateCube(obstacles.transform, new Vector3(0f, 0.5f, 9f), new Vector3(1f, 1f, 1f));

        // Персонаж
        var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        player.name = "Character";
        player.transform.position = new Vector3(0f, 0.1f, 0f);

        var cc = player.GetComponent<CharacterController>();
        if (cc == null) cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.3f;
        cc.center = new Vector3(0f, 0.9f, 0f);

        if (player.GetComponent<CharacterMovement>() == null) player.AddComponent<CharacterMovement>();
        if (player.GetComponent<CharacterJump>() == null) player.AddComponent<CharacterJump>();

        // Камера следует за персонажем
        var cam = Camera.main;
        if (cam != null)
            cam.gameObject.AddComponent<CameraFollow>().target = player.transform;

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        Debug.Log("Сцена создана: Assets/Scenes/Main.unity. Нажмите Play.");
    }

    private static void CreateWall(string name, Vector3 pos, Vector3 size)
    {
        var wall = new GameObject(name);
        wall.transform.position = pos;
        wall.AddComponent<BoxCollider>().size = size;
    }

    private static void CreateCube(Transform parent, Vector3 pos, Vector3 scale)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Cube";
        cube.transform.SetParent(parent);
        cube.transform.position = pos;
        cube.transform.localScale = scale;
    }
}
