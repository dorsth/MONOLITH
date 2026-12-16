# MONOLITH changelog

## Unreleased
- Menu: descriptions are much shorter, and every page has its options in the same order.
- Menu: a message you type has its own window with all of it. Typing goes on at its end instead of starting over.
- New page: Lobby. It has the lobby options and chat messages that were in General.
- New: the lobby browser can show the rank and score of each host and sort by it (both off by default), refreshes itself while it is empty, and has filters. Made by balu (MatchFilter).
- New: Minimum score, in Lobby. Players with a lower score are banned when they join a lobby you host, except your Steam friends. 0 by default: nobody is banned. Made by balu (AutoScoreBan).
- New: Killfeed icons, in HUD. Replaces text in the killfeed with icons, in a color you pick. Off by default, on in the balu and skipper presets. The icons are PNGs in the KillfeedIcons folder next to MONOLITH.dll, so you can replace them. Made by clodcan (KillfeedIcons).
- New: Opacity for the crosshair and for the hitmarkers, in Crosshair. The hex value of a color is six digits now. An opacity you had in the last two digits of a crosshair or hitmarker color moves to the new setting.
- Bullet trails have one opacity, the Opacity row in Effects. One that was in the last two digits of the trail color moves there. White trails then have each gun's own color again.
- Presets no longer change anything in Lobby, like they leave your sensitivity and volumes alone.
- New: balu and skipper, presets in Configs with the configs they play with. Like the others, they leave your sensitivity, keybinds, volumes and music alone.
- Match stats is now three switches: Round end stats, Tab stats and Match end stats. They are off by default. Your setting carries over: if Match stats was on, all three are on.
- Effects: Hide bodies and No blood are gone. The switches under them are their own, and all five are off by default. Your settings carry over.
- Menu: the Hitmarker style row no longer changes the first time you open the menu.
- Reduce VFX+: platforms that fall during a round come back the next round again. Animated parts of a map you can stand on or hit keep moving while off screen.
- Hitmarkers: a hit never waits for the hitmarker to be drawn.
- Menu: "not a picture" in the crosshair list is as small as "Default".
- Menu: the search no longer shows two crosshair settings that did nothing.
- Reduce VFX+: flickering lights flicker again after you turn it off.
- Reduce VFX+: charging a hand canon no longer writes hundreds of warnings a second to the game's log.
- Menu: sliders of other mods with very large numbers no longer jump to the wrong end.
- Menu: the help of No recoil recovery is in Russian too.
- Ultimate Tweaks: the test setting GC Between Takes is gone. It was off by default, and it made a longer stutter at the countdown and when you die.
- The hidden test setting Detailed Log and the code for testing are gone.
- Single camera viewmodel: the swing trail of your own katana shows again.
- Viewmodel, Per weapon: weapons go by their names in the game, like Pistol (was Gun), AK (was AK_K) and Torrent (was DF_Torrent). The weapons you set up stay as they are.
- Menu: the font comes with MONOLITH now, so the menu looks the same on every PC, Linux too. It looks almost the same as Consolas, the font it had on Windows.
- Menu: the title of a page sits in the middle of its green box.
- Menu: the title of a page always shows the page's own name, like the weapon under Per weapon. A long one lost it at the end.
- Menu: a long search shows what you typed last.
- Cleanup. Nothing changes in game.
- Menu: dragging a slider or a popup is smoother. Settings are saved when you let go of a slider.
- Menu: shorter descriptions that say what each option does.
- Hitmarkers: Line ends is now Hitmarker style.
- Hitmarkers: Spiked is new: each line starts round, then tapers to a point.
- Hitmarkers: Nail is new: like Spiked, but each line points at the middle of the screen.
- Hitmarkers: Solid default, Solid squared, Solid spiked and Solid nail are new: the same four styles without the dark rim.
- Hitmarkers: Squared and Spiked are as big as the game's hitmarker at 100%, with its dark rim, which gets thinner with Thickness. Before, they came out thicker and longer.
- Hitmarkers: Rounded is gone. If you used it, you get Solid default with twice the thickness, which looks like Rounded did. Saved and imported configs change the same way. Above 150% it comes out thinner, as thickness stops at 300%.
- Hitmarkers: Animation is now Hitmarker animation.
- Hitmarkers: Same headshot animation is gone. Headshots always pop bigger than bodyshots, as in the game.
- Hitmarkers: the hitmarker you are setting up shows in the middle of the screen, where a hit shows it, and in the Hitmarker style list as the style the cursor is on.
- Crosshair: Size shows % after its number, like 120%.
- Percents: hitmarker length, thickness, gap and animation, bullet trail width and opacity, prompt size, weapon sway and bob show as percents, 100% being the game's (was 1). Sound volumes show % too. Your settings stay as they are.
- Long names in a list, like a crosshair's, show in full instead of ending in "…".
- Sounds: 25 of the new hit sounds and 5 of the new kill sounds were too quiet, and are now about as loud as the rest.
- Configs: loading a config no longer logs 8 warnings about the game's settings menu.
- Menu: the keybinds of ChatCommands wait while the menu is open. Typing in the menu could run them.
- New installs: the crosshair starts as the game's own (it was dot), and No tilt, No landing shake and No jump shake start off. The settings and configs you have stay as they are.
- Dorsth preset: turns on the FPS cap of MONOLITH at 390. It had the number but left the cap off.

## 2.10.0
More crosshairs and sounds, and fixes.
MONOLITH comes with more crosshairs and sounds, crosshair size works in percent, and Configs has a new preset.
- Crosshair: 28 more crosshairs come with MONOLITH, 40 in all. They are added to your crosshair folder once, and one you delete stays gone.
- Crosshair: Size is a percent from 10 to 1000. At 100 one picture pixel is one screen pixel at any resolution, and a 1 pixel line stays 1 pixel wide. Your old size carries over (1 → 100), in saved configs too. At 1440p, 133 gives the old size.
- Audio: 28 more hit sounds and 12 more kill sounds come with MONOLITH.
- Audio: Hitsound and Headshot hitsound share the HitSounds folder, and Killsound and Melee killsound share KillSounds. Each keeps its own pick, and sounds in the old HeadHitSounds and MeleeKillSounds folders move over once. If you had Same as Hit or Same as Kill, you hear the same as before.
- New: SillyCitter69, a preset in Configs with the config SillyCitter69 plays with. Like the others, it leaves your sensitivity, keybinds, volumes and music alone.
- New: press / in an open list or picture list to search it by typing. Esc shows them all again.
- Performance: Engine tweaks give more FPS.
- Smaller fixes.
- Includes CameraTweaks 1.2.7, CombatSounds 1.3.0, DorsthTweaks 1.6.0, MatchStats 1.0.10, NoGore 1.3.9, TrueSens 1.2.10, ViewmodelTweaks 2.1.1, ezCrosshair 1.4.0.

## 2.9.5
The credit for Kevnator reads Camera movement.

## 2.9.4
Works with Mod Menu, and fixes.
- With [Mod Menu](https://thunderstore.io/c/straftat/p/kestrel/Mod_Menu/) by kestrel installed, Mod Menu loads and your other mods are set there, with everything their makers built for it. MONOLITH then has no Other mods page and is one row in Mod Menu, with its menu key and a button that opens it. Without Mod Menu nothing changes.
- vayknn: a new preset in Configs, the config vayknn plays with. Like Dorsth, it leaves your sensitivity, keybinds, hold or toggle switches, volumes and music alone.
- The update notice has an x that hides it until you restart the game.
- The menu no longer drops the frame rate the first time it opens.
- Loading a config no longer sets cm/360, ADS (aim down sights) multiplier and Scoped multiplier to the sensitivity numbers of the game.
- With No recoil recovery on, the weapon no longer drifts during a spray, and the camera settles at the speed of the gun in your hand.
- A map or the main menu loading while the menu is open no longer leaves the game paused.
- Smaller fixes.

## 2.9.3
The color popout works like the picture popouts.
- The colors have room around them.
- A click on a color picks it and closes the popout.
- Open folder in the picture popouts shows an open folder.

## 2.9.2
The Thunderstore page links the GitHub repo of MONOLITH.

## 2.9.1
README: the line about instant changes is gone. Nothing changes in game.

## 2.9.0
README: the menu key gets its own line. Nothing changes in game.

## 2.8.9
Cleanup. Nothing changes in game.

## 2.8.8
README: the [STREPLAY](https://thunderstore.io/c/straftat/p/1nf/STREPLAY/) section is gone. Nothing changes in game.

## 2.8.7
The icon has the colors of the menu, with the same drawing.

## 2.8.6
The Dorsth preset no longer sets the volumes or music of the game, only the sounds of MONOLITH.

## 2.8.5
README: Mod Menu and MONOLITH can be installed together. Nothing changes in game.

## 2.8.4
README: rewritten, with a picture of the menu. Nothing changes in game.
- Includes CameraTweaks 1.2.6, CombatSounds 1.2.1, DorsthTweaks 1.5.7, MatchStats 1.0.9, NoGore 1.3.8, TrueSens 1.2.9, ViewmodelTweaks 2.1.0, ezCrosshair 1.3.9.

## 2.8.3
The Dorsth preset is his current config.
- The preset also sets the FOV, brightness, graphics quality, HUD, volumes and crosshair of the game.
- Melee killsound is the game's own in the preset.
- Your sensitivity, keybinds and hold or toggle switches stay as they are, also with Include controls on.

## 2.8.2
Minimalist HUD color is called Minimal HUD color again.

## 2.8.1
ViewmodelTweaks, ezCrosshair and DorsthTweaks also show in STREPLAY replays on their own.
- Includes DorsthTweaks 1.5.6, ViewmodelTweaks 2.0.9, ezCrosshair 1.3.8.

## 2.8.0
Open folder ends each Hitsound, Killsound and Crosshair list, in place of the two Open folder rows.

## 2.7.9
STREPLAY works without MONOLITH-STREPLAY.
- STREPLAY replays and renders show your MONOLITH viewmodel, crosshair, hitmarkers and tracers. In the STREPLAY settings, set Viewmodel to Kestrel.
- With MONOLITH-STREPLAY still installed, MONOLITH switches it off for the session. It can be removed.
- Your viewmodel settings reach the replays (was the game's own viewmodel).

## 2.7.8
The menu clock is back, and fixes.
- The time shows in yellow over the top right corner of the page frame.
- Crosshair, line end, suit and hat pictures have a row of room around them, so the name in the frame no longer touches them.
- Open sounds folder on Audio has its own heading, Your own sounds (was under Kills).
- With Single camera viewmodel on, your mine or claymore placement preview stays in place while another player holds one (could show lower and closer).

## 2.7.7
Search no longer lists a weapon slot with no weapon.

## 2.7.6
A Per weapon slot shows the name of its weapon, and search finds it by that name.

## 2.7.5
Search finds what you can read.
- Results sit under their page name, in menu order.
- Search matches the name, heading and page as the menu shows them (was also all 32 weapon slots, up to 200 rows).
- No page is lit in the left list while you search.
- The mouse wheel scrolls past a long run of grey rows (stopped at the last row that could be picked).

## 2.7.4
Fixes for crosshair PNGs.
- A PNG over 256 pixels is scaled down to 256 and used (was skipped, with no crosshair drawn).
- When none of the MONOLITH crosshairs are in the Crosshairs folder, they are written there again at game start (the list held only your own PNGs).
- A file in the Crosshairs folder that is not a picture says so in its cell.

## 2.7.3
The first menu open after game start freezes for less time.

## 2.7.2
Cleanup. Nothing changes in game.

## 2.7.1
One page per category, and fixes.
- A page holds all its settings under headings: outfits on Players, prompts on HUD, taunt keys on Controls, lobby options on General. Only your weapons, configs and other mods open a page of their own.
- Crosshair, hitmarker line ends, suits and hats are picked from pictures, and colors open the same way. A popout can be dragged by its frame.
- Your hitmarker shows in the middle of the screen while the cursor or mouse is on one of its rows.
- Slide FOV increase and Sprint slide FOV increase: new sliders next to Sprint FOV increase, starting at the game's 15, 12 and 15 (was one number for all three).
- Hitmarkers > Animation goes down to 0, where they stay still and fade out. Static hitmarkers is gone: if it was on, Animation is 0, in saved and shared configs too.
- On a new install, Sensitivity in cm/360 and No recoil recovery are off, and your FOV widens on sprint and slide as in the game. Settings you have stay, and older configs load as before.
- New names: Weapon sway, Weapon bob, No recoil recovery (was Better recoil), Engine tweaks (was Ultimate tweaks), Single camera viewmodel (was Performance viewmodel), Minimalist HUD color (was Minimal HUD color).
- Smaller fixes.
- Includes CameraTweaks 1.2.5, CombatSounds 1.2.0, DorsthTweaks 1.5.5, TrueSens 1.2.8.

## 2.7.0
Cleanup. Nothing changes in game.
- Includes DorsthTweaks 1.5.4, MatchStats 1.0.8, TrueSens 1.2.7.

## 2.6.9
The kill camera no longer writes a log error when nobody is left alive.
- Includes DorsthTweaks 1.5.3.

## 2.6.8
Lower textures no longer writes errors to the log.
- Includes DorsthTweaks 1.5.2.

## 2.6.7
The Default crosshair sample no longer stretches its lines.

## 2.6.6
The crosshair row and its dialog are called Crosshair, and the list inside is Style.

## 2.6.5
The Default crosshair sample is drawn at its size on screen (was many times too large).

## 2.6.4
The Custom crosshair switch is gone: Default, first in Style, is the game crosshair, and a crosshair that was off is set to Default.
- Includes ezCrosshair 1.3.7.

## 2.6.3
The extra keys of 2.6.2 are gone: the menu keys are WASD or the arrows, E, Q, R, Tab, / and Esc.

## 2.6.2
[Far Manager](https://www.farmanager.com/) keys work next to WASD.
- Enter opens or selects.
- Home and End go to the first and last row.
- Ctrl+Down opens a list and Ctrl+PgUp goes back.
- Alt and a letter jumps to the next row or category that starts with it, and F10 closes the menu.

## 2.6.1
New key layout for the menu.
- A and D only change a value: a slider or the choice of a list.
- E flips a switch and opens a page.
- Q goes back, and Tab or E moves from the categories to the page.

## 2.6.0
Cleanup. Nothing changes in game.
- Includes DorsthTweaks 1.5.1, MatchStats 1.0.7, NoGore 1.3.7.

## 2.5.9
The Russian help of the four sound lists shows again.

## 2.5.8
The Remove link under a Per weapon page is gone, and R still removes the weapon.

## 2.5.7
The Players dialog with suits, hats and outline colors is called Appearance.

## 2.5.6
Auto GG: says your message in chat when a match ends, gg unless you change it.
- Includes DorsthTweaks 1.5.0.

## 2.5.5
Mute: new on Players, for the voice chat, text chat and taunts of other players.
- Includes DorsthTweaks 1.4.9.

## 2.5.4
A dropdown shadow falls over the page frame instead of being cut off at it.

## 2.5.3
The page under an open dialog keeps its sliders.

## 2.5.2
Dark and Light no longer jump a pixel while a dialog is dragged.

## 2.5.1
Kill hitmarker and Kill color are gone.
- Includes DorsthTweaks 1.4.8.

## 2.5.0
A dialog is as tall as its rows need, up to the screen height, with no scroll bar.

## 2.4.9
The whole menu is one dark color, #090A05.

## 2.4.8
Menu text no longer shakes while a dialog is dragged.

## 2.4.7
A click beside a dialog closes it and goes to what was clicked.

## 2.4.6
Hitmarkers move to the Crosshair page.
- Hitmarkers moved from HUD to the Crosshair page.
- The crosshair dialog is called Style.

## 2.4.5
R or a Remove link under the page removes a weapon from Per weapon, and the weapons under it move up one.

## 2.4.4
A dialog that gains or loses a row changes at the bottom, so the row under the mouse stays put.

## 2.4.3
A dropdown in a low dialog opens downward, down to the screen edge, instead of up over the samples.

## 2.4.2
Fixes for where the Color dialog sits.
- The Color dialog sits centered under its row (was lined up with the right end of the row).
- A dropdown or Color dialog that reaches past the menu is filled down to its frame (the game showed through).

## 2.4.1
A dropdown near the menu bottom shows fewer names, down to 4, instead of hanging over the key bar.

## 2.4.0
The Color dialog opens under its row, clear of the samples of its dialog.

## 2.3.9
Dialogs show their samples on top.
- Settings sit under the samples, so a dropdown never covers them.
- The Players dialog names Enemies again, under the samples.
- Dropdowns are only as wide as their longest name, at least 22 cells.

## 2.3.8
A dialog dragged out of the menu shows whole rows, and its dropdowns open beside it there (were cut off at the menu edge).

## 2.3.7
A dropdown shows up to 8 names at a time under its row, and the rest scroll (a long list jumped over the whole menu).

## 2.3.6
Every page opened from another page is a dialog, and a dialog opened from a dialog takes its place.

## 2.3.5
Lists and colors work as in Far Manager.
- Lists drop down as a box with no title, right under their row.
- Colors are picked in a Color dialog of their own in the middle of the menu.

## 2.3.4
The dark ground around the panels is back, and the whole menu is one ground.

## 2.3.3
Dialog parts are split by a line with the part name in the middle.

## 2.3.2
Fixes for dialogs.
- A dialog without samples, like those of other mods, is a row taller, so its last row no longer sits on the bottom frame.
- Dialog text no longer shakes while you drag the dialog.

## 2.3.1
The dark ground around and between the panels is gone, and the game shows there.

## 2.3.0
A dialog stays where you drop it and drags anywhere on screen, out of the menu too.

## 2.2.9
A dialog follows the mouse smoothly while dragged and settles on the grid when let go.

## 2.2.8
A dropdown hanging out of a dialog has its background and shadow (the part outside had none).

## 2.2.7
A dialog can no longer be dragged under the line at the menu bottom.

## 2.2.6
Each mod in Other mods opens its settings in its own dialog over the list.

## 2.2.5
Shadows and colors as in Far Manager.
- Shadows fall two cells right and one row down, darker, with what is under them still readable.
- Panels and dialogs have the STRAFTAT theme colors again.

## 2.2.4
Dialogs sit as in Far Manager.
- The cursor bar and popups stay inside the double frame of a dialog.
- A dialog opens in the middle of the whole menu.

## 2.2.3
Esc closes an open dialog, and a second Esc closes the menu.

## 2.2.2
Player looks and dragging in dialogs.
- A Players row opens a dialog with the suits, hats and outline colors of enemies and teammates, both samples side by side.
- The lobby options stay on the Players page.
- A dialog drags by its top line and opens mid-page again next time.

## 2.2.1
The Crosshair dialog sits in the middle of the page instead of over its row.

## 2.2.0
The crosshair look is set in a dialog.
- The Crosshair page has Custom crosshair and a Crosshair row.
- The Crosshair row opens a dialog with Style, Color, Size and the rest, and the Dark and Light samples under them.
- Q closes the dialog, and the page has its full width back.

## 2.1.9
The typing cursor is a bar along the bottom of the cell (was an underscore).

## 2.1.8
The drop shadow is back under the preview box and popups.

## 2.1.7
The row of an open popup stays lit (from 2.0.9 it was dimmed until it looked unmarked).

## 2.1.6
Typing in a field works like Far Manager.
- A field opens with its value in grey, and the first key you type replaces it. Backspace first keeps the value and edits it.
- Typed text is bright (was yellow).
- A blinking mint cursor shows where you type.

## 2.1.5
Dark and Light in the Crosshair and Hitmarkers previews have their own boxes again.

## 2.1.4
The line that splits the preview box stops at the inner frame line.

## 2.1.3
The preview box is split by one line joined to its frame, with no boxes inside, on the Crosshair, Hitmarkers and Players pages.

## 2.1.2
The preview box title and its first group no longer sit on top of each other.

## 2.1.1
The preview box and popups are slightly lighter.

## 2.1.0
Menu panels, the preview box and popups are a little lighter.

## 2.0.9
The row of an open popup stays marked, but dimmed.

## 2.0.8
The menu panels are darker, so the preview box and popups stand out.

## 2.0.7
The preview box and popups have no drop shadow.

## 2.0.6
Fewer errors in the log.
- A loose weapon when you join mid-match no longer writes an error.
- The two [SpawnViewer](https://thunderstore.io/c/straftat/p/suvilba/spawn_viewer/) warnings at game start are gone.
- Includes DorsthTweaks 1.4.7.

## 2.0.5
A cleaner log.
- "loaded. Dorsth was here." shows once, for MONOLITH (was once for each mod inside).
- The kills label on the Tab and round-end screens no longer writes an error every frame.
- Includes MatchStats 1.0.6.

## 2.0.4
Cleanup. Nothing changes in game.
- Includes CameraTweaks 1.2.4, CombatSounds 1.1.9, DorsthTweaks 1.4.6, MatchStats 1.0.5, NoGore 1.3.6, TrueSens 1.2.6, ezCrosshair 1.3.6.

## 2.0.3
Cleanup. Nothing changes in game.
- Includes ViewmodelTweaks 2.0.8.

## 2.0.2
Cleanup. Nothing changes in game.

## 2.0.1
In Configs, a clicked preset, Overwrite or Delete asks for a second click (was E).

## 2.0.0
The first Thunderstore release since 1.1.9.
- The menu has a new look after Far Manager, in the STRAFTAT colors, with scroll bars you can drag and previews in dialogs.
- WASD moves, E opens or selects, Q goes back and R resets, in lists and the color picker too. The mouse wheel works on the panel under the mouse.
- The color picker has 24 colors, a hex field and Default.
- Kill hitmarker with its color, Sprint FOV increase in degrees, Anisotropic filtering (on by default) and Include controls are new.
- Configs carry your sensitivity, the game's own and cm/360.
- Match stats show total damage and only the columns a 1v1, 2v2 or free-for-all can have, ordered by kills without teams.
- The brackets crosshair curves smoothly, and the star tips fade out.
- The SpawnViewer speed-up works with SpawnViewer 2.1.

## 1.10.2
Plainer counts on the match board.
- Takes won and survived show just the count.
- The victory board stands further left, clear of the rematch pillar.
- Includes MatchStats 1.0.4.

## 1.10.1
The victory board stands twice as far back in the room.
- Includes MatchStats 1.0.3.

## 1.10.0
A cleaner match stats board.
- Damage is the match total.
- Only the columns that can happen in a 1v1, free-for-all or 2v2 show, with takes won when there are no teams.
- Without teams, the boards are in order of kills.
- The victory board stands a little further back.
- Includes MatchStats 1.0.2.

## 1.9.9
The icon has the menu colors.

## 1.9.8
The star crosshair tips fade out, so its points no longer look square.
- Includes ezCrosshair 1.3.5.

## 1.9.7
Lists and the color picker use menu keys.
- WASD moves, E selects, Q cancels, and R resets a color with the picker still open. Arrows, Enter and Esc still work.
- Hex digits go in after a click on the field or a first digit.
- The mouse wheel acts on the panel under the mouse: it changes category over the categories and scrolls over the page.
- The first key after using the mouse acts on the row under the mouse.
- While typing a value, Backspace deletes, and a click away keeps the value (was dropped).
- A no longer goes back on a row it can't change, and the category panel has its own key bar, with Tab.

## 1.9.6
The SpawnViewer speed-up works with SpawnViewer 2.1 too.
- Includes DorsthTweaks 1.4.5.

## 1.9.5
Two small fixes.
- The help of the second and third jump keys is in Russian again.
- The Crosshairs folder in the download has the smooth brackets too (had the old copy).

## 1.9.4
Anisotropic filtering off really turns it off (it stayed on after the game set its quality).
- Includes DorsthTweaks 1.4.4.

## 1.9.3
Anisotropic filtering off also puts back the limits Unity had.
- Includes DorsthTweaks 1.4.3.

## 1.9.2
The brackets crosshair curves smoothly (its sides were flat in the middle).
- Includes ezCrosshair 1.3.4.

## 1.9.1
Anisotropic filtering: new on Performance and on by default, it keeps floors and other textures sharp at an angle.
- Includes DorsthTweaks 1.4.2.

## 1.9.0
Every crosshair and the size slider are back to how they were before 1.8.2.
- Includes ezCrosshair 1.3.3.

## 1.8.9
The crosshairs other than the brackets are exactly the first pictures again.
- Includes ezCrosshair 1.3.2.

## 1.8.8
The brackets crosshair is the reticle of the game, white instead of cream.
- Includes ezCrosshair 1.3.1.

## 1.8.7
The first crosshair pictures are back.
- Each crosshair is its first picture, made even on both sides.
- The brackets have no dark rim.
- The size slider is smooth again.
- Includes ezCrosshair 1.3.0.

## 1.8.6
Every crosshair is a clean shape again.
- Each has its first shape and size, the same on all four sides, with an even soft edge.
- Bigger sizes stay smooth.
- The crosshairs that come with MONOLITH are no longer copied into the Crosshairs folder, which is for your own.
- Includes ezCrosshair 1.2.9.

## 1.8.5
The brackets crosshair has no dark rim around its soft edge.
- Includes ezCrosshair 1.2.8.

## 1.8.4
A click outside the color picker hex field stops typing and drops a half-typed value.

## 1.8.3
The first crosshair pictures are back, and fixes.
- The crosshairs are the first pictures again, pixel for pixel with their soft edges, only made even on both sides.
- The hex field is no longer highlighted. A click on it starts typing.
- With the mouse, a page shows only the row under the mouse, and a key brings the cursor back.
- Enter and Backspace no longer work as E and Q, and the help says E where it said Enter.
- Includes ezCrosshair 1.2.7.

## 1.8.2
Every crosshair is drawn pixel by pixel with no soft edges, and its size goes in whole pixels so it stays sharp.
- Includes ezCrosshair 1.2.6.

## 1.8.1
A picked color stays when you click beside the color picker or close the menu, and Esc still puts back the old one.

## 1.8.0
The color picker has three rows of colors.
- A Default button sits under the hex value, and Previous is gone.
- The hex value waits selected with a blinking cursor after it.
- The Default button lights up exactly over its text.

## 1.7.9
The panels are #131411, the same as the ground around them.

## 1.7.8
The color picker has 16 colors in two rows, with Default and Previous.

## 1.7.7
The version on the bottom frame has no dark block under it.

## 1.7.6
Colors taken from Far Manager.
- The clock and the titles have no dark block above the frame.
- The yellow is #F1FAC3.

## 1.7.5
Regular text is #ADB3AC.

## 1.7.4
Bright titles and values are #FCFEF9.

## 1.7.3
Other mods in the side menu is #5F605D, the color Far Manager gives hidden files.

## 1.7.2
Yellow, the ground between panels, the cursor row and inactive titles take colors of the STRAFTAT palette.

## 1.7.1
The clock sits over the top right corner.

## 1.7.0
The yellow is back to how it was.

## 1.6.9
The yellow is paler.

## 1.6.8
Titles, headings and the clock are bold.

## 1.6.7
A clock and the old key bar.
- The key bar at the bottom is back to how it was.
- Values not at their default are no longer yellow.
- A clock shows in yellow at the top right of the menu.

## 1.6.6
The menu font is Cascadia Mono, with Consolas where it is missing.

## 1.6.5
Changed values show in yellow.
- A setting not at its default shows its value in yellow.
- Beside the hex value, the color picker shows the order of its digits, and Default and Previous to go back to with a click.

## 1.6.4
The color picker has 32 colors in four rows: grays, then eight colors light, full and dark.

## 1.6.3
The key bar shares its width evenly between the keys, each word in a box.

## 1.6.2
The color picker has 32 colors.
- The colors sit in four rows: a light row, and a row of the colors in between, such as orange, pink and purple.
- Typing a hex value works again.

## 1.6.1
A simpler color picker.
- The 16 colors sit in two rows, with a hex field you type over for any other color.
- Delete sets the default.
- No dot and no buttons.

## 1.6.0
Colors matched to Far Manager.
- Menu colors match Far Manager with the STRAFTAT theme, one to one.
- The dots of a scroll bar are centered on it.

## 1.5.9
The menu takes the STRAFTAT Far Manager theme.
- Panels, frames, headings and keys have the colors of the theme.
- The color picker has the 16 console colors, Default, a dot on the color in use, a hex field, and Set, Reset and Cancel.
- A picked color shows at once. Set or Enter keeps it, Cancel or Esc puts back what was there, and Reset or Delete sets the default.

## 1.5.8
List rows have the same room on all four sides inside the frame.

## 1.5.7
Scroll bars sit inside the frame, with a dotted track, a block for the part shown and arrows at the ends.

## 1.5.6
Lists and the color picker are centered under their row.

## 1.5.5
Scroll bars sit exactly on the double line of the frame.

## 1.5.4
Lists scroll with the mouse.
- The mouse wheel scrolls a list and leaves the setting alone.
- Scroll bars can be dragged: in a list the bar scrolls the list, on a page it moves the cursor.

## 1.5.3
Lists and the color picker fit the page.
- Lists are as wide as their row, so they hide whole rows, never half a name.
- Beside a preview, lists and the color picker stop a cell short of it.
- The color picker has a cell of room inside its frame, with its hex value on the bottom line.
- A long list has a scroll bar on its right frame (was a count).

## 1.5.2
The shadow of the preview and popups is 50% black.

## 1.5.1
Small menu polish.
- The ▼ of a list or color is in the value color.
- The preview dialog and its groups are capitalized: Preview, Dark, Light, Enemies, Teammates.
- The preview dialog has a cell of room on both sides.

## 1.5.0
Color pickers and lists have the shadow of the preview dialog.

## 1.4.9
Section headings are their name alone, centered and in yellow.

## 1.4.8
The preview is a dialog over the page.
- The preview has a shadow, its own lighter ground, a double frame named Preview and two named groups inside.
- The version is on the bottom line of the MONOLITH panel again, and off General.

## 1.4.7
The preview is one box.
- The dark and light halves sit inside one box named Preview, with no frames of their own.
- The version is back on General.

## 1.4.6
The color picker is exactly as wide as its row.

## 1.4.5
The color picker is a narrow column under the value, a column per shade and a row per hue.

## 1.4.4
Beside a preview, a section line runs into the preview frame.

## 1.4.3
A sub-page opens on its first setting.

## 1.4.2
The line between names and values is gone again.

## 1.4.1
Scroll bars, and the version on the frame.
- The version is on the bottom line of the MONOLITH panel, and the Version row on General is gone.
- A long page has a scroll bar on its right frame (was a count).
- A line runs between the setting names and values.
- R resets the row under the mouse even when the categories have the keys.

## 1.4.0
Section headings are a line across the page with the name in the middle.

## 1.3.9
The color picker and lists have their lighter panel back, inside the page frame.

## 1.3.8
The color picker and lists have the dark background of the panels, with their title on the frame.

## 1.3.7
Popups end at their frame.
- The color picker and lists no longer cover the page frame.
- The color picker sits a cell from the preview.
- The picked color has a line right around it.

## 1.3.6
Sprint FOV increase goes in whole degrees.
- Includes CameraTweaks 1.2.3.

## 1.3.5
Sprint FOV increase: degrees your FOV widens when you sprint, 0 for none (the default), in place of No sprint FOV and Sprint FOV amount.
- Includes CameraTweaks 1.2.2.

## 1.3.4
Include keybinds is now Include controls: off by default, a config then leaves your sensitivity and keybinds alone.

## 1.3.3
The color picker opens under its row.
- The picker is narrower, so the preview shows the color while you pick it.
- The picked color has a line around it.
- The previews have the room they had in 1.3.0 again.

## 1.3.2
Color pickers and lists stay inside the page.
- A color picker or list that would cover the preview opens under it, so you see the color while you pick it.
- The weapon rows of Per weapon say what they are.

## 1.3.1
The menu layout sits on whole cells.
- The key bar keeps its keys in place, with R reset last.
- Rows that act at once have no ►, and a ► opens a page.
- Keys show bare, like F2, and brackets are for switches.
- Rows have the same room on both sides of the page.
- Effects: No bullet casings and No near miss vignette come first.

## 1.3.0
Fixes for the Players preview.
- The preview says "their own" once when no suit or hat is picked.
- A note too long for its half goes on two lines.
- The two pictures have a gap between them.

## 1.2.9
Kill hitmarker on adds its hitmarker to the preview, under the other two.

## 1.2.8
Shotgun color is gone: the shotgun shows the same hitmarker colors as every other gun.
- Includes DorsthTweaks 1.4.1.

## 1.2.7
The previews sit beside the rows again.
- The crosshair, hitmarker and players previews are a box beside the rows, with dark and light or enemies and teammates inside.
- Animation size on Hitmarkers is now Animation.

## 1.2.6
Kill hitmarker: the hit that kills shows in the kill color, off by default.
- Includes DorsthTweaks 1.4.0.

## 1.2.5
MONOLITH has a new icon.

## 1.2.4
The previews sit under the rows of their page, and those pages use the full width.

## 1.2.3
Box titles are centered.
- The titles of the boxes are centered.
- The crosshair and hitmarker previews sit clear of their frame and title, with a black half and a light half.

## 1.2.2
A new setting for sprint FOV.
- Sprint FOV amount: how much your FOV widens on sprint and slide. 1 is the game's own, and the row shows when No sprint FOV is off.
- The menu and README say keybinds where they said keys.

## 1.2.1
Spectators of [Straftat Tournaments](https://thunderstore.io/c/straftat/p/Dorsth/Straftat_Tournaments/) are left out of the match stats, and every player is in them.
- Includes MatchStats 1.0.1.

## 1.2.0
Configs include your sensitivity, and fixes.
- Configs hold the sensitivity of the game and cm/360. A config saved before leaves your sensitivity as it is.
- cm/360 goes lower: 5 cm → 1 cm.
- With Single camera viewmodel on, the AP mine, proximity mine and claymore placement preview shows where the mine goes again.
- Includes TrueSens 1.2.5, ViewmodelTweaks 2.0.7.

## 1.1.9
Match stats are their own mod.
- If you turned match stats off, they stay off.
- Long names on the round-end and Tab screens stay on one line and shrink to fit.
- Match stats keep the name of a player who left (was "player 4"), and leave out Straftat Tournaments spectator seats.
- On the victory screen the board stands in the room, left of the blue wall. Without the sign it shows on screen as before.
- R resets the setting under the mouse again (could reset the row of the keyboard cursor).
- A Second jump key or Third jump key set to no key reads "not set", like its default (was "off").
- General has a Version line and a Credits list.
- Includes MatchStats 1.0.0.

## 1.1.8
Replaces 1.1.7, an older build uploaded by mistake.
- Mods made for Mod Menu, like Spawn Viewer 2.1, load and show under Other mods again.
- Key settings of other mods, like the Toggle Key of Spawn Viewer, take the key you press (pressing a key did nothing).
- No sprint FOV: switch it off and your FOV widens on sprint and slide as in the game. On by default, as before.
- The Viewmodel and Other mods pages credit kestrel for [Minimal Viewmodels Reborn](https://thunderstore.io/c/straftat/p/kestrel/Minimal_Viewmodels_Reborn/) and Mod Menu.
- The menu title is just MONOLITH, and the version shows on General.
- Includes CameraTweaks 1.1.9.

## 1.1.4
Works next to Mod Menu.
- MONOLITH no longer stands in for Mod Menu. Install Mod Menu itself if a mod needs it.
- Updating by hand: delete ModMenu.dll from the MONOLITH folder.
- Without Mod Menu, Other mods leaves out sections named Internal or Hidden, the settings mods usually hide.

## 1.1.3
Fixes for keys.
- With a jump key on one scroll direction, Swap weapons keeps the other: jump on scroll down, swap on scroll up (a jump took the whole wheel).
- Key settings of other mods that keep the key as text, like the Toggle Key of Spawn Viewer, take a key press.

## 1.1.2
Fixes for match stats.
- Stats start over at every new match for every player (only the host reset, and a rematch kept counting).
- The match stats board flies up into the victory screen and gets smaller when it would not fit.

## 1.1.1
The update notice says to close the game before updating.

## 1.1.0
E opens and selects in the menu, next to Q for back and WASD to move, and arrows, Enter and Backspace still work.

## 1.0.9
The update notice no longer updates by itself: a click opens the Thunderstore page, or it says to update in your mod manager.

## 1.0.8
Update notice in the main menu.
- When a newer MONOLITH is on Thunderstore, a line in the main menu says so. A click updates it, and a second click restarts the game.
- Installed with a mod manager, the line says to update there.
- The menu title shows the version you have.
- The Dorsth and Defaults presets say what they leave out.

## 1.0.7
New lobby options and a join message.
- Friendly fire when I host: the lobby option of the game for friendly fire, kept between launches like enemy outlines.
- Join message: up to 120 letters, with color, bold, italic, underline and strikethrough tags that don't count toward the limit.
- The first blood column of the match board is now first k-d.
- Includes DorsthTweaks 1.3.7.

## 1.0.6
Single camera viewmodel is no longer experimental.
- An imported config sets Single camera viewmodel like any other setting.
- The Dorsth preset has Single camera viewmodel on.
- Credits: [NoCameraRoll](https://thunderstore.io/c/straftat/p/Kevnator/NoCameraRoll/) by Kevnator, the idea CameraTweaks builds on.
- Includes CameraTweaks 1.1.8, ViewmodelTweaks 2.0.4.

## 1.0.5
README: the Fewer UI animations and SwordStance lines are fixed. Nothing changes in game.
- Includes CombatSounds 1.1.6, DorsthTweaks 1.3.6.

## 1.0.4
Configs apply at once, and fixes.
- Loading a config sets Reduce VFX, graphics quality, the HUD and the other settings of the game right away, and the settings menu of the game shows them (needed a restart).
- Forced hats show again and come off like real ones: when that hat is shot on a player who wears one, on death for a player without one.
- Hide hats is now Hide dropped hats. Your setting is kept.
- The round board no longer causes a 7 ms hitch at round end.
- Fewer UI animations no longer claims to skip the logo screen.
- The download no longer holds Mod Menu itself, which showed its window and left other mods out of the menu (1.0.0 to 1.0.3).
- MONOLITH has a new icon, 256 x 256.
- Smaller fixes.
- Includes CombatSounds 1.1.5, DorsthTweaks 1.3.5, NoGore 1.3.3, ViewmodelTweaks 2.0.3.

## 1.0.3
The Configs page has a new order: Undo load, Save as new, Export to clipboard, Import from clipboard and Include keybinds, then Saved and Presets.

## 1.0.2
Configs hold the game settings and keybinds.
- A config holds the settings of the game and every keybind. Sensitivity and what belongs to one PC stay out.
- Load keybinds: off by default. When on, loading a config also sets its keybinds.
- Undo last load: back to what you had before the last load or import, keybinds included.

## 1.0.1
README: says what MONOLITH replaces. Nothing changes in game.

## 1.0.0
The first release of MONOLITH.
- The match board sits centered in the free floor between the rematch signs and the health line.
- On the stats boards, "-" and "/" keep their normal width ("4-0" read as "4 - 0").

## 0.10.11
The match board is in the middle of the screen.

## 0.10.10
The stats boards have the same gap after the names as between the other columns.

## 0.10.9
Numbers on the stats boards line up exactly on their right edge.

## 0.10.8
Every player in the lobby and Tab screen has a name row (an old row could hold a player number).
- Includes DorsthTweaks 1.3.2.

## 0.10.7
A kill right after you join mid-match counts for the player who made it (went to nobody).

## 0.10.6
Players no longer show in a lobby without a name, picture or ready box after you left or got kicked from a lobby.
- Includes DorsthTweaks 1.3.1.

## 0.10.5
The stats boards line up, and fixes.
- Names are left aligned and numbers right aligned, and the name column is as wide as the longest name.
- The match board is centered under the podium and writes out kills, deaths and first blood.
- Letters the game font can't draw are left out of names instead of showing as boxes.
- The Dorsth preset sets outline colors, gun sound volume, Melee killsound volume 150 and FPS cap off.

## 0.10.4
Your stats on the Tab screen.
- Your own kills, deaths and damage show on the Tab screen too.
- Every column of the stats boards is left aligned under its header, with the same padding on both sides.
- The match board sits bottom right, clear of chat.

## 0.10.3
The kill that ends a take or round counts before the round board shows.

## 0.10.2
The stats board columns have fixed widths with the same gap between them.

## 0.10.1
The stats board columns are never narrower than their longest entry.

## 0.10.0
Match board columns changed.
- The match board has no damage taken column.
- Multi is called 2k again.

## 0.9.99
Match stats count every hit.
- A hit is no longer missed when it is the first health change of a player, so a one-shot kill counts.
- Damage of another player no longer goes to whoever hit that player before.
- Every column of the stats boards is as wide as its widest entry plus the same gap.
- The match board is smaller and sits bottom left, clear of the podium and its sign.
- The FPS and ping texts of the game are off while a board is up.

## 0.9.98
Match stats on the Tab screen.
- The Tab screen shows the kills, deaths and damage of the match so far over each name.
- The round-end screen shows only the round board, with no labels over the names.

## 0.9.97
The board headers line up with the k and d columns.

## 0.9.96
The board headers are all lowercase, like the round-end and Tab screens of the game.

## 0.9.95
The board headers are renamed.
- The round board headers are whole words: kills, deaths, damage.
- On the match board, open, 2k and alive are now first kills, multi and survived.

## 0.9.94
The label over each name says kills and deaths, for every player.

## 0.9.93
Kill labels move only when their name moves.

## 0.9.92
A small kills label sits over each name on the round-end and Tab screens.

## 0.9.91
The stats boards show plain names.
- Names show without the color and style tags of the game.
- A long name gets smaller before it is cut with "…".
- The match board sits on the left, clear of the podium on the victory screen.

## 0.9.90
Kill counts are no longer added to names on the round-end and Tab screens (they broke the layout), and the round board shows the kills.

## 0.9.89
The stats panel fits its text with the same padding on every side.

## 0.9.88
Tab screen rows keep their avatars, buttons and places with the kills added.

## 0.9.87
Match stats is one switch on the HUD page.

## 0.9.86
The Dorsth preset no longer forces suits or hats.

## 0.9.85
The stats boards have one dark see-through panel behind them.

## 0.9.84
A smaller round board, and more.
- The round board is smaller and higher, clear of the round-end screen.
- The Tab screen shows the kills of each player this match next to their name.
- The Dorsth preset is his current config.
- Melee killsound has a new sound, sword cut.

## 0.9.83
Hide default playlists moved from Players to General.

## 0.9.82
R resets a setting while it is being edited.

## 0.9.81
Reset sits next to the default.
- Reset sits right after the default in the box under the page.
- Key rows show their default too.
- The help is in plain sentences, and configs are called configs everywhere.

## 0.9.80
The Menu page is called General.
- Fewer UI animations moved there from HUD.
- No near miss vignette moved from Camera to Effects.
- The help no longer repeats the default.

## 0.9.79
Reset for each setting.
- A changed setting shows Reset in the box under the page, next to its default. A click or R resets it.
- Reset this page is gone.

## 0.9.78
R resets the setting under the mouse, else the selected one.

## 0.9.77
The reset mark on changed rows is gone.

## 0.9.76
R is the one way to reset.
- The key bar shows R reset while the selected setting is changed.
- Right-click no longer resets.
- Reset this page shows at the end of a page while something on it is changed.

## 0.9.75
Swap weapons is the game's Swap binding.
- Both menus show the same key.
- Resetting Swap weapons in either menu puts it back on the scroll wheel.
- A key set in an older version moves over by itself.
- A changed setting has a reset mark at the end of its row.

## 0.9.74
Works without Mod Menu installed.
- Mods made for Mod Menu work the same, under Other mods.
- Their hidden settings stay hidden, and their descriptions and extra rows show in order.
- MONOLITH works on macOS ARM64.

## 0.9.73
Swap weapons shows the binding of the game.
- Swap weapons is on the scroll wheel, and a key set there replaces it.
- Scrolling while Swap weapons asks for a key puts it back on the wheel.
- Extra jump and Extra jump 2 are called Second jump key and Third jump key.

## 0.9.72
Pages reordered and renamed.
- Sound is Audio, Mouse and Keys are one page, Controls, Profiles is Configs, and Frame cap is FPS cap. Other mods is last.
- Hide default playlists moved to Players.
- The round board shows that round only, in the game font, 3 seconds longer, and each name on the round-end screen has the kills of that player this match.
- Engine tweaks is part of DorsthTweaks, and its old settings file is no longer read.
- Three Engine tweaks settings with no measured gain and Test frame times are gone.

## 0.9.63
Match stats: kills, deaths, damage, opening kills, trades and clutches, between rounds and after the match.

## 0.9.58
FPS cap and an Other mods page.
- FPS cap keeps the frames evenly spaced.
- The Other mods page lists other mods the way Mod Menu does.
- One click acts on a row, and the row under the mouse is shaded and described.
