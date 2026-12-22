using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.App
{
    // GameScene을 연 채로 Play해도 로그인·테이블·유저 데이터를 거치도록, Play는 항상 빌드 0번 씬(LoginScene)에서 시작한다.
    [InitializeOnLoad]
    public static class BootScenePlayModeStarter
    {
        private const int BootSceneBuildIndex = 0;

        static BootScenePlayModeStarter()
        {
            EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;
            if (buildScenes.Length <= BootSceneBuildIndex)
            {
                Debug.LogWarning("Build Settings에 씬이 없어 Play 시작 씬을 지정하지 못했습니다.");
                return;
            }

            string bootScenePath = buildScenes[BootSceneBuildIndex].path;
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(bootScenePath);
        }
    }
}
