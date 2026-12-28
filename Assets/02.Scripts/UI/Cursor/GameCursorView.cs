using Game.Common;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.UI
{
    // 운영체제 커서를 숨기고 그 자리에 그림을 그린다. 운영체제 커서로는 눌림과 회전을 부드럽게 이을 수 없다.
    public sealed class GameCursorView : SingletonBehaviour<GameCursorView>, IGameCursor
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private RectTransform _tip;
        [SerializeField] private CursorSkinView _pointer;
        [SerializeField] private CursorSkinView _roulette;
        [SerializeField] private BrowserCursorView _browserPointer;
        [SerializeField] private BrowserCursorView _browserRoulette;

        private CursorSkinView _shownSkin;
        private bool _isPressed;

        public void ShowPointer()
        {
            ShowSkin(_pointer);
        }

        public void ShowRoulette()
        {
            ShowSkin(_roulette);
        }

        protected override void Awake()
        {
            base.Awake();
            if (Instance != this)
            {
                enabled = false;
                return;
            }

            DontDestroyOnLoad(gameObject);
            _roulette.Hide();
            ShowPointer();
        }

        private void OnEnable()
        {
            Cursor.visible = false;
        }

        private void OnDisable()
        {
            Cursor.visible = true;
        }

        // 다른 창에 다녀오면 운영체제 커서가 다시 켜져 있을 수 있다.
        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus && enabled)
            {
                Cursor.visible = false;
            }
        }

        private void LateUpdate()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                _canvas.enabled = false;
                return;
            }

            // 마우스를 한 번도 움직이지 않았으면 위치가 (0, 0)으로 온다.
            Vector2 position = mouse.position.ReadValue();
            _canvas.enabled = position != Vector2.zero && PointerPresence.IsOverGame(position);
            _tip.position = new Vector3(Mathf.Round(position.x), Mathf.Round(position.y), 0f);
            FollowButton(mouse.leftButton.isPressed);
            BrowserCursorView browserCursor = _shownSkin == _pointer ? _browserPointer : _browserRoulette;
            browserCursor.Follow(position);
        }

        private void FollowButton(bool isPressed)
        {
            if (_isPressed == isPressed)
            {
                return;
            }

            _isPressed = isPressed;
            if (isPressed)
            {
                _shownSkin.Press();
            }
            else
            {
                _shownSkin.Release();
            }
        }

        private void ShowSkin(CursorSkinView skin)
        {
            // 게임이 꺼질 때는 커서가 먼저 파괴된 뒤에 화면들이 모양을 되돌려 달라고 할 수 있다.
            if (skin == null || _shownSkin == skin)
            {
                return;
            }

            if (_shownSkin != null)
            {
                _shownSkin.Hide();
            }

            _shownSkin = skin;
            _shownSkin.Show(_isPressed);
        }
    }
}
