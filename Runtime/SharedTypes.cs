using System.Threading.Tasks;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Menu.SharedTypes
{
    /// <summary>
    /// The menu module, as Core resolves it: a stack of menus, the top one shown and taking input, faded between as
    /// each opens and closes.
    /// </summary>
    public interface IMenuModule : IModule
    {
        /// <summary>
        /// Opens the menu named by <paramref name="menuId" />, the hash of its name — one of <c>MenuIds</c>, or a game's
        /// own — over the one on top, which is suspended under it.
        /// </summary>
        Task PushMenu(ulong menuId);

        /// <summary>
        /// Closes the menu on top and resumes the one under it; closing the last leaves the menu module.
        /// </summary>
        Task PopMenu();

        /// <summary>
        /// Asks the menu module to leave with <paramref name="outcome" />, one of <c>MenuOutcomes</c>, for the game's
        /// module router to route.
        /// </summary>
        /// <remarks>
        /// Call this instead of requesting the change directly. A menu that requests one while it is still
        /// entering or resuming would be torn down mid-lifecycle — its UI destroyed underneath it and its
        /// localisation sheets unloaded and then reloaded over the incoming module's. The menu module holds
        /// the request until the menu has finished coming back up, then acts on it.
        /// </remarks>
        void RequestModuleChange(byte outcome);

        /// <summary>
        /// Leaves the menu module with <paramref name="outcome" />, one of <c>MenuOutcomes</c>, for the game's module
        /// router to route, with the screen uncovered: every menu closes under the menu's cover, which is revealed onto the
        /// module beneath before the menu module leaves, so the change that follows plays a cover of its own, as a battle's
        /// does. Input is off from the moment it is called. A load leaves covered instead, through
        /// <see cref="RequestModuleChange" />.
        /// </summary>
        Task LeaveUncovered(byte outcome);
    }
}
