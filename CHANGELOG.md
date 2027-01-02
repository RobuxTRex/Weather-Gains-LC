# WeatherGains Changelog

## v3.0.0

Complete rewrite of WeatherGains, again.
This brings an entirely new config format; migration is not implemented - you delete your old config!

### Features

- Revamp BepInEx config
- Add detailed debug logging
- Add dynamic application of modifiers to all levels
- Apply quality modifier to apparatus
- Apply quality modifier to bees

### Bug Fixes

- Errors when loading custom weather or levels
- Config not recognizing custom weather and levels
- Malformed behavior when installed with incompatible mods
- Prevent config from resetting
- Supply sane default values

### Plugin Compatability

- Added custom weather compatibility with WeatherRegistry