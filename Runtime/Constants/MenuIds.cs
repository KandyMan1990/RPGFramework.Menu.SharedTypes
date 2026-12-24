using RPGFramework.Hashing;

namespace RPGFramework.Menu.SharedTypes.Constants
{
    /// <summary>
    /// The framework's menus, each the hash of its name: what <see cref="MenuArgs" /> and
    /// <see cref="IMenuModule.PushMenu" /> take, and the name the menu UI provider holds its layout under. A game names its
    /// own menus the same way, and adds them to the menu database in its menu scene's installer.
    /// </summary>
    public static class MenuIds
    {
        /// <summary>The name of the title menu: New Game, Load Game, Settings and Quit.</summary>
        public const string BEGIN = "Begin";

        /// <summary>The name of the Config menu: language, volumes and message speeds.</summary>
        public const string CONFIG = "Config";

        /// <summary>The name of the Language menu.</summary>
        public const string LANGUAGE = "Language";

        /// <summary>The name of the Controls page, opened from Config.</summary>
        public const string CONTROLS = "Controls";

        /// <summary>The name of the party menu, opened from the field.</summary>
        public const string PARTY = "Party";

        /// <summary>The name of the Save menu.</summary>
        public const string SAVE = "Save";

        /// <summary>The name of the Load menu.</summary>
        public const string LOAD = "Load";

        /// <summary>The name of the Status menu: one party member's values, from the party menu.</summary>
        public const string STATUS = "Status";

        /// <summary>The name of the Item menu: the party's items, from the party menu.</summary>
        public const string ITEM = "Item";

        /// <summary>The name of the Magic menu: a party member's spells, from the party menu.</summary>
        public const string MAGIC = "Magic";

        /// <summary>The name of the Equip menu: what a party member wears, from the party menu.</summary>
        public const string EQUIP = "Equip";

        /// <summary>The name of the Shop menu: buying and selling in the shop its argument names.</summary>
        public const string SHOP = "Shop";

        /// <summary>The name of party select: who is in the party, from the party menu or opened alone by a field.</summary>
        public const string PARTY_SELECT = "PartySelect";

        /// <summary>The name of name entry: the player chooses the name of the character its argument names.</summary>
        public const string NAME_ENTRY = "NameEntry";

        /// <summary>The name of the Codex menu: the journal, the quest log, the bestiary, each a category of the codex.</summary>
        public const string CODEX = "Codex";

        /// <summary>
        /// The name of the menu with no screen of its own that plays a tutorial, the one its argument names, through the menus
        /// it opens. It has no layout, so no entry of one opens it: whatever does sets <see cref="MenuArgs" /> and pushes it.
        /// </summary>
        public const string TUTORIAL = "Tutorial";

        public static readonly ulong Begin = Fnv1a64.Hash(BEGIN);

        public static readonly ulong Config = Fnv1a64.Hash(CONFIG);

        public static readonly ulong Language = Fnv1a64.Hash(LANGUAGE);

        public static readonly ulong Controls = Fnv1a64.Hash(CONTROLS);

        public static readonly ulong Party = Fnv1a64.Hash(PARTY);

        public static readonly ulong Save = Fnv1a64.Hash(SAVE);

        public static readonly ulong Load = Fnv1a64.Hash(LOAD);

        public static readonly ulong Status = Fnv1a64.Hash(STATUS);

        public static readonly ulong Item = Fnv1a64.Hash(ITEM);

        public static readonly ulong Magic = Fnv1a64.Hash(MAGIC);

        public static readonly ulong Equip = Fnv1a64.Hash(EQUIP);

        public static readonly ulong Shop = Fnv1a64.Hash(SHOP);

        public static readonly ulong PartySelect = Fnv1a64.Hash(PARTY_SELECT);

        public static readonly ulong NameEntry = Fnv1a64.Hash(NAME_ENTRY);

        public static readonly ulong Codex = Fnv1a64.Hash(CODEX);

        public static readonly ulong Tutorial = Fnv1a64.Hash(TUTORIAL);
    }
}
