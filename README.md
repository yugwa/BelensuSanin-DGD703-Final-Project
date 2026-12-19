# Room 703

> A dark 2D escape game inside a pop-up book: find five clues in a paper room, solve one code and get out before time runs out.

**Name:** Belensu Sanin · **Student No:** 240404048 · **GitHub:** [yugwa](https://github.com/yugwa)
**Unity version:** 6000.3.10f1
**Figma board:** [Room 703 board](https://www.figma.com/design/ECahbeoagkojTRghCxmSQw/Untitled?node-id=0-1)
**Gameplay video:** `Video/Belensu-Sanin-Gameplay.mp4`

## 1\. Concept

An old cabinet hides a shelf of books. Open it with the key, choose the Room 703 book, and a paper room pops up from the pages. Its door has a four-digit lock. Click on the furniture to find five clues. Four of them show a symbol and a digit, and the fifth shows the order of the symbols. Put them together to solve the one code that opens the door.

## 2\. Core Mechanic

* **The player:** clicks paper objects in a 2D pop-up room to find clues and a key, then enters the code on the door lock.
* **Win when:** the correct four-digit code is entered.
* **Lose when:** the 5-minute timer runs out, or all 3 lives are lost (each wrong code costs 1 life).

**The five clues**

|#|Where|What it shows|
|-|-|-|
|1|Behind the painting|Skull + digit|
|2|Under the armchair cushion|Eye + digit|
|3|Inside the old suitcase|Moth + digit|
|4|In a jar on the shelf|Moon + digit|
|5|In the locked drawer (the key is in the vase)|The order of the four symbols|

## 3\. Controls

|Key / Input|Action|
|-|-|
|Left mouse button|Drag the key to the cabinet (start screen), choose the book, search objects, use the key, press lock and UI buttons|
|ESC|Pause / Resume|

## 4\. UI Vision

* **What should the UI feel like?** Dark, tense and hand-made: thick black ink lines, worn paper and old metal, like objects found in an abandoned hotel. The menu is a real cabinet and the game is a real pop-up book.
* **Which games inspired the UI?**

  * *Daily Room Escape*: the always-visible inventory and simple click-to-search play.
  * *Nadir* (suitcase card shop): heavy ink outlines, a real object used as a menu panel, dark red and teal.
  * Fish market game (image reference, title unknown): parchment panels, item slots along the top, the timer in the centre.
  * *Silent Hill f* (item screen): a found item shown close up on a dark background with a short description.
  * *Jekyll \& Hyde* (backpack screen): torn paper buttons.
  * *Silent Hill f* (room key with a number tag): the idea for the "703" logo.
  * My own Settings drawing: torn paper with - / + buttons and holes that light up. The Settings screen follows its layout.
  * Fairy tale carousel and pop-up books (image references): flat paper layers that make a small scene look deep.
* **How does the UI help the player?** Time, lives and the five clue slots are always visible, so the player knows at a glance what is found and what is missing. The background stays dark, so paper-coloured items stand out as important.

## 5\. Style Guide

|Item|Choice|
|-|-|
|Font(s)|1942 Report (all text)|
|Colours|#0D0B0E (background), #4A1519 (dark red), #1F3A44 (teal), #D9C7A3 (parchment, text), #C8963E (brass, highlights)|
|Button style|Torn cream paper, thin ink outline, dark typewriter text, 9-sliced|
|Art style|2D, hand-drawn, heavy black shadows, few flat colours, paper panels|
|Reference resolution|1920 × 1080, Match 0.5|

## 6\. Project Structure

```
Assets/
  Scenes/     Splash, MainMenu, Game
  Scripts/    one script per class
  Art/UI/     buttons, panels, icons, backgrounds
  Fonts/      font files and TMP font assets
  Prefabs/    reusable UI pieces
  Audio/      music
Video/        Belensu-Sanin-Gameplay.mp4
```

* **Scenes in Build order:** 0 Splash · 1 MainMenu · 2 Game
* **Naming:** PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Play.png`, `PauseMenu.cs`)

## 7\. Screen List

|#|Screen|What's on it|Goes to|Status|
|-|-|-|-|-|
|1|Splash|Logo, loading bar|Main Menu (auto)|Done|
|2|Main Menu|Title, Play, Settings, Quit, the 703 key, the closed cabinet. After Play, the key opens the cabinet. The door shelves hold the books (only the Room 703 book can be opened)|Game (Room 703 book), Settings|Done|
|3|Settings|Sound level (- / +), music level (- / +), quality (arrows), Back, close (X)|Main Menu / Pause|Done|
|4|Game Play|Pop-up book room, five clue slots (0/5), time, lives, key slot, Pause button|Pause, Game Over / Win|Done|
|5|Pause|Resume, Restart, Settings, Main Menu|Game Play, Settings, Main Menu|Done|
|6|Game Over / Win|Result, clues found, time left, Restart, Main Menu|Game Play, Main Menu|Done|

**Status:** Planned / Wireframed / In Unity / Done

## 8\. Juice List

|#|Where|Effect|Trigger|DOTween|Status|
|-|-|-|-|-|-|
|1|Main Menu buttons|Punch scale|Click|DOPunchScale|Done|
|2|Title|Breathing|Always (loop)|DOScale + Yoyo|Done|
|3|Splash bar|Fill, then punch|Scene start|DOFillAmount, DOPunchScale|Done|
|4|Clue slot|Pop|Clue found|DOPunchScale|Done|
|5|Door lock|Shake|Wrong code|DOShakeAnchorPos|Done|
|6|Game Over / Win panel|Scale in + fade|Game ends|DOScale (Ease.OutBack), DOFade|Done|
|7|Start screen key|Pulses, then snaps into the keyhole|Play is clicked, key is dropped|DOScale + Yoyo, DOAnchorPos|Done|
|8|Cabinet|Shake, then 5 hand-drawn frames open the doors|Key is used|DOShakeAnchorPos|Done|
|9|Room 703 book|Pulses|Cabinet is open|DOScale + Yoyo|Done|
|10|Pop-up room|Paper objects stand up one by one|Book opens|DOScaleY (Ease.OutBack)|Done|
|11|Splash logo|Grows and fades in|Scene start|DOScale (Ease.OutBack), DOFade|Done|
|12|Splash screen|Fades to black|Loading bar is full|DOFade|Done|
|13|Settings panel|Pops and fades in, closes faster|Settings / Back clicked|DOScale (Ease.OutBack), DOFade|Done|
|14|Pause panel|Pops in while the game is stopped|ESC / Pause button|DOScale (Ease.OutBack)|Done|
|15|Lives text|Pop|Life lost|DOPunchScale|Done|
|16|Settings level dots|Punch when they light up or go dark|- / + clicked|DOPunchScale|Done|

## 9\. Playtest

(Played in class on 17 December.)

* Testers: Ecem Nur Burgu, Ömer Efe Harbili
* What confused them:

  * Ecem got a little stuck while working out the door code. Ömer had no problem with it.
  * Ecem said the look of the Settings screen should change.
  * The title, the buttons and the clue slots were too big.
* What they liked: Both liked the game, and both liked the cabinet opening scene the most.
* What I changed after the test:

  * Made the title, the buttons and the game HUD smaller.
  * Redesigned the Settings panel: torn paper like the rest of the menu, a dark background behind it, and hand-drawn - / + buttons, glowing holes and arrows instead of plain controls.
  * Numbered the order clue (1 Moon, 2 Skull, 3 Eye, 4 Moth), so it is clear which digit comes first.

## 10\. AI Use

I used Claude (Anthropic, Claude Code) as an assistant in this project. It helped with:

* writing the C# scripts and building the Unity scenes,
* drawing the simple UI pieces: paper button, paper panels, Settings buttons, dots and arrows (after my own Settings drawing), and the light,
* arranging the Figma board and writing this README in English.

My own work: the idea and design decisions, the five cabinet drawings, the bookshelves, the 703 key, the Settings screen drawing, the choice of references, the sizes after the playtest, and the playtest itself.

## 11\. Credits \& Licences

|Asset|Author / Source|Licence|
|-|-|-|
|Cabinet, bookshelf, key and Settings screen drawings|Belensu Sanin|Own work|
|1942 Report font|Johan Holmdahl, free-typewriter-fonts.com|Free to use, see `Report1942License.txt`|
|DOTween|Demigiant, Unity Asset Store|Free version, see its readme|
|TextMesh Pro|Unity|Included with Unity|
|"Son of the Dust" (menu music)|Black Casino and the Ghost, album *Some Dogs Think Their Name Is No* (2013), [YouTube Music](https://music.youtube.com/watch?v=AF5koueCfDs)|Commercial release, ℗ Lucky Machete. Not a free licence; used only in this class project|
