#if UNITY_EDITOR
using System.Collections.Generic;

namespace RPGFramework.Menu.SharedTypes
{
    /// <summary>The tutorials there are, for another module's editor to offer and check.</summary>
    public interface ITutorialNames
    {
        /// <summary>Every tutorial in the project's Tutorial Database, each once, ordered by name.</summary>
        IReadOnlyList<string> Names { get; }
    }
}
#endif
