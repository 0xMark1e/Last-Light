# Last Light

A top-down pixel-art zombie survival game made in Unity. You have to live through five nights. During the day the zombies sleep, so you go out into town for guns, ammo and wood. At night they wake up and come for you, and you hold out behind whatever you managed to build.

## How to play

Each day and each night lasts two minutes. See the sun come up after the fifth night and you win.

During the day, walk over things to pick them up: ammo, wood, and with some luck a shotgun or a rifle. Trees give wood too if you stand next to one and hold F. Whatever you take comes back the next morning, so the same houses are worth checking again.

When night falls, zombies come in from every side, finding their way around houses, cars and trees. They move as fast as you do, so you can't outrun them. The swarm grows every night: 15 zombies on the first, then 20, 30 and 50. The fifth night is saved for a boss fight that isn't in the game yet, so for now it stays quiet. Now and then one drops ammo or wood when it dies.

Watch out for runners, the swollen red ones. They sprint straight at your walls, stairs and gates (or at you, if you haven't built any) and blow up when they get there. A piece they hit is destroyed outright. Shooting one also sets it off. The blast kills every zombie around it and takes 3 of your 5 health if you're standing close, so shoot them early.

Everything you build costs 1 wood:

- Walls block zombies. Climb onto them from stairs and the zombies can't reach you up there. If the wall under you breaks, you fall and get hurt.
- Stairs lead up onto walls. You can walk through them, zombies can't.
- Gates let you through and keep zombies out.
- Spikes hurt any zombie standing on them but wear down fast: a set kills about one zombie before it breaks.
- Fire barrels light up the dark.

Walls, gates, spikes and barrels look the same from every side. Stairs turn so they lead up from the side you build them from.

### Controls

| Key | Action |
|---|---|
| WASD or arrow keys | Move |
| Mouse | Aim |
| Left click | Shoot (hold it with the rifle) |
| 1, 2, 3 | Pistol, shotgun, rifle (once you've found them) |
| B | Build mode on and off |
| Mouse wheel, or Q and E | Pick what to build |
| Click in build mode | Build |
| Hold F | Chop a tree |
| Esc | Pause. Q while paused goes back to the title screen. |

All three guns share one ammo pool. You start with the pistol and 24 rounds and can carry up to 250 rounds and 50 wood.

## Running it

You need Unity 6000.7.0f1. Open the folder in Unity Hub, open `Assets/Scenes/Menu.unity` and press Play. Starting from `Assets/Scenes/Game.unity` works too and skips the title screen.

Both scenes are already in the build list, Menu first.

## Project layout

All the game code is in `Assets/Scripts`, one script per thing (Player, Gun, Zombie, WorldGen and so on). The top of every script says in a few lines what it does. `Assets/Prefabs` holds the zombies, runners, bullets, building pieces and pickups. Sprites, tiles and sounds are in `Assets/Art` and `Assets/Audio`.

The town is made on the fly in 24 by 24 tile blocks around you (houses, parks, parking lots, forest, plazas), so it never runs out. A new run gets a new town.

## Credits

The city tiles and most sounds come from [Kenney](https://www.kenney.nl) (Roguelike Modern City, Impact Sounds, Interface Sounds), all CC0. The survivor, the zombies, the guns, stairs, spikes, blood and planks were drawn for this game in Kenney's palette, and the gunshots, explosion and zombie groans were generated for it. `Credits.txt` in `Assets/Art` and `Assets/Audio` lists every file.
