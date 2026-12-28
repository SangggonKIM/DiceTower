using UnityEngine;

namespace Game.Common
{
    // 소리와 화면을 맞추는 시각·간격·음높이를 한 곳에 모은 에셋. 소리 하나의 타격·볼륨·피치는 각 SfxData에 있다.
    // 둘을 한 화면에서 고치려면 메뉴 DiceTower > SFX 테스트를 연다.
    [CreateAssetMenu(fileName = "sfx_sync_timings", menuName = "DiceTower/Audio/SFX Sync Timings")]
    public sealed class SfxSyncTimings : ScriptableObject
    {
        [SerializeField] private LuckySevenTimings _luckySeven = new LuckySevenTimings();
        [SerializeField] private LoginIrisTimings _loginIris = new LoginIrisTimings();
        [SerializeField] private SceneOpenTimings _sceneOpen = new SceneOpenTimings();
        [SerializeField] private RankUpTimings _rankUp = new RankUpTimings();
        [SerializeField] private FireworkTimings _firework = new FireworkTimings();
        [SerializeField] private GenesisRainTimings _genesisRain = new GenesisRainTimings();
        [SerializeField] private ItemSwapTimings _itemSwap = new ItemSwapTimings();
        [SerializeField] private ItemDrawTimings _itemDraw = new ItemDrawTimings();
        [SerializeField] private CodexNewTimings _codexNew = new CodexNewTimings();
        [SerializeField] private ScoreBonusTimings _scoreBonus = new ScoreBonusTimings();
        [Header("선물 상자")]
        [Tooltip("상자 여는 소리가 난 뒤 빛나는 소리가 날 때까지.")]
        [SerializeField, Min(0f)] private float _giftShineDelaySeconds = 0.1f;

        public LuckySevenTimings LuckySeven
        {
            get { return _luckySeven; }
        }

        public LoginIrisTimings LoginIris
        {
            get { return _loginIris; }
        }

        public SceneOpenTimings SceneOpen
        {
            get { return _sceneOpen; }
        }

        public RankUpTimings RankUp
        {
            get { return _rankUp; }
        }

        public FireworkTimings Firework
        {
            get { return _firework; }
        }

        public GenesisRainTimings GenesisRain
        {
            get { return _genesisRain; }
        }

        public ItemSwapTimings ItemSwap
        {
            get { return _itemSwap; }
        }

        public ItemDrawTimings ItemDraw
        {
            get { return _itemDraw; }
        }

        public CodexNewTimings CodexNew
        {
            get { return _codexNew; }
        }

        public ScoreBonusTimings ScoreBonus
        {
            get { return _scoreBonus; }
        }

        public float GiftShineDelaySeconds
        {
            get { return _giftShineDelaySeconds; }
        }
    }
}
