#if UNITY_EDITOR
using System.Collections.Generic;

namespace RPGFramework.Menu.SharedTypes
{
    /// <summary>
    /// The menus another module opens by name, as its editor finds them in its content, so the menus' editor asks for a
    /// layout for each and for no menu nothing opens.
    /// </summary>
    public interface IOpenedMenuNames
    {
        /// <summary>The name of every menu it opens.</summary>
        IReadOnlyList<string> Names { get; }
    }
}
#endif
