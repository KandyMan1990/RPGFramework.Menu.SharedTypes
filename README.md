# RPGFramework.Menu.SharedTypes

What other modules need to open the menus, without depending on the Menu package itself.

Requires Unity 6000.7 or newer, RPGFramework.Core.SharedTypes and RPGFramework.Hashing.

- **`IMenuModule`**: the menu module, which keeps a stack of open menus. `PushMenu` opens one over the current one, by
  its id, and `PopMenu` closes it. A menu that wants to leave for another module calls `RequestModuleChange` with one of
  `MenuOutcomes` rather than asking Core directly, so the menu module can finish bringing the menus back up before it
  goes. `LeaveUncovered` leaves instead with the screen uncovered, every menu closed under the menu's cover and that
  cover revealed onto the module beneath, so the change that follows plays a cover of its own, as a battle's does.
- **`MenuConstants.MODULE_ID`**: its module id, 1.
- **`MenuOutcomes`**: what the menu tells Core as its last menu closes, for the game's module router: `CLOSED`, back
  to what it opened over, `PLAYTHROUGH`, a game begun or loaded, or `START_BATTLE`, a battle from the `BattleArgs` an
  item's effect stored, which ends the menu and the module under it and goes back to that module as it ends.
- **`MenuIds`**: the framework's menus, each the hash of its name — `Begin`, `Config`, `Language`, `Controls`, `Party`,
  `Save`, `Load`, `Status`, `Item`, `Magic`, `Equip`, `Shop`, `PartySelect`, `NameEntry` and `Codex` — with the names
  themselves, `MenuIds.PARTY` and so on. A game's own menu is named the same way, by its name's hash, and added to the
  Menu package's menu database. `Tutorial` has no screen: it plays the tutorial its argument names on the menu that opens.
- **`MenuArgs`** and **`IMenuArgsStore`**: a menu to open and what it is opened on, for a menu that takes something:
  the Shop menu's is the hash of its shop's name, name entry's of its character's, a tutorial's of its own. Whatever opens a menu sets
  it: another module, as it opens the menu module on that menu, or a menu, just before it pushes another. The menu
  opened reads it as it enters. Your global installer binds the store to the Menu package's `MenuArgsStore`.

```csharp
// Another module, opening the menu module on the party menu, or on a shop.
menuArgsStore.Set(new MenuArgs(MenuIds.Party));
menuArgsStore.Set(new MenuArgs(MenuIds.Shop, Fnv1a64.Hash("GeneralStore")));

// A menu of your own, opening the Shop menu on a shop over itself.
m_ArgsStore.Set(new MenuArgs(MenuIds.Shop, Fnv1a64.Hash("GeneralStore")));
m_MenuModule.PushMenu(MenuIds.Shop).FireAndForget();
```

- **`MenuArgumentType`**: what a menu is opened on — `None`, `Number`, `Character`, `Shop` or `CodexEntry`, an entry or a
  category of the codex, or nothing — which it declares with its name in the Menu package
  (`[MenuName(MenuIds.SHOP, MenuArgumentType.Shop)]`).
- **`IMenuNames`** and **`IOpenedMenuNames`**, in the editor only: every declared menu and what it is opened on, which
  the Menu package's editor lists for another module's editor to offer; and the menus another module opens by name,
  which that module's editor lists so the Menu package's checks ask a layout of each. **`ITutorialNames`** lists every
  tutorial the same way. An editor finds the other's implementation by type, with no reference to its package.

## Installation

Add these lines to the `dependencies` in your project's `Packages/manifest.json`: the package's own line, and one for
every framework package it uses, each at its release. Unity's Package Manager fetches a git package's dependencies only
from a registry, never from their repositories, so they must be listed too. If another package's list has already added
a line, it is the same line.

```json
"com.rpgframework.core.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Core.SharedTypes.git#v0.4.0",
"com.rpgframework.hashing": "https://github.com/KandyMan1990/RPGFramework.Hashing.git#v3.0.0",
"com.rpgframework.menu.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Menu.SharedTypes.git#v0.7.0"
```
