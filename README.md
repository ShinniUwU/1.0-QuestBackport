# Shinni's 1.0 QuestsBackport

Server mod for SPT 5.0.x that adds the Escape from Tarkov 1.0 (PvE) quests SPT 5.0 is missing. For SPT 4.1.x use version 0.4.x.

Download it on the [Forge](https://sp-mod.com/mod/3340/shinnis-10-questsbackport).

SPT 5.0 already has nearly all of the 1.0 quests, so this version leaves SPT's own quests alone and only adds these 7:

| Quest | Trader | Shows up when |
|---|---|---|
| Compensation for Damage - Trust | Fence | Fence standing is below -1 |
| Compensation for Damage - Wager, Barkeep, Collection | Fence | Fence standing is -1 or lower |
| Compensation for Damage - Wergild | Fence | Fence standing is -3 or lower |
| Tickets, Please | Prapor | Level 36, after the Gendarmerie quest before it |
| Postponed Reward | Ref | Level 35, after the Ref quest before it |

If a later SPT version adds one of them, the mod skips its own copy.

## Requirements

SPT 5.0.x. No other mods, and players joining a server don't install anything.

## Install

Open the release zip and drag its `SPT_Runtime` folder into your SPT folder. Restart the server.

Coming from SPT 4.1: don't copy the 0.4.x mod folder over, SPT 5.0 won't load it.

On startup the server log should show:

```
[Shinni's 1.0 QuestsBackport] added 7/7 quests
```

## Config

`config.json` in the mod folder:

- `checkForUpdates` (default `true`): on server start, checks the Forge for a newer version and logs a warning if there is one
- `notifyInGame` (default `true`): also sends each player a system message about it when they log in, once per server run

Set either to `false` to turn it off. The check is one request to sp-mod.com and gives up silently after 5 seconds.

## Building

Needs Python 3.10+ and the .NET 10 SDK, no SPT install.

```
python tools/package.py
```

The zip lands in `dist/`. The quests, their text and icons are in `src/db`. The other scripts in `tools/` built the 4.1 version and aren't used here.

## Credits

- Quest data: [tarkov.dev](https://tarkov.dev) (json.tarkov.dev).
- Briefing text: [Escape from Tarkov Wiki](https://escapefromtarkov.fandom.com), CC BY-SA 3.0.
- Quest icons: Battlestate Games.
- Russian briefings of the new quests and stand-in objectives: [hekawa](https://sp-mod.com/user/56165/hekawa).
- Russian 1.0 briefings of existing quests: [Russian EFT Wiki](https://escapefromtarkov.fandom.com/ru), CC BY-SA 3.0, the rest machine-translated (corrections welcome).
