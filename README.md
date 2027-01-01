Game Update Unity Package
===

## Description
This package contains the game update popup. It checks the current marketplace for a newer version and asks Firebase Remote Config for the minimum version. When the installed version is below it, the update is forced: Continue is hidden and Back does nothing. Update Now opens the store page. The package loads its config at start and sends its own analytics: `Update:Show`, `Update:Now` and `Update:Later` in GameAnalytics; event `Update` with `Show`, `Now` or `Later` = `1` in Firebase and AppMetrica.

## How to use
First, to fix Git Dependencies, copy the link below and add it to your project via Unity Package Manager: [Installing from a Git URL](https://docs.unity3d.com/Manual/upm-ui-giturl.html)
```
https://github.com/sajadimn/noname-oneup-upm-git-dependency-resolver.git
```
Then, copy the link below and add it to your project via Unity Package Manager: [Installing from a Git URL](https://docs.unity3d.com/Manual/upm-ui-giturl.html)
```
https://github.com/sajadimn/noname-oneup-game-update.git
```

## Dependencies
Required: `noname-oneup-singleton`, `noname-oneup-event-manager`, `noname-oneup-page-manager`, `noname-oneup-utility`, `noname-oneup-localization`, `noname-oneup-dotween`, `noname-oneup-marketplace`, `noname-oneup-analytics` (it installs Firebase Remote Config), `com.unity.localization`, `com.unity.ugui`. Without Firebase (`ONEUP_FIREBASE`, set by the Analytics package) the package still compiles and every update is optional.

## Setup
On import (or with `OneUp/Game Update/Setup`) the package adds only what the project does not have yet, and never overwrites a file:
1. Its art, `UpdateAtlas` and the button animation into `Assets/Settings/GameUpdate/Sprites` and `Assets/Settings/GameUpdate/Animations`, with their import settings.
2. The `Update` prefab into `Assets/Settings/GameUpdate/Prefabs/Resources/PopUps`, so `PageManager` opens it as `Update`.
3. `UpdateConfigs` into `Assets/Settings/GameUpdate/Resources`: `minimumVersionKey` (the Remote Config key, `minimum_version` by default) and `fetchTimeoutSeconds` (5 by default).
4. The `UPDATE_TITLE`, `UPDATE_DESCRIPTION`, `UPDATE_NOW` and `CONTINUE` texts (English and Persian) into the project's `UI` table when the key is missing. If the project has no `UI` table, setup creates it in `Assets/Localization/Tables` (English and Persian) first.

**A game with its own update popup:** create `UpdateConfigs` first (`Create/Configs/Update`, in a `Resources` folder) and turn off `usePackagePopUp`, then add the package. Setup then adds no popup, art or texts. In a project that already has them, turn it off and delete `Assets/Settings/GameUpdate/Prefabs`, `Sprites` and `Animations`. Ask `UpdateManager.Instance.CheckAsync()` or `InitializeAsync()` and show your popup.

In Firebase Remote Config, set `minimum_version` (for example `1.5.0`) to force every older version to update.

## Examples

✅️ Check and show
```c#
UpdateKind update = await UpdateManager.Instance.CheckAsync();
if (update != UpdateKind.None)
    PageManager.Instance.ShowPageByName(UpdateController.PageName, true, update == UpdateKind.Forced);
```

✅️ Tests: `UpdateManager.StoreCheck` replaces the store check, `UpdateManager.Instance.UseDecision(forced)` replaces the Remote Config answer (null to stop), and `UpdateController.StoreAppPage` replaces opening the store page. They are cleared when play starts.

## Changelog
- 1.1.0: `usePackagePopUp` in `UpdateConfigs` (on by default): turn it off when the game has its own update popup, and setup adds only the config.
- 1.0.4: web builds never check for an update (`UpdateManager.IsSupported` is false there): the page always opens the newest version.
- 1.0.3: in Firebase and AppMetrica the popup sends one event, `Update`, with the action inside (`Show`, `Later` or `Now` = `1`), instead of `Update_Show`, `Update_Later` and `Update_Now`. GameAnalytics keeps `Update:Show`, `Update:Later` and `Update:Now`.
- 1.0.2: when the project has no `UI` table, setup creates it in `Assets/Localization/Tables` with English and Persian tables, then adds its texts; a missing English or Persian table in an existing `UI` table is added too.
- 1.0.1: the Firebase code waits for Firebase Remote Config, so a project where another package installs Firebase first no longer shows a compile error while installing.
