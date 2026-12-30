# [Meitou Client] Shoddy Firearms + FSE (Workshop Edition)

**[Report a bug or suggest a fix](https://github.com/dxseba/Meitou-ShoddyFirearms/issues/new) · [Open issues](https://github.com/dxseba/Meitou-ShoddyFirearms/issues) · [Submit a pull request](https://github.com/dxseba/Meitou-ShoddyFirearms/compare)**

[Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3859217894)

# Shoddy Firearms + FSE 0.2.0

Meitou 0.38.0 or newer. Subscribe to all three Workshop items, enable them in this order and restart Meitou.

1. [The Shoddy Firearms Mod](https://steamcommunity.com/sharedfiles/filedetails/?id=2360832398) (The Shoddy Firearm Mod.mod)
2. [Firearms Sounds Effects - Shoddy Muskets](https://steamcommunity.com/sharedfiles/filedetails/?id=3090308700) (FSE-ShoddyMuskets.mod)
3. [Meitou integration](https://steamcommunity.com/sharedfiles/filedetails/?id=3859217894) (MeitouShoddyFirearms.mod)

If you used the old installer, close the game and move only the local folder it created, Kenshi/mods/The Shoddy Firearm Mod, outside mods. Leave the Workshop downloads intact. No scripts or external RE_Kenshi executable are needed.

**Verified** in Meitou 0.38.0 with the three enabled mods. Seven weapon records loaded and a Shoddy Flintlock shot selected Musket4. The integration routes six FSE gunshot events to firing and leaves the separate reload clicks alone. **Unknown** playback balance across all weapons.

All original assets remain with the original authors. Integration developed with OpenAI Codex.

## Build this port

Install the .NET 11 SDK and clone [MeitouClient](https://github.com/VlcekM/MeitouClient) alongside this repository. For a different location set `MEITOU_CLIENT_PATH` to the engine checkout. From this repository run

```sh
dotnet build mods/ShoddyFirearms/Meitou.ShoddyFirearms.csproj -c Release
```

The project builds the code for this port. Install the original mod and any required assets separately as described above.
