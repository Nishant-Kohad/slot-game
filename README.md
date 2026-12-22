# Slot Machine Game

**Play online:** [https://nishant-kohad.github.io/slot-game/](https://nishant-kohad.github.io/slot-game/)

> For the best view, click the fullscreen button in the bottom-right corner of the game.

A basic 3-reel slot machine built in Unity 6 (6000.1.15f1) and exported to WebGL.

## Game Overview

The player starts with 100 credits, and each spin costs 10. The player clicks the **Spin** button. All three reels start spinning, then stop one at a time, each on a symbol chosen in advance by the game. The four symbols are a red 7, cherries, a bell, and a BAR.

A player wins when all three reels show the same picture. The win pays the bet multiplied by that symbol's payout, and the credits are added to the balance. The result is shown on screen as **WIN! +amount** or **No win, try again**.

## Payouts

Each spin costs 10 credits. You start with 100 credits.

| Symbol | Payout (× bet) |
| --- | --- |
| Red 7 | 50 |
| Cherries | 5 |
| Bell | 10 |
| BAR | 3 |

A win is three matching symbols. For example, three cherries pays 5 × 10 = 50 credits.

## How to Run the WebGL Build

The build is in `Build/WebGL`. Browsers block WebGL files opened directly from disk, so run it from a local server:

1. Open a terminal in the `Build/WebGL` folder.
2. Run `python -m http.server 8000`.
3. Open `http://localhost:8000` in your browser.
4. Use the fullscreen button in the bottom-right corner to play full screen.

The build is saved without Brotli compression so it runs on a simple local server.

## Controls

- **Spin** button: starts a spin. Clicks are ignored while the reels are moving.
- The reels stop automatically. There is no separate stop button.
- If you run out of credits, refresh the page to start again with 100 credits. Each spin costs 10, so a fresh start gives you 10 spins.

## Bonus Features

None yet.

## Approach and Thought Process

**Structure.** Each reel has its own `ReelController` script. It holds that reel's four symbols, moves them down, wraps them back to the top when they leave the window, and stops them on a chosen symbol. A single `SlotMachine` script coordinates the three reels: it takes the bet, starts the reels, stops them one after another, waits until they're all still, and checks the result.

**Scrolling.** Each reel's symbols are placed one above another and clipped by a Mask, so only the middle symbol is fully visible. Movement uses `Time.deltaTime`, so the speed is the same on any computer. When a symbol drops below the window, it jumps up by the full height of the strip, so the reel looks endless.

**Deciding the result first.** The result for each reel is picked with random numbers before the reels start moving. The reel then scrolls to that symbol. This keeps the outcome separate from the animation.

**Weighted odds.** Each symbol has a weight, set in the Inspector. The 7 has weight 1, and the other three symbols have weight 2 each. This makes the 7 rarer and gives a win chance of about 7% per spin. I started with equal weights (1 in 16) and changed them so wins are more frequent.

**Payouts.** Each symbol has a payout multiplier in a table in the Inspector. The table links each picture to its multiplier, so the payout always matches the picture the player sees.

**Win check.** My first version compared the random numbers, which didn't match what the player saw. The second version compared symbol positions in the list, which also gave wrong results because the lists were not always in the same order. The final version reads the picture closest to the middle of each window after the reels stop, and checks whether all three pictures match. If they do, it looks up the payout in the table and adds it to the credits.

**Challenges.** The main problems were getting the reels to line up inside the windows, making the machine scale correctly in the WebGL build, and making the win check match the screen. The Canvas Scaler and the reel layout had to be adjusted together.

## Project Structure

- `Assets/Scripts`: `ReelController.cs` (per-reel scrolling and stopping) and `SlotMachine.cs` (bet, spin flow, weighted results, payouts, win check).
- `Assets/Sprites`: the symbol, machine, background, and button artwork.
- `Assets/Scenes`: `SampleScene`, which contains the full game.
- `Assets/Prefabs`, `Assets/Animations`, `Assets/UI`: created but empty for now.
- `Build/WebGL`: the exported WebGL build.
- `docs`: a copy of the WebGL build, used by GitHub Pages for the live link.