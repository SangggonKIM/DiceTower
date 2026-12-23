using Game.Network;

namespace Game.UI
{
    public static class ApiErrorMessages
    {
        public static string ToNumberedPlayerMessage(ApiErrorCode errorCode)
        {
            return $"{ToPlayerMessage(errorCode)} ({ApiErrorNumbers.NumberOf(errorCode)})";
        }

        private static string ToPlayerMessage(ApiErrorCode errorCode)
        {
            switch (errorCode)
            {
                case ApiErrorCode.Network:
                    return "서버에 연결할 수 없습니다.\n네트워크를 확인해 주세요.";
                case ApiErrorCode.Timeout:
                    return "서버 응답이 늦습니다.\n잠시 후 다시 시도해 주세요.";
                case ApiErrorCode.InvalidCredentials:
                    return "비밀번호가 맞지 않습니다.";
                case ApiErrorCode.AccountNotFound:
                    return "존재하지 않는 계정입니다.";
                case ApiErrorCode.UsernameTaken:
                    return "이미 사용 중인 이름입니다.";
                case ApiErrorCode.EmailTaken:
                    return "이미 사용 중인 이메일입니다.";
                case ApiErrorCode.InvalidInput:
                    return "이메일 또는 비밀번호 형식을 확인해 주세요.";
                case ApiErrorCode.NotLoggedIn:
                    return "로그인이 필요합니다.";
                case ApiErrorCode.DataNotFound:
                    return "게임 데이터를 찾을 수 없습니다.";
                case ApiErrorCode.InvalidData:
                    return "게임 데이터가 올바르지 않습니다.";
                default:
                    return "알 수 없는 오류가 발생했습니다.";
            }
        }
    }
}
