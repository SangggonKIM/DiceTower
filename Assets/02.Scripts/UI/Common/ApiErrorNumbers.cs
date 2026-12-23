using Game.Network;

namespace Game.UI
{
    // 플레이어가 익숙한 HTTP 상태 번호에 맞춘다. 로그인 연출의 주사위 3개에 한 자리씩 나오므로 항상 세 자리여야 한다.
    public static class ApiErrorNumbers
    {
        public static int NumberOf(ApiErrorCode errorCode)
        {
            switch (errorCode)
            {
                case ApiErrorCode.Network:
                    return 503;
                case ApiErrorCode.Timeout:
                    return 408;
                case ApiErrorCode.InvalidCredentials:
                    return 401;
                case ApiErrorCode.AccountNotFound:
                    return 404;
                case ApiErrorCode.UsernameTaken:
                case ApiErrorCode.EmailTaken:
                    return 409;
                case ApiErrorCode.InvalidInput:
                    return 400;
                case ApiErrorCode.NotLoggedIn:
                    return 403;
                case ApiErrorCode.DataNotFound:
                    return 410;
                case ApiErrorCode.InvalidData:
                    return 422;
                default:
                    return 500;
            }
        }
    }
}
