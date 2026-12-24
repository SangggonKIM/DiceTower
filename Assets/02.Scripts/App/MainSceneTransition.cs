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
            // 로딩 씬을 연 프레임은 길다. 그 뒤에 켜야 브라운관이 켜지는 모습이 건너뛰어지지 않는다.
            yield return WaitForSmoothFrames();
            loadingScreen.TurnOn();
            yield return new WaitForSecondsRealtime(loadingScreen.TurnOnSeconds);

            // 게임 씬을 읽기 시작하면 화면이 잠깐 멈춘다. 다 켜진 화면에서 읽고, 다시 매끄러워지면 볼거리를 첫 장부터 넘긴다.
            // 또 sceneLoaded 안에서 바로 읽으면 LoadScene이 끝나지 않은 로드까지 마무리해 버려서 allowSceneActivation이 무시된다.
            AsyncOperation mainSceneLoading = SceneManager.LoadSceneAsync(GameSceneComposer.SceneName);
            mainSceneLoading.allowSceneActivation = false;
            yield return WaitForSmoothFrames();
            loadingScreen.StartShow();

            float leaveSeconds = Mathf.Max(_titleBgm.FadeOutSeconds, loadingScreen.TurnOffSeconds);
            float leaveTime = Time.realtimeSinceStartup + loadingScreen.TotalSeconds - loadingScreen.TurnOnSeconds - leaveSeconds;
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

        // 씬의 처음 몇 프레임은 초기화로 길다. 그때 켜거나 열면 연출이 건너뛰어지고 소리와도 어긋난다.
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
