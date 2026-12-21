namespace RPGFramework.Menu.SharedTypes.Stores
{
    /// <summary>
    /// The menu opened on something, and what it is opened on: set by whatever opens it — another module, as it opens the
    /// menu module, or a menu, before it pushes another — and read by that menu as it enters.
    /// </summary>
    public interface IMenuArgsStore
    {
        /// <summary>The menu opened last on something, or the menu module's first.</summary>
        MenuArgs Args { get; }

        /// <summary>Sets the menu to open and what it is opened on.</summary>
        void Set(MenuArgs args);
    }
}
