# PlayerBadge
[![Github All Releases](https://img.shields.io/github/downloads/kldhsh123/PlayerBadge/total.svg)](https://github.com/kldhsh123/PlayerBadge/releases)

Provides custom server badges for SCP: Secret Laboratory players.

## Requirements
- [LabAPI 1.1.7+](https://github.com/northwood-studios/LabAPI/releases)

## Installation
1. Place `PlayerBadge.dll` into your LabAPI `plugins` directory.
2. Start the server once to generate the configuration files.
3. Edit `PlayerBadge.txt` inside the LabAPI `configs` directory (or set a custom `config_file_path` in `config.yml`).

## Badge Format
```
PlayerId@Platform:Color:BadgeText
```
Supported colors: `red`, `yellow`, `cyan`, `green`, `aqua`, `pink`, `white`, `orange`, `rainbow`
