# N-Vacuum

A small EXILED plugin for janitor RP.

The vacuum uses a flashlight as its inventory item and displays a Project MER schematic in front of the player while held. Toggle the flashlight to pick up the nearest item from the floor. It takes one item per use and holds up to 24.

## In-game example

![N-Vacuum MER prop being used in-game](assets/vacuumprop-in-game.jpg)

Version 2.0 includes the new `vacuumprop` model. It follows the holder like a push vacuum, stays against the floor, and has no player collision.

A future update will include two vacuum prop choices. You can already replace the included prop with any MER schematic by changing one config value.

## Install

1. Install EXILED and Project MER.
2. Download the latest N-Vacuum ZIP from Releases and extract it.
3. Put `N-Vacuum.dll` in `%AppData%\EXILED\Plugins`.
4. Put the `vacuumprop` folder in `%AppData%\SCP Secret Laboratory\LabAPI\configs\ProjectMER\Schematics`.
5. Restart the server.

EXILED creates the configuration automatically under `%AppData%\EXILED\Configs\Plugins\janitor_vacuum`.

## Commands

- `vacuum give <player id>` - gives a vacuum from Remote Admin. Requires `GivingItems`.
- `.vacstatus` - shows how many items are inside.
- `.vacdrop` - drops everything inside.

The default range is 6 metres. Range, capacity, cooldown, schematic name, model position, rotation, and scale can be changed in the EXILED config.

## Using another MER prop

1. Make or import a normal Project MER schematic in Unity.
2. Compile it and copy its complete schematic folder into Project MER's `Schematics` folder.
3. Set `schematic_name` in the N-Vacuum config to the exact folder and schematic name.
4. Adjust the model offsets, yaw, or scale in the config if needed.
5. Restart the server.

N-Vacuum handles following the player, floor placement, visibility, and collision. The custom schematic only needs to contain the model you want to use.
