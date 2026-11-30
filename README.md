# N-Vacuum

A small EXILED plugin for janitor RP.

The vacuum looks like a flashlight. Toggle it to pick up the nearest item from the floor. It takes one item per use and holds up to 24.

## Install

1. Install EXILED.
2. Download `N-Vacuum.dll` from Releases.
3. Put it in `%AppData%\EXILED\Plugins`.
4. Restart the server.

EXILED creates the configuration automatically under `%AppData%\EXILED\Configs\Plugins\n_vacuum`.

## Commands

- `vacuum give <player id>` — gives a vacuum from Remote Admin. Requires `GivingItems`.
- `.vacstatus` — shows how many items are inside.
- `.vacdrop` — drops everything inside.

The default range is 6 metres. Range, capacity, and cooldown can be changed in the EXILED config.
