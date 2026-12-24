using System;
using Game.Data;

namespace Game.App
{
    // GameState에 치트 전용 메서드를 늘리지 않으려고, 저장 데이터를 고친 뒤 GameScene을 다시 연다.
    public sealed class SaveEditCheat : ITestCheat
    {
        private readonly Action<SaveData, GameTables> _editSave;

        public SaveEditCheat(string label, Action<SaveData, GameTables> editSave)
        {
            Label = label;
            _editSave = editSave;
        }

        public string Label { get; }

        public void Apply(ITestGameSession session)
        {
            SaveData saveData = session.State.ToSaveData();
            _editSave(saveData, session.Tables);
            session.RestartWith(saveData);
        }
    }
}
