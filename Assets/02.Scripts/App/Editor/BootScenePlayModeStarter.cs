using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.App
{
    // GameScene을 연 채로 Play해도 로그인·테이블·유저 데이터를 거치도록, Play는 항상 빌드 0번 씬(LoginScene)에서 시작한다.
    // 로그인 없이 도는 TestGameScene만 예외로, 열려 있으면 그 씬에서 바로 시작한다.
    [InitializeOnLoad]
    public static class BootScenePlayModeStarter
    {
        private const int BootSceneBuildIndex = 0;
        private const string TestGameSceneName = "TestGameScene";

        static BootScenePlayModeStarter()
        {
            EditorSceneManager.activeSceneChangedInEditMode += ChooseStartSceneByOpenedScene;
            EditorApplication.playModeStateChanged += ChooseStartSceneAfterPlay;
            // 에디터를 막 켰을 때는 열려 있던 씬이 아직 복원되지 않았다.
            EditorApplication.delayCall += ChooseStartScene;
        }

        private static void ChooseStartSceneByOpenedScene(Scene closedScene, Scene openedScene)
        {
            ChooseStartScene();
        }

        private static void ChooseStartSceneAfterPlay(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredEditMode)
            {
                ChooseStartScene();
            }
        }

        private static void ChooseStartScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            bool isTestGameSceneOpen = SceneManager.GetActiveScene().name == TestGameSceneName;
            EditorSceneManager.playModeStartScene = isTestGameSceneOpen ? null : LoadBootScene();
        }

        private static SceneAsset LoadBootScene()
        {
            EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;
            if (buildScenes.Length <= BootSceneBuildIndex)
            {
                Debug.LogWarning("Build Settings에 씬이 없어 Play 시작 씬을 지정하지 못했습니다.");
                return null;
            }

            return AssetDatabase.LoadAssetAtPath<SceneAsset>(buildScenes[BootSceneBuildIndex].path);
        }
    }
}
