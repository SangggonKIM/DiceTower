namespace Game.Network
{
    // 백엔드(PlayFab/Mock)별 에러를 이 코드로 통일해야 UI가 구현체를 몰라도 메시지를 고를 수 있다.
    public enum ApiErrorCode
    {
        None = 0,
        Network,
        Timeout,
        InvalidCredentials,
        AccountNotFound,
        UsernameTaken,
        EmailTaken,
        InvalidInput,
        NotLoggedIn,
        DataNotFound,
        InvalidData,
        Unknown,
    }
}
