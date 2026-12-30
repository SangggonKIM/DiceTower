namespace Game.Outgame.Auth
{
    // 이 기기의 게스트 번호. 저장된 번호가 없으면 빈 문자열.
    public interface IGuestIdRepository
    {
        string LoadGuestId();

        void SaveGuestId(string guestId);
    }
}
