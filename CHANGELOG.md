# MONOLITH changelog

## 2.9.5 - 2026-12-08
- Credits: Camera tilt and shake is now Camera movement, for Kevnator.

## 2.9.4 - 2026-12-08
- With Mod Menu by kestrel installed, Mod Menu loads and your other mods are set there, with everything their makers built for it. MONOLITH then leaves out Other mods, and in Mod Menu it is one row with its menu key and a button that opens MONOLITH. Without Mod Menu nothing changes.
- The first time the menu opens it no longer drops the frame rate: the menu is made ready while the game starts.
- HUD, Match stats: player names in the lobby are left as the game shows them. Only the Tab screen and the end of a round fit long names.
- The update notice in the main menu has an x that hides it until you restart the game.
- Configs: loading a config no longer sets cm/360, ADS and Scoped to the game's own sensitivity numbers.
- Typing a number in the menu during a match no longer plays a taunt.
- Turning Frame cap off in the menu puts the game's own cap back at once, not when the menu closes.
- A map or the main menu loading while the menu is open no longer leaves the game paused.
- Other mods: mods that set up their Mod Menu page while they load now show it. The help line of a row no longer keeps the text of the row before it.
- Camera, Better recoil: the weapon no longer drifts from its spot during a spray, and the camera settles at the speed of the gun in your hand.
- Effects, No blood: blood that is switched back on also comes back on a weapon whose shot ran into a game error.
- Viewmodel: after a resolution or window size change, the weapon is no longer stretched.
- Engine tweaks: when the game's own lobby leave fails (on a kick, or when the host leaves), you still leave the Steam lobby. Joining a lobby no longer logs a kill camera error every frame. Loading a map no longer searches every object three times.
- HUD, Match stats: the victory screen looks for the rematch sign 4 times a second instead of every frame.
- The config no longer has One Camera Hides Weapon Effects, which did nothing in MONOLITH.
- Camera: the Shake heading is now called Camera movement.
- Configs: a new preset, vayknn, the config vayknn plays with. Like Dorsth, it leaves your sensitivity, keybinds, hold or toggle switches, volumes and music as they are.
- README and the Credits of the menu: credits scream for no blood and clodcan for the prompt and weapon outline tweaks.

## 2.9.3 - 2026-12-07
- The color popout has room around the colors, like the picture popouts.
- "Open folder" in the picture popouts shows an open folder.
- A click on a color picks it and closes the color popout, as in the other popouts.

## 2.9.2 - 2026-12-07
- The Thunderstore page links to the GitHub repo of MONOLITH.
- Holds: CameraTweaks 1.2.6, CombatSounds 1.2.1, DorsthTweaks 1.5.7, MatchStats 1.0.9, NoGore 1.3.8, TrueSens 1.2.9, ViewmodelTweaks 2.1.0, ezCrosshair 1.3.9.

## 2.9.1
- README: the line "Every change shows at once." is gone. Nothing in the mod changed.
- Holds: CameraTweaks 1.2.6, CombatSounds 1.2.1, DorsthTweaks 1.5.7, MatchStats 1.0.9, NoGore 1.3.8, TrueSens 1.2.9, ViewmodelTweaks 2.1.0, ezCrosshair 1.3.9.

## 2.9.0
- README: the menu key has a line of its own: "Press F2 to open the menu, in game or in the main menu." Nothing in the mod changed.
- Holds: CameraTweaks 1.2.6, CombatSounds 1.2.1, DorsthTweaks 1.5.7, MatchStats 1.0.9, NoGore 1.3.8, TrueSens 1.2.9, ViewmodelTweaks 2.1.0, ezCrosshair 1.3.9.

## 2.8.9
- Source cleanup: `build.sh` has no paths of one build machine in it, and `manifest.json` in the source is the one the Thunderstore zip gets. Before, it was an old copy from 2.8.0. Nothing in the mod changed.
- Holds: CameraTweaks 1.2.6, CombatSounds 1.2.1, DorsthTweaks 1.5.7, MatchStats 1.0.9, NoGore 1.3.8, TrueSens 1.2.9, ViewmodelTweaks 2.1.0, ezCrosshair 1.3.9.

## 2.8.8
- README: the STREPLAY section is gone. Replays and renders of STREPLAY still show your MONOLITH viewmodel, crosshair, hitmarkers and bullet trails.
- Holds: CameraTweaks 1.2.6, CombatSounds 1.2.1, DorsthTweaks 1.5.7, MatchStats 1.0.9, NoGore 1.3.8, TrueSens 1.2.9, ViewmodelTweaks 2.1.0, ezCrosshair 1.3.9.

## 2.8.7
- Icon: the panels in it have the background color of the menu, and the small white block at the lower left is grey like the frame. The drawing is the same.
- Holds: CameraTweaks 1.2.6, CombatSounds 1.2.1, DorsthTweaks 1.5.7, MatchStats 1.0.9, NoGore 1.3.8, TrueSens 1.2.9, ViewmodelTweaks 2.1.0, ezCrosshair 1.3.9.

## 2.8.6
- Configs: the preset Dorsth no longer sets the game's volumes or its music switch. Your game stays as loud as you had it. The hit, kill and gun sound settings of MONOLITH are still in it.
- Holds: CameraTweaks 1.2.6, CombatSounds 1.2.1, DorsthTweaks 1.5.7, MatchStats 1.0.9, NoGore 1.3.8, TrueSens 1.2.9, ViewmodelTweaks 2.1.0, ezCrosshair 1.3.9.

## 2.8.5
- README: with Mod Menu installed too, only one of the two loads. Before, it said the two can't be installed together.
- Holds: CameraTweaks 1.2.6, CombatSounds 1.2.1, DorsthTweaks 1.5.7, MatchStats 1.0.9, NoGore 1.3.8, TrueSens 1.2.9, ViewmodelTweaks 2.1.0, ezCrosshair 1.3.9.

## 2.8.4
- New README: a picture of the menu, each feature with a name, a table of the keys and one of the pages.
- CameraTweaks 1.2.6, CombatSounds 1.2.1, DorsthTweaks 1.5.7, MatchStats 1.0.9, NoGore 1.3.8, TrueSens 1.2.9, ViewmodelTweaks 2.1.0, ezCrosshair 1.3.9: a new README each. Nothing in them changed.
- Holds: CameraTweaks 1.2.6, CombatSounds 1.2.1, DorsthTweaks 1.5.7, MatchStats 1.0.9, NoGore 1.3.8, TrueSens 1.2.9, ViewmodelTweaks 2.1.0, ezCrosshair 1.3.9.

## 2.8.3
- Configs: the preset Dorsth is the config Dorsth plays with now. It also sets the game's own settings: FOV, brightness, graphics quality, the HUD, the volumes and the game's crosshair. Melee killsound is the game's own in it. Your sensitivity, keybinds and hold or toggle switches stay as they are, also with Include controls on.

## 2.8.2
- HUD: Minimalist HUD color goes by its old name again, Minimal HUD color.

## 2.8.1
- STREPLAY: what shows your viewmodel, crosshair, hitmarkers and bullet trails in its replays is in ViewmodelTweaks, ezCrosshair and DorsthTweaks themselves now, so each of those mods has its part on its own too. MONOLITH only switches MONOLITH-STREPLAY off if it is still installed.
- STREPLAY: the crosshair is set up for a replay without a search for it. Unity says that search skips hidden objects, and the crosshair is on one.
- Code cleanup: two menu functions were handed a value they did not use. Nothing works differently.

## 2.8.0
- Audio: the list of a hitsound or a killsound ends with Open folder, which opens that sound's own folder. The row Open sounds folder is gone.
- Crosshair: the crosshairs end with a folder, which opens the crosshairs folder. The row Open crosshairs folder is gone.

## 2.7.9
- STREPLAY: its replays and renders show your MONOLITH viewmodel, crosshair, hitmarkers and bullet trails without the extra mod MONOLITH-STREPLAY. In STREPLAY's settings, set Viewmodel to Kestrel. If MONOLITH-STREPLAY is still installed, MONOLITH switches it off for the session and the log says so: you can remove it.
- STREPLAY: your viewmodel settings reach its replays. MONOLITH-STREPLAY asked for them before they existed, and its replays then showed the game's viewmodel.

## 2.7.8
- Menu: the time is back, in yellow over the top right corner of the page's frame.
- Menu: the pictures of a crosshair, a hitmarker line end, a suit or a hat have a row's height of room to their frame on every side. Before, the name in the bottom line of the frame touched them.
- Audio: Open sounds folder has a heading of its own, Your own sounds. As the last row under Kills it read as the kill sounds' alone.
- Single camera viewmodel: the placement preview of your mine or claymore stays in its place while another player holds one too. Before, it could show lower and closer then.

## 2.7.7
- Search: a weapon slot with no weapon in it is not listed.

## 2.7.6
- Per weapon: a slot goes by its weapon's name in the search's headings and in its page's title, and the search finds it by that name. An empty slot is still "Weapon 3".

## 2.7.5
- Search: results stand under the name of their page, in the menu's order.
- Search: it looks through what the menu shows and finds a setting by what you can read: its name, its heading and its page. Before, "viewmodel" listed the FOV and position of all 32 weapon slots, and the list stopped at 200 rows.
- Search: no page is lit in the list on the left while you search.
- Menu: the mouse wheel scrolls past a long run of grey rows. Before, it stopped at the last row that could be picked, as in a search for "viewmodel" with no weapon picked.

## 2.7.4
- Crosshairs: a PNG larger than 256 pixels is scaled down to 256 and used. Before, it was skipped: the menu showed its name and no crosshair was drawn.
- Crosshairs: when none of MONOLITH's own crosshairs is in the Crosshairs folder, they are written there again when the game starts. Before, the list then held only your own PNGs.
- Menu: a file in the Crosshairs folder that is not a picture says so in its cell.

## 2.7.3
- Menu: the first time you open it after starting the game, the freeze is shorter. Its font is made when the game starts, and the page of your other mods is made faster.

## 2.7.2
- Code cleanup: code that was there two or more times has one place now. Nothing you see changes.

## 2.7.1
- Menu: a list drops down under its row, inside the panel. The help and the key bar are never covered.
- Menu: the crosshair, the hitmarker line ends, the suits and the hats are picked from pictures. Clicked, the pictures open at the bottom right of the mouse. Opened with a key, they open beside the menu. They can be dragged by their frame. The name of the one the cursor is on is in the frame. The first crosshair is Default, the game's own: its cell says Default. A name in a cell that is a little too long for one line is in small letters.
- Menu: the help of Engine tweaks says what it is for: more FPS and fewer stutters, and nothing you see, hear or send changes.
- Menu: the colors open the same way: at the bottom right of the mouse when clicked, beside the menu when opened with a key. They can be dragged by their frame. Their hex value shows there too.
- Menu: what a row is set to ends on one column at the right of the page: a switch, a name, a key, a color, a slider's number. A heading is on the left.
- Menu: the key bar says select where it said take. Typing letters in a list no longer jumps to a name.
- Hitmarkers: Animation goes down to 0, where they stay still and fade out. Static hitmarkers is gone: if you had it on, Animation is 0 now, also in a config saved or shared before.
- Menu: a page has all its settings on it, under headings, as the settings of the game and of Quake Live have. The outfits are on Players, the prompts on HUD and the taunt keys on Controls. Only your weapons, your configs and your other mods still open a page of their own, in the right panel.
- Menu: on every page each row is under a heading. Before, some pages had no headings and some had rows above their first one. No setting changed its page.
- Menu: a setting that cannot be used right now, because its switch is off, stays where it is, in grey. The cursor passes over it. With the mouse on it, the help says what is in the way. A switch that a bigger one covers reads as on while it is grey: with No blood on, No hit blood shows [x]. Before, such rows were taken out of the page, so the page changed length.
- Menu: dragging a page's scroll bar scrolls the rows, as the wheel does. Before, it moved the cursor.
- Menu: no row is indented under another. A row that belongs to the one above it has its full name: Killsound volume, Max FPS, GG message. On Crosshair, Hit color is Change color on hit, and its color is Hit color.
- Menu: the lobby options (enemy outlines and friendly fire when you host, Auto GG, join message) moved from Players to General, next to Hide default playlists.
- Crosshair: Open crosshairs folder, as the settings of the game have. Audio: Open sounds folder.
- The line that says a new MONOLITH is out no longer lies across the Leave, Start and Maps buttons of the main menu. It is under the play box now (Training Ground, Tutorial, BABBDI), in white with an underlined green link. Under the mouse it is lit and makes the game's button sound. Only the notice itself can be clicked: before, a click anywhere on its strip, also on Start, opened Thunderstore. It hides while the menu of MONOLITH, STRAFTH or Straftat Tournaments is open.
- Menu: your hitmarker shows in the middle of the screen while the cursor or the mouse is on one of its rows, at your length, thickness, gap, line ends and color. On Headshot color it is in that color. It does not pop or fade there.
- Menu: the crosshair and the hitmarkers are on one page. The sample boxes are gone: a page has only rows.
- Menu: Reset under the page is gone. R resets a row, as before. The default of a row is still the last sentence of its help.
- Menu: it has sounds. Going onto another row is heard, and so is a press that does something. They are the game's own menu sounds, played lower and quieter.
- Menu: one key bar for the list and the pages, so each key stays in its place. Esc always closes the menu and Q goes back. The clock is gone.
- Menu: Consolas is the font on every Windows PC. Headings were much heavier on PCs that had Cascadia Mono.
- Menu: a color reads as RRGGBB. The last two digits show only for a see-through color.
- Menu: "Other mods" is no longer faint, which read as switched off.
- Menu: its text is put together only when something changes, not every frame.
- New names: Weapon sway, Weapon bob, No recoil recovery (was Better recoil), Engine tweaks (was Ultimate tweaks), Single camera viewmodel (was Performance viewmodel), Minimalist HUD color (was Minimal HUD color, the game calls it Minimalist HUD). The pages say what is on them in fewer words.
- Camera: Sprint FOV increase, Slide FOV increase and Sprint slide FOV increase, a slider each. They start on what the game has: 15, 12 and 15. Before, one number set all three.
- A fresh install no longer changes these: Sensitivity in cm/360 is off, No recoil recovery is off, and the FOV widens as in the game when you sprint and slide. Settings you already have stay as they are, and a config saved or shared before this version loads as it did.
- CameraTweaks 1.2.5, TrueSens 1.2.8: the defaults above.
- DorsthTweaks 1.5.5: draws the hitmarker with each kind of line ends, for the menu to show. Hitmarker Animation at 0 takes the place of Static Hitmarkers.
- CombatSounds 1.2.0: says which folder its sound folders are in, for the menu to open.
- Holds: CameraTweaks 1.2.5, CombatSounds 1.2.0, DorsthTweaks 1.5.5, MatchStats 1.0.8, NoGore 1.3.7, TrueSens 1.2.8, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.7.

## 2.7.0
- Code cleanup in the menu, configs, keys and the mods inside: code that could not run, code that was there twice and comments that no longer fit are gone. Nothing works differently.
- DorsthTweaks 1.5.4, MatchStats 1.0.8, TrueSens 1.2.7: code cleanup.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.4, MatchStats 1.0.8, NoGore 1.3.7, TrueSens 1.2.7, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.7.

## 2.6.9
- DorsthTweaks 1.5.3: Ultimate Tweaks has a fix for the kill camera. When you are dead and nobody is left alive, a mouse click or the free cam key no longer writes an error to the log. The camera stays on the player it was watching, as before.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.3, MatchStats 1.0.7, NoGore 1.3.7, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.7.

## 2.6.8
- DorsthTweaks 1.5.2: Lower textures no longer writes an error to the log when a text on screen has no material.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.2, MatchStats 1.0.7, NoGore 1.3.7, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.7.

## 2.6.7
- The sample of the Default crosshair no longer stretches the lines over the empty room the game keeps around them.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.1, MatchStats 1.0.7, NoGore 1.3.7, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.7.

## 2.6.6
- The crosshair row and its dialog are called Crosshair, next to Hitmarkers. The list inside is still Style.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.1, MatchStats 1.0.7, NoGore 1.3.7, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.7.

## 2.6.5
- The sample of the Default crosshair is the size it has on screen. It was drawn many times too large.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.1, MatchStats 1.0.7, NoGore 1.3.7, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.7.

## 2.6.4
- The Custom crosshair switch is gone. Default, the first choice of the Style list, is the game crosshair. A crosshair that was switched off is set to Default.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.1, MatchStats 1.0.7, NoGore 1.3.7, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.7.

## 2.6.3
- The extra keys of 2.6.2 are gone again. The keys are WASD or the arrows, E, Q, R, Tab, / and Esc.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.1, MatchStats 1.0.7, NoGore 1.3.7, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.6.2
- The Far Manager keys work next to WASD, E and Q: Enter opens or takes, Home and End go to the first and last row, Ctrl+Down opens a list, Ctrl+PgUp goes back, Alt and a letter jumps to the next row or category that starts with it, F10 closes the menu.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.1, MatchStats 1.0.7, NoGore 1.3.7, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.6.1
- A and D only change a value (a slider, the choice of a list), as Left and Right in Far. E flips a switch and opens a page, Q goes back, Tab or E moves from the categories to the page.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.1, MatchStats 1.0.7, NoGore 1.3.7, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.6.0
- Removed code that could not run: the page for the real Mod Menu, and the Mod Menu row hiding of DorsthTweaks and NoGore inside MONOLITH. Nothing changes in the menu.
- MatchStats no longer reads its on/off switch from MONOLITH 1.1.8 or older.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.1, MatchStats 1.0.7, NoGore 1.3.7, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.5.9
- The Russian tips of the four sound lists show again; they did not match the English text.
- Removed the old preview beside a page, now that every preview is in a dialog.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.0, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.5.8
- No Remove link in the box under the page for a weapon in Per weapon. R still removes it.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.0, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.5.7
- The Players dialog with suits, hats and outline colors is called Appearance.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.0, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.5.6
- Players, Lobby: Auto GG says your message (gg unless you change it) in the chat when a match ends.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.5.0, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.5.5
- Players has a Mute part: voice chat, text chat and taunts of other players.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.9, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.5.4
- A dropdown shadow falls over the page frame too, instead of being cut off at it.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.8, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.5.3
- The page under an open dialog keeps its sliders.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.8, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.5.2
- Dark and Light no longer jump a pixel back and forth while a dialog is dragged: a half pixel now always rounds up.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.8, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.5.1
- Kill hitmarker and Kill color are gone (DorsthTweaks 1.4.8).
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.8, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.5.0
- A dialog is as tall as its rows need, up to the screen's height, so it has no scroll bar.
- Samples that get taller (Kill hitmarker on) grow the dialog upward, so the row under the mouse stays put.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.4.9
- The whole menu is #090A05, the panel color of the STRAFCOLORS theme.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.4.8
- All menu text sits on whole pixels, so the names of the samples (Dark, Light) no longer shake while a dialog is dragged.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.4.7
- A click beside a dialog closes it and goes to what was clicked: a row on the page under it, or a category.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.4.6
- Hitmarkers moved from HUD to the Crosshair page. The crosshair's dialog is called Style.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.4.5
- R on a weapon in Per weapon removes it, and the box under the page has a Remove link for it. The weapons under it move up one.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.4.4
- A dialog that gets a row longer or shorter (Hit color on shows its color) grows or shrinks at the bottom and stays where it is, so the row under the mouse does not move.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.4.3
- A dropdown in a dialog opens downward even when the dialog sits low in the menu: it may go past the menu's bottom, down to the screen's edge, instead of opening upward over the samples.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.4.2
- The Color dialog sits centered on the dialog it was opened from, under its row, instead of lined up with the row's right end.
- A dropdown or Color dialog that reaches past the menu is filled down to its frame; its lower part showed the game through it.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.4.1
- A dropdown near the bottom of the menu shows fewer names (down to 4) instead of hanging out of the menu over the key bar. The rest scroll.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.4.0
- The Color dialog opens under its row instead of in the middle of the menu, so it no longer covers the samples of the dialog it was opened from.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.3.9
- In a dialog the samples sit on top and the settings under them, so a dropdown never covers the samples: you see each choice on them as you go through the list.
- In the Players dialog, Enemies is named again, on the line under the samples.
- Dropdowns are only as wide as their longest name (at least 22 cells), under the value, as Far's are, so they cover less.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.3.8
- A dialog dragged out of the menu shows its whole rows: their names and values were cut off at the menu's edge. Its dropdowns open beside it there too, instead of being pulled back into the menu.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.3.7
- A dropdown shows up to 8 names at a time, as Far's do, so a long list (suits, hats) opens under its row instead of jumping up over the whole menu. The rest scroll.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.3.6
- Every page opened from another page is a dialog now: Hitmarkers (with its Dark and Light samples under it) and Prompts on the HUD page, Per weapon and each weapon slot on the Viewmodel page, and Taunts on the Controls page. A dialog opened from a dialog takes its place.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.3.5
- Lists drop down as Far's do: a single line box with no title, right under their row.
- Colors are picked in a Color dialog of their own in the middle of the menu, as in Far, instead of under the row.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.3.4
- The dark ground around the panels is back, and the panels no longer have a darker black fill inside their frames: the whole menu is one ground.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.3.3
- In a dialog, parts are split as modern Far splits its dialogs: a line across it joined to the frame, with the part's name in the middle. A dialog no longer starts with a heading under its title.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.3.2
- A dialog without samples (the other mods) is a row taller, so its last row no longer sits on its bottom frame.
- A dialog sits on whole pixels while you drag it, so its text no longer shakes.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.3.1
- The dark ground around and between the menu's panels is gone: the game shows there.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.3.0
- A dialog stays exactly where you drop it, and can be dragged anywhere on the screen, out of the menu too. It goes over the box under the panels and the key bar.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.2.9
- A dialog follows the mouse smoothly while you drag it, and settles on the grid when you let go.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.2.8
- A dropdown opened in a dialog is filled and has its shadow when it hangs out of the dialog, as a Far dropdown is its own menu over the screen. Before, the part outside the dialog had no background.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.2.7
- A dialog can no longer be dragged down under the line at the bottom of the menu, where its lower part was hidden.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.2.6
- Each mod on the Other mods page opens its settings in a dialog of its own over the list, as Far opens a plugin's settings.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.2.5
- Shadows are drawn as Far draws them: two cells to the right and one row down, darker, with what is under them still readable.
- The panels and dialogs have the STRAFTAT theme's own colors again (#090A05 and #13180F), as Far shows them.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.2.4
- In a dialog the cursor bar and the pop-ups stay inside its double frame: its rows sit a cell further in, as Far keeps them.
- A dialog opens in the middle of the whole menu window, as Far centers a dialog on the whole screen.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.2.3
- Esc closes an open dialog, as in Far, and a second Esc closes the menu.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.2.2
- The look of other players is set in a dialog too: the Players page has a Players row, which opens a box with the Enemies and Teammates suits, hats and outline colors, and both samples side by side under them. The Lobby options stay on the page.
- A dialog can be dragged by its top line, as in Far. It opens in the middle of the page again next time.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.2.1
- The Crosshair dialog sits in the middle of the page, as Far centers its dialogs, instead of over the row that opens it.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.2.0
- The crosshair's look is set in a dialog, as Far sets things: the Crosshair page has Custom crosshair and a Crosshair row, which opens a box over the page with Style, Color, Size and the rest, and the Dark and Light samples under them as in Far's Color dialog. Q closes it. The page has its full width back.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.1.9
- The typing cursor is a bar along the bottom of the cell, as Far's insert cursor, instead of an underscore.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.1.8
- The drop shadow is back under the preview box and pop-ups, as Far draws one under dialogs and pop-up menus.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.1.7
- The row a pop-up belongs to stays lit while the pop-up is open, as Far keeps a dropdown's field lit while its list is open. In 2.0.9 to 2.1.6 it was dimmed so far it looked unmarked.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.1.6
- Typing works like Far's input fields: a field opens with its value in grey and the first key you type replaces it, typed text is bright instead of yellow, and a blinking mint cursor shows where you type. Backspace first keeps the value and edits it.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.1.5
- Dark and Light in the Crosshair and Hitmarkers previews have their own boxes again, as Far's Color dialog has for Foreground and Background. Only the Players preview, where the two parts sit one under the other, is split by a line.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.1.4
- The line that splits the preview box stops at the frame's inner line instead of cutting through the whole frame.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.1.3
- The preview box is split like Far's Color dialog: one line across it (or down it) joined to its frame, and each part's name as plain text on its first row. No more boxes inside the box. On the Crosshair, Hitmarkers and Players pages.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.1.2
- The preview box has half a row of room between its title and the first group, so the two titles no longer sit right on top of each other.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.1.1
- The preview box and pop-ups are slightly lighter.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.1.0
- The menu panels are a little lighter and the preview box and pop-ups a little lighter too, between 2.0.7 and 2.0.9.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.0.9
- The row a pop-up belongs to stays marked, but dimmed, while the pop-up is open.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.0.8
- The menu panels are darker, the dark glass of the STRAFTAT Far theme, so the preview box and pop-ups stand out from them.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.0.7
- The menu's preview box and pop-ups have no drop shadow.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.0.6
- DorsthTweaks 1.4.7: a weapon lying loose when you join mid-match no longer writes an error to the log, and the two SpawnViewer warnings at start are gone.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.7, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.0.5
- The log says "loaded. Dorsth was here." once, for MONOLITH, instead of once for every mod inside.
- MatchStats 1.0.6: the kills label on the Tab and round-end screens no longer writes an error to the log every frame.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.6, MatchStats 1.0.6, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.0.4
- The other mods inside got the same cleanup as the menu and ViewmodelTweaks. A problem is written to the log, once for each place. Before, 36 places skipped it without a word.
- Code that was there two or three times is there once. Nothing looks or works differently.
- Holds: CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.6, MatchStats 1.0.5, NoGore 1.3.6, TrueSens 1.2.6, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.6.

## 2.0.3
- ViewmodelTweaks 2.0.8: a problem with Performance viewmodel is written to the log, once each. Its code is shorter and nothing else works differently.
- Holds: CameraTweaks 1.2.3, CombatSounds 1.1.8, DorsthTweaks 1.4.5, MatchStats 1.0.4, NoGore 1.3.5, TrueSens 1.2.5, ViewmodelTweaks 2.0.8, ezCrosshair 1.3.5.

## 2.0.2
- A problem in the menu is written to the log, once each. Before, it was skipped without a word.
- Nothing looks or works differently. The menu code is easier to read: sizes have names, the long lines are split, and one helper sets a typed value.

## 2.0.1
- Configs: a preset, Overwrite or Delete you clicked asks you to click again, not to press E again.

## 2.0.0
What is new since 1.1.9, the last version on Thunderstore. Every step is listed under its own version below.

- A new look, after Far Manager with the STRAFTAT colors: Cascadia Mono, bold titles, a clock, scroll bars you can drag, and previews as dialogs beside the settings.
- New controls: W A S D move, E opens or takes, Q goes back, R resets, in lists and the color picker too. Enter and Backspace no longer open and go back on a page. The mouse wheel works on the panel under the mouse.
- A new color picker: 24 colors, a hex field you click to type in, and Default.
- New settings: Kill hitmarker and its color, Sprint FOV increase in degrees, Anisotropic filtering (on), and Include controls in configs (sensitivity and keybinds).
- Configs carry your sensitivity, the game's and TrueSens.
- Match stats: total damage, only the columns that can happen in a 1v1, 2v2 or free-for-all, ordered by kills when there are no teams, and the victory board clear of the rematch pillar.
- Crosshairs: the brackets curve smoothly and the star's tips fade out.
- The SpawnViewer speed-up works with SpawnViewer 2.1.
- Holds: CameraTweaks 1.2.3, CombatSounds 1.1.8, DorsthTweaks 1.4.5, MatchStats 1.0.4, NoGore 1.3.5, TrueSens 1.2.5, ViewmodelTweaks 2.0.7, ezCrosshair 1.3.5.

## 1.10.2
- MatchStats 1.0.4: takes won and survived show the count; the victory board stands further left, clear of the rematch pillar.

## 1.10.1
- MatchStats 1.0.3: the victory board stands twice as far back in the room.

## 1.10.0
- MatchStats 1.0.2: damage on the full board is the match total; the full board shows only the columns that can happen in a 1v1, free-for-all or 2v2, with takes won when there are no teams; without teams the boards are in order of kills; the victory board stands a little further back.

## 1.9.9
- The icon has the menu's colors.

## 1.9.8
- ezCrosshair 1.3.5: the star's tips fade out, so its points no longer look square.

## 1.9.7
- Lists and the color picker take the menu's own keys: WASD move, E takes, Q cancels, R resets a color (and the picker stays open). Arrows, Enter and Esc still work. Hex digits go in after a click on the field or a first digit.
- The mouse wheel acts on the panel under the mouse: over the categories it changes category, over the page it scrolls.
- The first key after using the mouse acts on the row under the mouse.
- Typing a value: Backspace deletes, the left arrow no longer does. A click away keeps the value instead of dropping it.
- A no longer goes back on a row it can't change; Q and .. do. The category panel has its own key bar, with Tab.

## 1.9.6
- DorsthTweaks 1.4.5: the SpawnViewer speed-up works with SpawnViewer 2.1 too: its refresh no longer searches every loaded object. 2.1 has no panel, so there is no panel layout to skip.

## 1.9.5
- The tips of the second and third jump keys are in Russian again.
- The Crosshairs folder in the download has the smooth brackets too; its old copy took their place.
- Removed leftover notes and two Russian texts nothing used.

## 1.9.4
- DorsthTweaks 1.4.4: Anisotropic filtering off really turns it off. After the game set its quality, it read back its own value and kept it on.

## 1.9.3
- DorsthTweaks 1.4.3: Anisotropic filtering off puts back Unity's own limits too, and the log says what the game's quality level has.

## 1.9.2
- ezCrosshair 1.3.4: the brackets curve smoothly; their sides were flat in the middle.

## 1.9.1
- DorsthTweaks 1.4.2: Anisotropic filtering under Performance, on by default. Textures stay sharp at an angle, so a floor no longer turns blurry from a line that moves with you. The game leaves it off.

## 1.9.0
- ezCrosshair 1.3.3: every crosshair and the size slider are back to how they were before 1.8.2.

## 1.8.9
- ezCrosshair 1.3.2: the other crosshairs are exactly the first pictures again.

## 1.8.8
- ezCrosshair 1.3.1: the brackets are the game's own reticle, white instead of cream.

## 1.8.7
- ezCrosshair 1.3.0: the crosshairs are the first pictures again, only made even on both sides, and the brackets without their dark rim. The size slider is smooth again.

## 1.8.6
- ezCrosshair 1.2.9: every crosshair drawn again as a clean shape with its first shape and size, the same on all four sides, with an even soft edge. Bigger sizes stay smooth.
- The crosshairs that come with it are no longer copied into the Crosshairs folder; it is for your own.

## 1.8.5
- ezCrosshair 1.2.8: the brackets no longer have a dark rim around their soft edge.

## 1.8.4
- A click outside the hex field of the color picker stops typing in it, and drops a half-typed value.

## 1.8.3
- ezCrosshair 1.2.7: the crosshairs are the first pictures again, pixel for pixel with their soft edges, only made even on both sides.
- The hex field of the color picker is no longer highlighted. Click it to type: it turns yellow with the _ after it, as every text being typed.
- A page shows no cursor row while you use the mouse, only the row under the mouse. A key brings the cursor back.
- Enter and Backspace no longer work as E and Q. Tips that said Enter say E.
- The yellow is #F0FC9D, a step toward #EEFF77.

## 1.8.2
- ezCrosshair 1.2.6: every crosshair drawn again pixel by pixel, with no soft edges, and its size rounded to whole pixels so it stays sharp.

## 1.8.1
- A color picked stays when you click beside the color picker or close the menu. Esc still puts back the old one.

## 1.8.0
- The color picker has three rows of colors and a Default button under the hex value; Previous is gone.
- The hex value waits selected with a blinking caret after it, so it is clear that typing writes over it.
- The Default button lights up exactly over its text.

## 1.7.9
- The panels are #131411, the same as the ground around them, with no darker fill.

## 1.7.8
- The color picker is laid out as Far's: its 16 colors touching in two rows, Default under them, and Previous under the hex value.

## 1.7.7
- The version on the bottom frame no longer has a dark block under the frame.

## 1.7.6
- The clock and the titles no longer have a dark block above the frame.
- The yellow is #F1FAC3, measured from Far.

## 1.7.5
- Regular text is #ADB3AC, as in Far.

## 1.7.4
- Bright titles and values are #FCFEF9, as in Far.

## 1.7.3
- Other mods in the side menu is #5F605D, the color Far gives hidden files.

## 1.7.2
- Colors from the STRAFTAT palette: yellow #EEFF77, the ground between the panels #131411, the cursor row #344532 and inactive titles #8FA59B.

## 1.7.1
- The clock sits over the top right corner, as in Far.

## 1.7.0
- The yellow is back to how it was.

## 1.6.9
- The yellow is paler, measured from Far.

## 1.6.8
- Titles, headings and the clock are bold, as in Far.

## 1.6.7
- The key bar at the bottom is back to how it was.
- Values not at their default are no longer yellow.
- A clock in yellow on the top right of the menu, as in Far.

## 1.6.6
- The menu uses Cascadia Mono, the font of Windows Terminal, and Consolas only where it is missing.

## 1.6.5
- A setting that is not at its default shows its value in yellow, as Far marks picked files.
- Beside the hex value in the color picker: the order of its digits, and Default and Previous, each with its color, to go back to with a click.

## 1.6.4
- The color picker has 32 colors as separate squares in four rows: grays from white to black, then eight colors light, full and dark, with more room around them.

## 1.6.3
- The key bar at the bottom looks like Far: the keys share its width evenly, each with its word in a box.

## 1.6.2
- The color picker has 32 colors in four rows: a light row and a row of the colors between them, such as orange, pink and purple.
- Typing a hex value in the color picker works again.

## 1.6.1
- The color picker is simpler: the 16 colors in two rows and a field with the hex value, which you type over for any other color. Delete sets the default. No dot, no buttons.

## 1.6.0
- Colors measured off Far with the STRAFTAT theme and matched one to one: yellow headings and keys (#E8FF8A), the active title on a mint badge (#B4F6B7), panel frames #6F857B, dialog frames #8FA59B, the cursor row #2B3929, inactive titles #909790, black between the panels.
- The dots of a scroll bar are centered on it.

## 1.5.9
- The menu uses the colors of the STRAFTAT theme for Far: panel glass, gunmetal-sage frames, mint headings, victory-yellow keys, and the title of the panel that has the keys on a mint badge.
- The color picker is laid out as Far's Color dialog: the 16 console colors and Default, the color in use marked with a dot, a field for any other color (type its hex value), and Set, Reset and Cancel. Picking a color shows it at once; Set (or Enter) keeps it, Cancel (or Esc) puts back what was there, Reset (or Delete) sets the default.

## 1.5.8
- Lists: the rows have the same room on all four sides inside the frame, and the scroll bar has that room on both sides too.

## 1.5.7
- Scroll bars as Far draws them beside text: inside the frame, a dotted track and a solid block for the part shown, ▲ and ▼ at the ends. The rows give it a cell.

## 1.5.6
- Lists and the color picker are centered under their row: the same room on the left and the right.

## 1.5.5
- Scroll bars sit exactly where the double line of the frame was, as in Far, instead of half over it.

## 1.5.4
- In a list, the mouse wheel scrolls the list and leaves the setting alone.
- Scroll bars can be dragged: in a list it scrolls the list, on a page it moves the cursor.

## 1.5.3
- Lists are as wide as their row, so they hide whole rows and never half a name.
- Beside a preview, lists and the color picker stop a cell short of it.
- The color picker has a cell of room inside its frame on every side, and its hex value sits on the bottom line of the frame.
- A long list has a scroll bar on its right frame, as a long page has, instead of a count.

## 1.5.2
- The shadow of the preview and the pop-ups is 50% black, as in Far.

## 1.5.1
- The ▼ of a list or color is in the value's color. Yellow is for keys, titles and headings.
- The preview dialog and its groups are capitalized: Preview, Dark, Light, Enemies, Teammates.
- The preview dialog has a cell of room on both sides.

## 1.5.0
- Color pickers and lists have the shadow the preview dialog has.

## 1.4.9
- Section headings are their name alone, in the middle and in yellow, as Far heads its columns. No lines.

## 1.4.8
- The preview is a Far dialog over the page: a shadow, its own lighter ground, a double frame named "preview", and inside it two named groups (dark and light, or enemies and teammates), as in Far's Color dialog.
- The version is on the bottom line of the MONOLITH panel again, and off General.

## 1.4.7
- The preview is one group, as in a Far dialog: a single line box named "preview", the dark and light halves inside it with no frames of their own. On Players, "enemies" and "teammates" name the two halves.
- The version is back on General.

## 1.4.6
- The color picker is exactly as wide as its row: its frame on the row's edges, the colors spread across it in rows again.

## 1.4.5
- The color picker is a narrow column under the value: a column per shade, a row per hue. It no longer reaches under the name of the setting. Up and down go one color, left and right a shade.

## 1.4.4
- Beside a preview, a section line runs into the preview's frame, so it is joined at both ends.

## 1.4.3
- A sub-page opens on its first setting, also when you left it by "..".

## 1.4.2
- The line between names and values is gone again.

## 1.4.1
- The version is on the bottom line of the MONOLITH panel, as Far puts its totals. The Version row on General is gone.
- A long page has a scroll bar on its right frame: ▲, ▼ and the part you see. It replaces the count.
- A line runs between the names and the values of the settings, one cell after the longest name. A page where a value would reach it has none.
- R resets the row under the mouse even when the categories have the keys. Before, you had to click a row first.

## 1.4.0
- Section headings are drawn as Far draws them: a line across the page, joined to its frame, with the name in the middle.

## 1.3.9
- Color picker and lists have their lighter panel back, with half a cell of it around the frame. It stops just inside the double line of the page and never covers it.

## 1.3.8
- Color picker and lists look like the panels: the same dark background, their title on the frame, and nothing of the rows under them showing around the title.

## 1.3.7
- Color picker and lists end at their frame, so they no longer cover the page frame, and the picker sits a cell from the preview. The picked color has a line right around it.

## 1.3.6
- CameraTweaks 1.2.3: Sprint FOV increase goes in whole degrees.

## 1.3.5
- CameraTweaks 1.2.2: Camera has one row, "Sprint FOV increase": how many degrees your FOV widens when you sprint, 0 for none (the default). It replaces "No sprint FOV" and "Sprint FOV amount".

## 1.3.4
- Configs: "Include keybinds" is "Include controls". It covers sensitivity too (the game's and TrueSens), so a config from a friend leaves your sensitivity alone unless it is on. Off by default.

## 1.3.3
- The color picker is narrower and opens right under its row, beside the preview, so the preview shows the color while you pick it. The picked color has a line around it.
- The previews have the room they had in 1.3.0 again.

## 1.3.2
- Color pickers and lists stay inside the page. One that would cover the preview opens under it, so you see the color while you pick it.
- Per weapon: the weapon rows say what they are.

## 1.3.1
- The key bar keeps its keys in place: "R reset" comes last.
- Rows that act at once (Undo load, Save as new, Export, Import, the presets) have no ►. A ► opens a page.
- Keys show bare ("F2"). Brackets are for switches.
- The page panel is 59 whole cells with a cell between the panels, so rows have the same room on both sides.
- The previews sit on whole cells and rows: a cell of room inside each box and an even gap under each title.
- Effects: "No bullet casings" and "No near miss vignette" come first, without a heading.

## 1.3.0
- Players preview: "their own" shows once when neither a suit nor a hat is picked, and a note that is too long for its half goes on two lines. The two pictures have a gap between them.

## 1.2.9
- Hitmarker preview: turning on Kill hitmarker adds its hitmarker under the other two, which stay where they are.

## 1.2.8
- DorsthTweaks 1.4.1: "Shotgun color" is gone. The shotgun shows the same hitmarker as every other gun, in the bodyshot, headshot and kill colors.

## 1.2.7
- The crosshair, hitmarker and players previews are a box beside the rows again. Inside it are two named boxes: dark and light, or enemies and teammates.
- HUD > Hitmarkers: "Animation size" is named "Animation".

## 1.2.6
- DorsthTweaks 1.4.0: HUD > Hitmarkers has "Kill hitmarker". With it on, the hit that kills shows in the kill color. Off by default.

## 1.2.5
- New icon.

## 1.2.4
- The crosshair, hitmarker and players previews are under the rows of their page, as wide as a row. The rows of those pages use the full width.

## 1.2.3
- Box titles in the menu are centered.
- The crosshair and hitmarker previews sit clear of their frame and title, with a black half and a light half.

## 1.2.2
- Camera has "Sprint FOV amount": how much your FOV widens when you sprint and slide. 1 is the game's. It shows when No sprint FOV is off.
- The menu and README say "keybinds" where they said "keys".

## 1.2.1
- MatchStats 1.0.1: spectators of Straftat Tournaments are left out of the match stats, and every player is in them.

## 1.2.0
- Configs include your sensitivity: the game's own and TrueSens. A config saved before this leaves your sensitivity as it is.
- TrueSens 1.2.5: cm/360 goes down to 1 cm (was 5 cm).
- ViewmodelTweaks 2.0.7: with Performance viewmodel on, the placement preview of the AP mine, proximity mine and claymore shows where the mine goes again, on your crosshair.

## 1.1.9
- Match stats are now their own mod, MatchStats, and MONOLITH holds it like the others. If you turned them off, they stay off.
- Long names on the game's end of round and Tab screens stay on one line and shrink to fit, instead of wrapping over the score or running into the next name.
- Match stats keep the name of a player who left the lobby, instead of "player 4".
- Match stats leave out spectators (Straftat Tournaments spectator seats).
- R resets the setting under the mouse again. Before, it could reset the row the keyboard cursor was on.
- An extra jump key set to no key with Enter reads "not set", the same as its default, not "off".
- General has a Version line. The version is no longer at the end of the General text.
- General has a Credits list: everyone MONOLITH builds on, a line each with what and who.
- The kestrel line at the top of the README uses the same words as the menu.
- The match stats board on the victory screen stands in the victory room as a second wall, left of the blue wall and facing into the room. If the sign isn't there, it shows on the screen as before.
- The dll's description says what MONOLITH is, and each mod in it prints its name, version and "Dorsth was here." once in the BepInEx console at start.
- Removed code that was no longer used. Nothing you see changes.

## 1.1.8
- Replaces 1.1.7, an older build uploaded by mistake: Mod Menu's API is back, so mods that need Mod Menu load again.
- Other mods: key settings of other mods (like Spawn Viewer's Toggle Key) take the key you press. Before, pressing a key did nothing.
- Camera, No sprint FOV (CameraTweaks 1.1.9): switch it off and your FOV widens when you sprint and slide, like in the game. On by default, as before.
- Mod Menu's API is back in MONOLITH (ModMenu.dll), credited to kestrel: mods that need Mod Menu, like Spawn Viewer 2.1, load and show under Other mods again.
- The Viewmodel page, the Other mods page and the top of the README credit kestrel for Minimal Viewmodels Reborn and Mod Menu.
- The menu title is just MONOLITH. The version shows on the General page.
- Shorter README, with what MONOLITH has and how to use it.
- The dll's description is just "Dorsth was here." now. It said it held every Dorsth mod, and STRAFTH and Straftat Tournaments are not in it.

## 1.1.4
- MONOLITH no longer comes with a stand-in for Mod Menu. It works next to Mod Menu: install Mod Menu itself if a mod needs it. If you update by hand, delete ModMenu.dll from the MONOLITH folder.
- Without Mod Menu, Other mods leaves out sections named Internal or Hidden, the settings mods usually hide.

## 1.1.3
- With an extra jump on one scroll direction, swap weapons keeps the other one: jump on scroll down, swap on scroll up. Before, a jump anywhere on the wheel took the whole wheel from swap.
- Other mods that keep a key as text (like Spawn Viewer's Toggle Key) take a key press in the menu, the same as any other key setting.

## 1.1.2
- Match stats start over at every new match for every player. Before, only the host's reset, and a rematch kept counting from the last match.
- The match stats board flies up into the victory screen, and gets smaller when it wouldn't fit, so it never fills the screen.

## 1.1.1
- The update line in the main menu now says to close the game first: a mod manager can't replace a mod's files while the game is open.

## 1.1.0
- E opens and takes in the menu, next to Q for back and WASD to move. The key bar shows these keys. Arrows, Enter and Backspace still work.

## 1.0.9
- The update line no longer updates by itself: a click opens the Thunderstore page, and installed with a mod manager it says to update there. Thunderstore leaves updating to the mod manager.

## 1.0.8
- When a newer MONOLITH is on Thunderstore, a line in the game's main menu says so. A click updates it, a second click restarts the game. Installed with a mod manager (r2modman, Thunderstore Mod Manager, Gale): the line says to update there.
- The menu's title shows the version you have.
- The Dorsth and Defaults presets say what they really leave out: sensitivity and keys, keys and outline colors.

## 1.0.7
- Friendly fire when I host: the game's lobby option for friendly fire, kept between launches like enemy outlines.
- Join message: up to 120 letters with color, bold, italic, underline and strikethrough tags, which do not count toward the limit (DorsthTweaks 1.3.7).
- The match board column first blood is now first k-d.

## 1.0.6
- Performance viewmodel is no longer experimental: an imported config now sets it like any other setting (ViewmodelTweaks 2.0.4).
- The Dorsth preset has Performance viewmodel on.
- Credits: NoCameraRoll by Kevnator, the idea CameraTweaks builds on (CameraTweaks 1.1.8).

## 1.0.5
- README: the Fewer UI animations row no longer mentions the logo screen, and SwordStance is named as the old name of ViewmodelTweaks. 15 old Russian texts that nothing used are gone.
- Readme fixes in DorsthTweaks 1.3.6 and CombatSounds 1.1.6.

## 1.0.4
- New icon, 256 x 256.
- Readme: plainer wording about Mod Menu.
- Hide hats is now Hide dropped hats (NoGore 1.3.2). Your setting is kept.
- Match stats make no garbage per hit any more.
- Loading a config now sets Reduce VFX, graphics quality, the HUD and the other game settings right away, and the game's settings menu shows them. Before, they only took effect after a restart.
- No more warnings in the log about Mod Menu, GunSounds or weapon sounds that are not there (CombatSounds 1.1.5, DorsthTweaks 1.3.5, NoGore 1.3.3).
- The log only gets problems now: the notes from the FPS work (DorsthTweaks 1.3.4, ViewmodelTweaks 2.0.3) are written only with Detailed Log on in their settings files.
- Fewer UI animations no longer claims to skip the logo screen at start: the game shows it before any mod loads (DorsthTweaks 1.3.3).
- The round board no longer causes a 7 ms hitch when a round ends: it is made while the map loads, and only the names are measured letter by letter.
- Forced hats show again: the copy kept the wardrobe's own scripts, which switched it off.
- Forced hats come off like real ones: on a player who wears a hat when that hat is shot, on a player without one when that player is killed.
- The Thunderstore zips of 1.0.0 to 1.0.3 held Mod Menu itself instead of MONOLITH's own copy of its API: Mod Menu's window showed and other mods were missing from MONOLITH's menu. Fixed.

## 1.0.3
- Configs page reordered and renamed: Undo load (Redo load after it), Save as new, Export to clipboard, Import from clipboard, Include keybinds, then your saved configs under Saved, then Presets.

## 1.0.2
- Configs hold the game's own settings too (graphics, HUD, crosshair, audio, toggles) and every keybind. Sensitivity and what belongs to one PC stay out.
- Load keybinds: off by default; on, loading a config also sets its keybinds.
- Undo last load: back to what you had before the last load or import, keybinds included.

## 1.0.1
- Description and readme: MONOLITH replaces Mod Menu and Minimal Viewmodels Reborn, the settings of other mods are in its menu, and your settings come along when you switch.

## 1.0.0
- First public release.
- The match board sits centered in the free floor between the rematch signs and the health line, so it covers neither the 1st/2nd panel nor the signs.
- Stats boards: "-" and "/" keep their normal width ("4-0" read as "4 - 0").

## 0.10.11
- The match board is in the middle of the screen.

## 0.10.10
- Stats boards: columns are measured on the letters as drawn, so the gap after the names is the same as between the other columns.

## 0.10.9
- Stats boards: every digit is as wide as a 0, so numbers line up exactly on their right edge.

## 0.10.8
- Fixed a player in the lobby and Tab screen having no name row when an old row from your last lobby still held their player number (DorsthTweaks 1.3.2).

## 0.10.7
- Match stats: a kill right after you join mid match goes to the player who made it (it went to nobody).

## 0.10.6
- Fixed players showing up in the lobby without a name, picture or ready box after you left or got kicked from a lobby (DorsthTweaks 1.3.1).

## 0.10.5
- Stats boards: names left aligned, numbers right aligned so their digits line up. The name column is as wide as the longest name.
- The match board is centered under the podium and writes out kills, deaths and first blood.
- Letters the game's font can't draw are left out of names instead of showing as boxes.
- Dorsth profile updated: outline colors, gun sound volume, melee kill volume 150, frame cap off.
- Removed log lines that only helped during development.

## 0.10.4
- Stats boards: every column is left aligned under its header, and the padding is the same on both sides.
- The match board sits bottom right, clear of chat.
- Your own kills, deaths and damage show on the Tab screen too.
- The per-hit log line is gone: the counting matches the kill feed.

## 0.10.3
- Match stats: the kill that ends a take or round is counted before the round board is shown (its damage and kill were missing from the board).

## 0.10.2
- Stats boards: fixed column widths worked out from the text, the same gap between every column (no measuring, which squeezed the columns).
- Each counted hit is written to the BepInEx log ("Stats hit: ..."), to check the counting.

## 0.10.1
- Fixed the stats boards squeezing all columns together: columns are measured on the board's own text, and never narrower than their longest entry.

## 0.10.0
- Match board: no damage taken column; multi is called 2k again.

## 0.9.99
- Match stats: a hit is no longer missed when it is the first health change of a player (a one-shot kill could count nothing). Who dealt a hit is decided a frame later, so another player's damage no longer goes to whoever hit that player before.
- Stats boards: every column as wide as its widest entry plus the same gap; names take only the room they need.
- The match board is smaller and sits bottom left, clear of the podium and its sign.
- The game's FPS and ping texts are off while a board is up.

## 0.9.98
- Tab screen: kills, deaths and damage of the match so far over each name.
- Round-end screen: only the round board, no labels over the names (one set of numbers per screen).

## 0.9.97
- Board text sits on one baseline per row, so headers like "player" and "first kills" line up with "k" and "d".

## 0.9.96
- Board headers all lowercase, like the game's own round-end and Tab screens.

## 0.9.95
- Round board headers in whole words: kills, deaths, damage. Match board: k, d and adr stay (what every FPS scoreboard uses); open, 2k and alive are now first kills, multi and survived.

## 0.9.94
- The label over each name says kills and deaths ("kills 7   deaths 3"), in the color of the Tab screen's map line, a little bigger, and shows for every player (also one with nothing counted yet).

## 0.9.93
- The kill labels only move when their name moves (no canvas rebuild every frame), and the list of Tab rows they keep is emptied on every map.

## 0.9.92
- "kills: 7" over each name on the round-end screen and the Tab screen: a small label of its own, the game's names and layout stay as they are.

## 0.9.91
- Stats boards: names show without the game's text tags (<gradient=...>, <#FFF> and the like), the same rule as strafth.com. A long name gets smaller to fit before it is cut with "…".
- The match board sits on the left, clear of the podium on the victory screen.

## 0.9.90
- No more kill counts added to names on the round-end screen and the Tab screen: they broke the game's own layout. The round board shows the kills.

## 0.9.89
- The stats panel fits its text, with the same padding on every side. The round board sits the same distance from the left and top of the screen.

## 0.9.88
- Tab screen: the kills are added to the name shown, not to the player's name itself. Rows keep their avatars, buttons and places again.

## 0.9.87
- Match stats is one switch on the HUD page (the round board and match board no longer have their own).

## 0.9.86
- The Dorsth config no longer forces suits or hats.

## 0.9.85
- The stats boards have one dark see-through panel behind them, like the game's own boxes, and a lighter text shadow.

## 0.9.84
- The round board is smaller and sits higher, clear of the round-end screen.
- The Tab screen shows each player's kills this match next to their name, like the round-end screen.
- The Dorsth config is his current one.
- New melee kill sound: sword cut.

## 0.9.83
- Hide default playlists moved from Players to General.

## 0.9.82
- Reset works while a setting is being edited (a key being set, a list or the colors open): it stops the edit and resets.

## 0.9.81
- Reset sits right after the default in the box under the page. Key rows show their default too.
- Descriptions rewritten as plain sentences ("Scroll: back to the wheel" and similar shorthand is gone). Configs are called configs everywhere.

## 0.9.80
- The Menu page is General. Fewer UI animations moved there from HUD.
- No near miss vignette moved from Camera to Effects, Screen.
- Descriptions no longer repeat the default (the box shows it already). "From the next round" is said once, on the Players page.

## 0.9.79
- A changed setting shows Reset in the box under the page, next to its default. Click it, or press R.
- Reset this page is gone.

## 0.9.78
- R resets the setting under the mouse, else the selected one.

## 0.9.77
- The ↺ mark on changed rows is gone.

## 0.9.76
- One way to reset: R. The key bar shows "R reset" while the selected setting is changed. Right-click no longer resets.
- Reset this page: shown at the end of a page while something on it is changed. Enter twice.

## 0.9.75
- Swap weapons is the game's own Swap binding: both menus show the same key, and resetting it in either one puts it back on the scroll wheel. A key set in an older version moves over by itself.
- A changed setting has a ↺ at the end of its row. Click it to put that setting back to its default.

## 0.9.74
- Replaces Mod Menu. `ModMenu.dll` in the MONOLITH folder gives other mods Mod Menu's API, so a mod made for Mod Menu works the same way: hidden settings stay hidden, its description shows, and the rows it adds itself (headers, text, buttons, values) are on its page under Other mods, in the same order.
- Works on macOS ARM64: no asset bundles.

## 0.9.73
- Swap weapons shows the game's own binding (the scroll wheel) and a key set there replaces it. Scroll while it asks for a key: back to the wheel.
- Extra jump and Extra jump 2 are named Second jump key and Third jump key.

## 0.9.72
- Pages reordered and renamed: Sound is Audio, Mouse and Keys are one page (Controls), Profiles is Configs, Frame cap is FPS cap. Other mods is last and dimmer: it is not part of MONOLITH.
- Hide default playlists moved to Players, Lobby.
- Match stats: the round board shows that round only, plain text in the game's font, and stays 3 seconds longer. Each name on the round-end screen has that player's kills this match next to it.
- Ultimate Tweaks is part of DorsthTweaks. The Performance row is the same; `dorsth.straftat.ultimatetweaks.cfg` is no longer read.
- Removed: the Steam callback rate and the two movement check rates (no measured gain), and Test frame times (Ultimate Diag prints frame pacing instead).
- Without Mod Menu installed, searches through the loaded code no longer log a warning.

## 0.9.59 to 0.9.63
- Match stats, built from Kill Tracker: kills, deaths, damage, opening kills, trades, clutches. Shown between rounds and after the match.

## 0.9.52 to 0.9.58
- FPS cap with evenly spaced frames.
- The Mods page lists other mods the way Mod Menu does.
- One click acts on a row; the row under the mouse is shaded and described.
