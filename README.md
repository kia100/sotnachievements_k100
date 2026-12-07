NOTE: The repository may be inactive for a long while, but not abandoned. In the mean time, do not hesitate to report bugs or create pull requests.

# Achievements

An achievements mod for [SymphonyRecomp](https://github.com/BlackLabelHQ/SymphonyRecomp), the Castlevania: Symphony of the Night PSX recompilation, and a fork of [mxd's original mod](https://github.com/mixvd/sotnachievements).

Achievements puts the whole RetroAchievements SotN set (106 achievements) right in the game, with pop-ups when you earn one and a menu to look through them. It's all offline, there's no RetroAchievements login or connection involved; the logic just ships with the mod and watches the game's memory.

If you have any suggestions or bug reports, please file an issue in the Github repo.

## Background

The original modification by mxd no longer works with SymphonyRecomp version 1.0.0p and later, as this release saw an overhaul in its API handling. Seeing that the original author is unavailable, I sought to create a new version myself with support for 1.0.0p and some bugfixes. Note that this fork WILL NOT work with 0.5.1 and earlier. For that release please use mxd's version instead.

## Requirements

Version 1.20 of SymphonyRecomp is currently required. For versions 1.0.0 through 1.1.2 please use the older Achievements 1.0 instead.

## What it does

- All 106 achievements, with the titles, descriptions and badges from the RA set.
- A banner slides in for every achievement completed. You can choose between a Symphony-style banner or a design that fits better with the UI.
- An "Achievements" entry on the top menu bar opens a window with the full list, locked and unlocked, plus a count.
- If you load an old save it will unlock everything you have done already, at least information that can be read back from the save (bosses, level, relics, key items, warps and so on).
- The rest (damageless runs, kill streaks, that kind of thing) cannot be told from a save, so those just pop up the moment you actually do them. That part runs the real RA condition logic.

## Install

For Thunderstore users, you may use the platform's own install function. If you prefer to download from the GitHub repository, grab a release or get a zip file of the repo itself.

## Notes

- The mod is in no way capable of connecting to RetroAchievements. Conditions and badges are bundled and everything runs locally.
- Retroactive only works for information that is stored in your save. A past damageless fight cannot be proven from a save file, so those need a fresh run.
- A "Reset all achievements" button is present under `Mods > Achievements` if you wish to reset. They just re-unlock next time the condition is met.

## Tweaking / adding achievements

See [EDITING](https://github.com/kia100/sotnachievements_k100/blob/main/EDITING.md) for a comprehensive documentation.

## Credits

- The achievement set itself (design, titles, descriptions, badge art) is the RetroAchievements Symphony of the Night set, [SotN](https://retroachievements.org/game/11240), by its authors.
- SymphonyRecomp is by BlackLabelHQ.
- Original mod by mxd. Fork by kia100.

The badges and achievement text belong to RetroAchievements and the set's authors. They are included so the mod matches that set. See [LICENSE](https://github.com/kia100/sotnachievements_k100/blob/main/LICENSE) for further details.
