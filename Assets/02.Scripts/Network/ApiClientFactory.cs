namespace Game.Network
{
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
