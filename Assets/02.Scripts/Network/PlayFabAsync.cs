using System;
using System.Threading;
using System.Threading.Tasks;
using PlayFab;
using UnityEngine;

namespace Game.Network
{
    // PlayFab SDK는 콜백 방식이라, 호출부가 await로 ApiResult를 받아 성공 여부를 반드시 확인하게 바꾼다.
    // 타임아웃/재시도 대기는 Task.Delay 대신 실제 시간 기준 프레임 대기로 잰다:
    // WebGL에는 스레드 타이머가 없고, 히트스톱(timeScale 0)이나 배속 중에도 네트워크 시간은 그대로 흘러야 한다.
    public static class PlayFabAsync
    {
        public const float DefaultTimeoutSeconds = 10f;

        private const float RetryDelaySeconds = 1f;

        // maxRetries는 읽기 호출에만 0보다 크게 준다. 쓰기를 재시도하면 오래된 데이터로 덮어쓸 수 있다.
        public static async Task<ApiResult<TResult>> CallAsync<TRequest, TResult>(
            Action<TRequest, Action<TResult>, Action<PlayFabError>> api,
            TRequest request,
            int maxRetries,
            CancellationToken cancellationToken)
        {
            ApiResult<TResult> result = await CallOnceAsync(api, request, DefaultTimeoutSeconds, cancellationToken);

            for (int attempt = 0; attempt < maxRetries && IsRetryable(result.ErrorCode); attempt++)
            {
                await WaitRealtimeAsync(RetryDelaySeconds, cancellationToken);
                result = await CallOnceAsync(api, request, DefaultTimeoutSeconds, cancellationToken);
            }

            return result;
        }

        public static ApiErrorCode ToErrorCode(PlayFabError error)
        {
            if (error == null)
            {
                return ApiErrorCode.Unknown;
            }

            switch (error.Error)
            {
                case PlayFabErrorCode.ConnectionError:
                case PlayFabErrorCode.ServiceUnavailable:
                case PlayFabErrorCode.APIRequestLimitExceeded:
                    return ApiErrorCode.Network;
                case PlayFabErrorCode.InvalidUsernameOrPassword:
                case PlayFabErrorCode.InvalidEmailOrPassword:
                    return ApiErrorCode.InvalidCredentials;
                case PlayFabErrorCode.AccountNotFound:
                    return ApiErrorCode.AccountNotFound;
                case PlayFabErrorCode.UsernameNotAvailable:
                    return ApiErrorCode.UsernameTaken;
                case PlayFabErrorCode.EmailAddressNotAvailable:
                    return ApiErrorCode.EmailTaken;
                case PlayFabErrorCode.InvalidParams:
                case PlayFabErrorCode.InvalidUsername:
                case PlayFabErrorCode.InvalidEmailAddress:
                case PlayFabErrorCode.InvalidPassword:
                    return ApiErrorCode.InvalidInput;
                case PlayFabErrorCode.NotAuthenticated:
                    return ApiErrorCode.NotLoggedIn;
                default:
                    return ApiErrorCode.Unknown;
            }
        }

        private static async Task<ApiResult<TResult>> CallOnceAsync<TRequest, TResult>(
            Action<TRequest, Action<TResult>, Action<PlayFabError>> api,
            TRequest request,
            float timeoutSeconds,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // RunContinuationsAsynchronously를 쓰지 않는다: 이어지는 코드를 스레드풀로 넘기는데 WebGL에는 스레드가 없어 영영 실행되지 않는다.
            // 콜백 도중 재진입은 아래 await가 잡은 UnitySynchronizationContext가 다음 프레임으로 미뤄서 막는다.
            var completion = new TaskCompletionSource<ApiResult<TResult>>();

            try
            {
                api(
                    request,
                    result => completion.TrySetResult(ApiResult<TResult>.Ok(result)),
                    error => completion.TrySetResult(ApiResult<TResult>.Fail(ToErrorCode(error), error == null ? string.Empty : error.ErrorMessage)));
            }
            catch (PlayFabException exception)
            {
                // 로그인 전 호출, TitleId 미설정처럼 요청을 보내기도 전에 SDK가 거절한 경우
                ApiErrorCode code = exception.Code == PlayFabExceptionCode.NotLoggedIn ? ApiErrorCode.NotLoggedIn : ApiErrorCode.Unknown;
                return ApiResult<TResult>.Fail(code, exception.Message);
            }

            using (var timeoutCancel = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                Task timeout = WaitRealtimeAsync(timeoutSeconds, timeoutCancel.Token);
                Task finished = await Task.WhenAny(completion.Task, timeout);
                timeoutCancel.Cancel();

                if (finished == completion.Task)
                {
                    return await completion.Task;
                }

                cancellationToken.ThrowIfCancellationRequested();

                // 늦게 도착한 응답은 TrySetResult가 무시한다.
                return ApiResult<TResult>.Fail(ApiErrorCode.Timeout, $"{timeoutSeconds}초 안에 서버 응답이 없습니다.");
            }
        }

        private static bool IsRetryable(ApiErrorCode code)
        {
            return code == ApiErrorCode.Network || code == ApiErrorCode.Timeout;
        }

        private static async Task WaitRealtimeAsync(float seconds, CancellationToken cancellationToken)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < deadline)
            {
                await Awaitable.NextFrameAsync(cancellationToken);
            }
        }
    }
}
