namespace RPGFramework.Menu.SharedTypes
{
    /// <summary>
    /// What a menu is opened on, as it declares with its name: what whatever opens it gives as
    /// <see cref="MenuArgs.Argument" />, so the editor offers the right value and refuses a wrong one.
    /// </summary>
    public enum MenuArgumentType
    {
        /// <summary>Nothing: the menu reads no argument, which is 0.</summary>
        None,

        /// <summary>A number of the game's own, as it is written.</summary>
        Number,

        /// <summary>A character of the Character Database, by the hash of its name.</summary>
        Character,

        /// <summary>A shop of the shop database, by the hash of its name.</summary>
        Shop,

        /// <summary>An entry or a category of the codex, by the hash of its name, or nothing, which is 0.</summary>
        CodexEntry
    }
}
