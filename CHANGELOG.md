# Changelog

## 2.0.1

- Prevented the vacuum prop from clipping into walls and appearing on elevated wall geometry.
- The prop now pulls back toward its holder when its normal position is obstructed.
- Floor placement now ignores steep surfaces and implausible height changes.

## 2.0.0

- Added the new `vacuumprop` MER model. It appears while the flashlight vacuum is held and follows the player like they are pushing it.
- The prop automatically sits on the floor, disappears when put away, and does not collide with players.
- The schematic name, position, rotation, and scale can all be changed in the config.
- Any MER schematic can be used as the vacuum prop, so server owners can make and install their own model easily.
- A second included vacuum prop choice is planned for a future update.

## 1.1.1

- Removed the PowerShell build script.
- Added a normal C# project file. No helper build script is required.

## 1.1.0

- Changed the vacuum model from a radio to a flashlight.
- The vacuum now picks up only the nearest item, one item per use.
