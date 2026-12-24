using System.Collections.Generic;

namespace Game.App
{
    public sealed class TestCheatGroup
    {
        public TestCheatGroup(string title, params ITestCheat[] cheats)
        {
            Title = title;
            Cheats = cheats;
        }

        public string Title { get; }

        public IReadOnlyList<ITestCheat> Cheats { get; }
    }
}
