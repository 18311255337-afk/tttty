using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public static class PrototypeSceneBuilder
{
    [MenuItem("闪击波兰原型/创建可玩场景")]
    public static void CreatePlayableScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.backgroundColor = new Color(0.07f, 0.09f, 0.1f);
        camera.transform.position = new Vector3(9.7f, 4.75f, -10f);
        camera.orthographicSize = 6.2f;

        GameObject systems = new GameObject("GameSystems");
        systems.AddComponent<GameManager>();
        systems.AddComponent<GridManager>();
        systems.AddComponent<UnitManager>();
        systems.AddComponent<Pathfinding>();
        systems.AddComponent<CombatSystem>();
        systems.AddComponent<InputController>();
        systems.AddComponent<AIController>();
        systems.AddComponent<UIManager>();
        systems.AddComponent<GeneralManager>();

        GameObject eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<StandaloneInputModule>();

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
        {
            AssetDatabase.CreateFolder("Assets", "Scenes");
        }

        string scenePath = "Assets/Scenes/BlitzPolandPrototype.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        Selection.activeGameObject = systems;

        EditorUtility.DisplayDialog(
            "闪击波兰原型",
            "可玩场景已创建：" + scenePath + "。点击 Play 即可测试。",
            "确定"
        );
    }
}
