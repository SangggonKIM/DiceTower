namespace Game.Network
{
    // IApiClient 구현체를 고르는 유일한 곳. 다른 코드는 구현 클래스 이름을 쓰지 않고 여기서 받은 IApiClient만 쓴다.
    // 전환: Project Settings > Player > Scripting Define Symbols에 USE_MOCK_API를 넣으면 Mock, 빼면 PlayFab.
    public static class ApiClientFactory
    {
        public static bool IsMock
        {
#if USE_MOCK_API
            get { return true; }
#else
            get { return false; }
#endif
        }

        public static IApiClient Create()
        {
#if USE_MOCK_API
            return new MockApiClient();
#else
            return new PlayFabApiClient();
#endif
        }
    }
}
