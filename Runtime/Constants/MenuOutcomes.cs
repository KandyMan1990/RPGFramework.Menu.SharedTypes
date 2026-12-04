namespace RPGFramework.Menu.SharedTypes.Constants
{
    /// <summary>What the menu tells Core happened as its last menu closes, for the game's module router to route.</summary>
    public static class MenuOutcomes
    {
        /// <summary>Closed, back to whatever it opened over.</summary>
        public const byte CLOSED = 1;

        /// <summary>A playthrough began or was loaded: the game goes to the module it is in.</summary>
        public const byte PLAYTHROUGH = 2;

        /// <summary>
        /// A battle, from the <c>BattleArgs</c> an item's effect stored: the menu and the module under it end, and the
        /// battle goes back to that module as it ends.
        /// </summary>
        public const byte START_BATTLE = 3;
    }
}
