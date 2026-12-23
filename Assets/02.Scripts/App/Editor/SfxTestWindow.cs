using System;
using Game.Common;
using Game.Effects;
using UnityEditor;
using UnityEngine;

namespace Game.App
{
    // P2 효과음을 하나씩 또는 이어서 들어 보고, 타격·볼륨·피치·간격을 바로 고치는 개발용 창. Editor 폴더라 빌드에는 들어가지 않는다.
    // 고친 값은 에셋에 저장되므로 Play 모드를 끝내도 남는다.
    public sealed class SfxTestWindow : EditorWindow
    {
        private const string MenuPath = "DiceTower/SFX 테스트";
        private const float NameWidth = 170f;
        private const float ButtonWidth = 64f;
        private const float ValueWidth = 56f;
        private const int RapidCount = 20;
        private const float RapidGapSeconds = 0.05f;

        private readonly SfxTestAssets _assets = new SfxTestAssets();
        private readonly SfxTestScenes _scenes = new SfxTestScenes();
        private SfxTestSequences _sequences;
        private Editor _timingsEditor;
        private Vector2 _scroll;
        private int _rankUpCount = 6;
        private int _fireworkCount = 8;
        private int _freeDiceCount = 10;

        [MenuItem(MenuPath)]
        private static void Open()
        {
            GetWindow<SfxTestWindow>("SFX 테스트").minSize = new Vector2(560f, 480f);
        }

        private void OnEnable()
        {
            _sequences = new SfxTestSequences(_assets);
        }

        private void OnDisable()
        {
            _sequences.StopAll();
            DestroyImmediate(_timingsEditor);
        }

        // Play 상태나 씬이 바뀌면 누를 수 있는 버튼도 바뀐다.
        private void OnInspectorUpdate()
        {
            Repaint();
        }

        private void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            DrawPlayModeGuide();
            using (new EditorGUI.DisabledScope(!CanPlay))
            {
                DrawSequenceButtons();
                DrawSceneButtons();
            }

            DrawSfxRows();
            DrawTimings();
            EditorGUILayout.EndScrollView();
        }

        private static bool CanPlay
        {
            get { return EditorApplication.isPlaying && AudioManager.Instance != null; }
        }

        private static void DrawPlayModeGuide()
        {
            if (CanPlay)
            {
                return;
            }

            EditorGUILayout.HelpBox("소리는 게임의 AudioManager로 내므로 Play 모드에서만 들을 수 있습니다. 값은 지금도 고칠 수 있습니다.", MessageType.Info);
            if (!EditorApplication.isPlaying && GUILayout.Button("Play 시작"))
            {
                EditorApplication.EnterPlaymode();
            }
        }

        private void DrawSequenceButtons()
        {
            EditorGUILayout.LabelField("이어서 듣기 (소리만)", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                DrawButton("777", () => _sequences.PlayLuckySeven(AudioManager.Instance));
                DrawButton("뚜껑 열림 → 777", () => _sequences.PlayLidThenLuckySeven(AudioManager.Instance));
                DrawButton("획득 카드 + NEW", () => _sequences.PlayItemGetWithNew(AudioManager.Instance));
                DrawButton("아이템 버리기", () => _sequences.PlayItemDiscard(AudioManager.Instance));
                DrawButton("공짜 주사위 1개", () => _sequences.PlaySingleFreeDie(AudioManager.Instance));
            }

            DrawCountedButton(ref _rankUpCount, "연속 승급", count => _sequences.PlayRankUps(AudioManager.Instance, count));
            DrawCountedButton(ref _fireworkCount, "연속 폭죽", count => _sequences.PlayFireworks(AudioManager.Instance, count));
        }

        private void DrawSceneButtons()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("화면까지 보기", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(!CanPlay || !SfxTestScenes.IsLoginScreenOpen))
            {
                DrawButton("로그인 화면: 연기 → 뚜껑 → 777 → 돌아오기", () => _scenes.PlayLoginCinematic(_assets));
            }

            using (new EditorGUI.DisabledScope(!CanPlay || !SfxTestScenes.IsGameScreenOpen))
            {
                DrawCountedButton(ref _rankUpCount, "게임 화면: 연속 승급", SfxTestScenes.PlayRankUps);
                DrawCountedButton(ref _fireworkCount, "게임 화면: 연속 폭죽", SfxTestScenes.PlayFireworks);
                DrawCountedButton(ref _freeDiceCount, "게임 화면: 공짜 주사위 (실제로 늘어남)", SfxTestScenes.AddFreeDice);
            }
        }

        private void DrawSfxRows()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("하나씩 듣기", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("이름", GUILayout.Width(NameWidth));
                GUILayout.Space((ButtonWidth * 3f) + 12f);
                GUILayout.Label("타격(초)", GUILayout.Width(ValueWidth));
                GUILayout.Label("볼륨", GUILayout.Width(ValueWidth));
                GUILayout.Label("피치", GUILayout.Width(ValueWidth));
            }

            foreach (string sfxId in SfxTestAssets.SfxIds)
            {
                DrawSfxRow(sfxId, _assets.FindSfx(sfxId));
            }
        }

        private void DrawSfxRow(string sfxId, SfxData sfx)
        {
            if (sfx == null)
            {
                EditorGUILayout.HelpBox(sfxId + " 에셋이 없습니다.", MessageType.Error);
                return;
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(sfxId, EditorStyles.label, GUILayout.Width(NameWidth)))
                {
                    EditorGUIUtility.PingObject(sfx);
                }

                using (new EditorGUI.DisabledScope(!CanPlay))
                {
                    DrawButton("재생", () => AudioManager.Instance.PlaySfx(sfx), GUILayout.Width(ButtonWidth));
                    DrawButton("타격부터", () => AudioManager.Instance.PlaySfxFromHit(sfx), GUILayout.Width(ButtonWidth));
                    DrawButton("연타", () => _sequences.PlayRapidly(AudioManager.Instance, sfx, RapidCount, RapidGapSeconds), GUILayout.Width(ButtonWidth));
                }

                using (var serializedSfx = new SerializedObject(sfx))
                {
                    DrawValue(serializedSfx, "_hitSeconds");
                    DrawValue(serializedSfx, "_volume");
                    DrawValue(serializedSfx, "_pitch");
                    serializedSfx.ApplyModifiedProperties();
                }
            }
        }

        private static void DrawValue(SerializedObject serializedSfx, string propertyName)
        {
            SerializedProperty property = serializedSfx.FindProperty(propertyName);
            property.floatValue = EditorGUILayout.DelayedFloatField(property.floatValue, GUILayout.Width(ValueWidth));
        }

        private void DrawTimings()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("간격·음높이 (sfx_sync_timings)", EditorStyles.boldLabel);
            if (_assets.SyncTimings == null)
            {
                EditorGUILayout.HelpBox("sfx_sync_timings 에셋이 없습니다.", MessageType.Error);
                return;
            }

            Editor.CreateCachedEditor(_assets.SyncTimings, null, ref _timingsEditor);
            _timingsEditor.OnInspectorGUI();
        }

        private static void DrawCountedButton(ref int count, string label, Action<int> play)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                count = Mathf.Max(1, EditorGUILayout.IntField(count, GUILayout.Width(ValueWidth)));
                if (GUILayout.Button(label))
                {
                    play(count);
                }
            }
        }

        private static void DrawButton(string label, Action play, params GUILayoutOption[] options)
        {
            if (GUILayout.Button(label, options))
            {
                play();
            }
        }
    }
}
