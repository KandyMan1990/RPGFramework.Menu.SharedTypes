using System.Runtime.InteropServices;

namespace RPGFramework.Menu.SharedTypes
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct MenuArgs
    {
        /// <summary>The menu to open, the hash of its name, as <c>MenuIds</c> names the framework's.</summary>
        public ulong MenuId { get; }

        /// <summary>
        /// What the menu is opened on, which each menu reads as it likes: a shop's name's hash for the Shop menu, a
        /// character's for name entry, an entry's or a category's for the Codex, a tutorial's for the menu that plays one; 0 for a
        /// menu that needs nothing.
        /// </summary>
        public ulong Argument { get; }

        public MenuArgs(ulong menuId, ulong argument = 0)
        {
            MenuId   = menuId;
            Argument = argument;
        }
    }
}
