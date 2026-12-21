#if UNITY_EDITOR
using System.Collections.Generic;

namespace RPGFramework.Menu.SharedTypes
{
    /// <summary>The menus there are, for another module's editor to offer and check.</summary>
    public interface IMenuNames
    {
        /// <summary>Every menu declared with a name, a game's included, ordered by name.</summary>
        IReadOnlyList<string> Names { get; }

        /// <summary>What the menu of this name is opened on; false for a name no menu declares.</summary>
        bool TryGetArgument(string menu, out MenuArgumentType argument);
    }
}
#endif
