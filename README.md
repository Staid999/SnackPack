[README.md](https://github.com/user-attachments/files/36942196/README.md)
# Snack Pack

A food and drink storage pouch for SPT 5.0, with a camo retexture of the S I C C pouch.

![Snack Pack preview render](docs/preview.png)

## Features

- 6 wide x 4 tall storage
- Holds food and drinks only
- Fits in the secure container
- Sold by Therapist at loyalty level 1 for 200,000 roubles
- Listed on the flea market (base price 250,000 roubles; offer prices vary)

## Requirements

- SPT 5.0.x

## Installation

1. Close the SPT server and game.
2. Download the latest zip from the Releases page.
3. Extract it into your SPT folder. You should end up with `SPT_Runtime/user/mods/SnackPack/`.
4. Start the server, then the game.

## Updating

Empty your Snack Packs, delete the old `SPT_Runtime/user/mods/SnackPack` folder, then install the new version.
If the inventory icon looks out of date, close the game and delete its `Icon Cache` folder under `%TEMP%\Battlestate Games`.

## Uninstalling

Before removing the mod, take everything out of your Snack Packs, then sell or discard the Snack Packs themselves.
A profile that still contains a removed mod item may fail to load. Back up your profile first.

## Building from source

You need the .NET 10 SDK.

    dotnet build -c Release

The output in `bin/Release/net10.0/` contains `SnackPack.dll`, `bundles.json` and `bundles/`.
Copy those three into `SPT_Runtime/user/mods/SnackPack/`.

## License and credits

Source code is MIT licensed. The model and original texture detail belong to Battlestate Games; see [NOTICE.md](NOTICE.md).
