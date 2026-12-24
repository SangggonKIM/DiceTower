using System.Collections;
using Game.Common;
using Game.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.App
{
    // 로딩 화면을 정해진 시간만큼 보여 주는 동안 게임 씬을 미리 읽고, 검은 막 뒤에서 씬을 바꾼 다음 원을 연다.
    public sealed class MainSceneTransition
    {
        // allowSceneActivation이 false면 로딩은 여기서 멈춰 기다린다.
        private const float SceneReadyProgress = 0.9f;
        private const float SmoothFrameSeconds = 0.1f;
        private const int SmoothFrameCount = 2;
        private const int MaxSettleFrames = 30;

        private readonly IBgmPlayer _bgmPlayer;
        private readonly BgmData _titleBgm;
        private readonly SceneOpeningView _sceneOpeningView;

        public MainSceneTransition(IBgmPlayer bgmPlayer, BgmData titleBgm, SceneOpeningView sceneOpeningView)
        {
            _bgmPlayer = bgmPlayer;
            _titleBgm = titleBgm;
            _sceneOpeningView = sceneOpeningView;
        }

        public IEnumerator OpenMainScene(LoadingScreenView loadingScreen)
        {
            float startTime = Time.realtimeSinceStartup;
            loadingScreen.TurnOn();
            // sceneLoaded 안에서 바로 부르면 LoadScene이 끝나지 않은 로드까지 마무리해 버려서 allowSceneActivation이 무시된다. 한 프레임 뒤에 시작한다.
            yield return null;
            AsyncOperation mainSceneLoading = SceneManager.LoadSceneAsync(GameSceneComposer.SceneName);
            mainSceneLoading.allowSceneActivation = false;

            float leaveSeconds = Mathf.Max(_titleBgm.FadeOutSeconds, loadingScreen.TurnOffSeconds);
            float leaveTime = startTime + loadingScreen.TotalSeconds - leaveSeconds;
            while (mainSceneLoading.progress < SceneReadyProgress || Time.realtimeSinceStartup < leaveTime)
            {
                yield return null;
            }

            _bgmPlayer.StopBgm();
            yield return new WaitForSecondsRealtime(leaveSeconds - loadingScreen.TurnOffSeconds);
            loadingScreen.TurnOff();
            yield return new WaitForSecondsRealtime(loadingScreen.TurnOffSeconds);

            _sceneOpeningView.CoverScreen();
            mainSceneLoading.allowSceneActivation = true;
            yield return mainSceneLoading;
            yield return WaitForSmoothFrames();
            _sceneOpeningView.OpenScreen();
        }

        // 게임 씬의 처음 몇 프레임은 초기화로 길다. 그때 열면 원이 건너뛰며 커지고 소리와도 어긋난다.
        private static IEnumerator WaitForSmoothFrames()
        {
            int smoothFrames = 0;
            for (int frame = 0; frame < MaxSettleFrames && smoothFrames < SmoothFrameCount; frame++)
            {
                yield return null;
                smoothFrames = Time.unscaledDeltaTime < SmoothFrameSeconds ? smoothFrames + 1 : 0;
            }
        }
    }
}
