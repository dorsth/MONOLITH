# MONOLITH

A competitive mod bundle for STRAFTAT. Press F2 for the menu.

Eight mods in one plugin, with one menu for all of their settings: crosshair, hitmarkers, viewmodel, camera, HUD, sounds, sensitivity and FPS cap. Every change shows at once.

Only your own screen and sound change, so it works in any lobby, with players who don't have it.

![The menu on the Crosshair page](https://raw.githubusercontent.com/dorsth/MONOLITH/main/screenshots/menu.png)

## Features

- **Crosshair.** 12 crosshairs or your own PNGs, in any color and size. It can change color on a hit and stay on while scoped.
- **Hitmarkers.** Length, thickness, gap, line ends, animation, and a color for bodyshots and one for headshots. Your hitmarker shows in the middle of the screen while you set it.
- **Viewmodel.** FOV and position, weapon sway and bob, left-handed, hidden arms or a hidden weapon. Any weapon can have its own FOV and position (Per weapon).
- **Camera.** No tilt and no landing, jump or vault shake. Your own FOV increase for sprint, slide and sprint slide. No recoil recovery: the AR, AK and warden kick your aim instead of the camera.
- **HUD.** Match stats between rounds and after the match, a slide cooldown timer, hide FPS or ping, and the color, size and place of prompts.
- **Effects.** Tracer color, width and opacity, or no tracers. No bodies, no blood, no bullet casings, no near miss vignette.
- **Players.** One suit and hat for enemies and one for teammates, outline colors, and a mute for voice chat, text chat and taunts.
- **Audio.** Your own hitsound, headshot hitsound, killsound and melee killsound, each with its volume, and a volume for gun sounds.
- **Controls.** Sensitivity in cm/360 from your mouse DPI, with ADS and scoped multipliers. A second and third jump key, a swap weapons key and 10 taunt keys.
- **Performance.** An FPS cap with even frame pacing, Engine tweaks (about 30 fixes to the game's own code), Single camera viewmodel, Reduce VFX+, no post-processing and lower textures.
- **Configs.** Save, load and share your whole setup as one line of text.
- **Other mods.** Mods made for Mod Menu show their settings in the same menu.

## Install

Install with a mod manager, [r2modman](https://thunderstore.io/c/straftat/p/ebkr/r2modman/) or the Thunderstore Mod Manager, and start the game through it. BepInEx is installed for you.

Manual: install [BepInExPack](https://thunderstore.io/c/straftat/p/BepInEx/BepInExPack/), then put the `MONOLITH` folder from the zip into `BepInEx/plugins`.

- Remove separate copies of my mods. MONOLITH has them, and your old settings come along.
- Use either Minimal Viewmodels Reborn or MONOLITH, since both move the weapon camera.
- Mod Menu is not needed: mods made for it work in the menu of MONOLITH. With both installed, only one of the two loads, since they share a plugin id.

## The menu

| Key | Action |
|---|---|
| F2 | Open or close the menu |
| W / S | Move up and down |
| A / D | Change a setting |
| E | Open or select |
| Q | Back |
| R | Reset the setting |
| / | Search every setting |
| Esc | Close |

The same keys work in lists and in the color picker. The mouse works too. Settings save at once.

The menu is in English or Russian (General, Language).

| Page | What is on it |
|---|---|
| Crosshair | crosshair and hitmarkers; your own PNGs go in `plugins/MONOLITH/Crosshairs`, which the last picture of Style opens |
| Viewmodel | position, per weapon, motion, hide |
| Camera | shake and FOV |
| HUD | match stats, FPS, ping, slide cooldown timer, prompts |
| Effects | tracers, bodies and blood, casings, vignette |
| Players | suit, hat and outline color of enemies and teammates, mutes |
| Audio | hit and kill sounds, gun volume |
| Controls | sensitivity, keybinds, taunts |
| Performance | graphics and engine |
| Configs | save, load, share, presets |
| General | language, menu key, lobby options, auto GG, join message |
| Other mods | settings of the other mods you have installed |

## Configs

**Export to clipboard** turns your setup into one line of text that starts with `MONOLITH:`. Paste it to a friend. They copy the line and press **Import from clipboard**.

- A config holds every MONOLITH setting and the game's own settings.
- Sensitivity and keybinds are only loaded with **Include controls** on.
- **Undo load** brings back what you had.
- Two presets come with it: **Dorsth**, the config Dorsth plays with, and **Defaults**.

## STREPLAY

With [STREPLAY](https://thunderstore.io/c/straftat/p/1nf/STREPLAY/) installed, its replays and renders show your MONOLITH viewmodel, crosshair, hitmarkers and bullet trails. In the settings of STREPLAY, set Viewmodel to Kestrel. The viewmodel settings of a single weapon are not used in replays: the main ones are.

## Updates

When a new version is out, a line shows in the main menu. Update with your mod manager, or from Thunderstore, with the game closed.

## Credits

- Menu inspired by the STRAFTAT theme for Far Manager by [klammvs](https://github.com/vsklamm).
- Slide cooldown timer based on MovementPro by Glizzmn.
- Camera tilt and shake switches build on [NoCameraRoll](https://thunderstore.io/c/straftat/p/Kevnator/NoCameraRoll/) by Kevnator.
- Weapon camera based on [Minimal Viewmodels Reborn](https://github.com/kestrel-straftat/minimal-viewmodels-reborn) by kestrel, under the MIT License. The license text is `mods/ViewmodelTweaks/LICENSE-MinimalViewmodelsReborn.txt`.
- Mod Menu API by kestrel, so mods made for [Mod Menu](https://github.com/kestrel-straftat/mod-menu) work in MONOLITH's menu. `modmenu/` follows that API, under the MIT License. The license text is `modmenu/LICENSE-ModMenu.txt`. With both installed, only one of the two loads.
