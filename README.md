# كاوبوي الحارة (Neighbourhood Cowboy)

A small third-person shooter made in Unity. You are a cowboy: walk around the neighbourhood, stop 15 enemies with a water gun, and stay alive. It is a workshop project: open it, play it, then change it.

## What you need

- **Unity 6000.5.0f1**, installed through [Unity Hub](https://unity.com/download)
- The free **[POLYGON Starter Pack by Synty](https://assetstore.unity.com/packages/3d/props/polygon-starter-pack-156819)** from the Unity Asset Store (the game was made with version 1.2.1)

The pack contains the characters, buildings, trees and props. Its license does not allow sharing the files here, so everyone adds their own free copy.

## Setup

1. On this page, click **Code > Download ZIP** and unzip it. If you use Git, clone the repository instead.
2. In Unity Hub, click **Add > Add project from disk** and choose the unzipped folder (the one that contains `Assets`, `Packages` and `ProjectSettings`).
3. Open the project. The first time takes a few minutes. **Do not open or save the game scene yet.**
4. Open the [Starter Pack page](https://assetstore.unity.com/packages/3d/props/polygon-starter-pack-156819), sign in with your Unity account, and click **Add to My Assets**.
5. In Unity, open **Window > Package Manager > My Assets**, find **POLYGON - Starter Pack**, then click **Download** and **Import**. Import everything.
6. Open `Assets/ShooterWorkshop/Scenes/ShooterFinal` and press **Play**.

## Controls

| Action | Input |
| --- | --- |
| Walk | W A S D |
| Turn and aim | Mouse |
| Shoot | Left click |

## Where everything is

```
Assets/
  ShooterWorkshop/
    Scenes/      ShooterFinal, the finished game
    Scripts/
      Lesson/    the scripts from the lessons: start here
      Ready/     the scripts that were already made for you
    Prefabs/     the bullet and the three enemies
    Materials/   colours for the roads, grass, lamps and bullet
    UI/          buttons, icons, Arabic text pictures and the font
    Editor/      the tool that builds the whole game (see below)
  Settings/      graphics settings, no need to change these
```

### Lesson scripts

| Script | What it does |
| --- | --- |
| `PlayerMovement` | Walks with WASD and turns with the mouse |
| `PlayerShooting` | Makes a new bullet on left click |
| `Bullet` | Flies forward and hurts what it hits |

### Ready scripts

| Script | What it does |
| --- | --- |
| `GameManager` | Start, win and lose screens, and play again |
| `EnemySpawner` | Makes the enemies one after the other |
| `EnemyChase` | Walks an enemy to the hero, around walls, and attacks |
| `Health` | Health for the hero and the enemies |
| `HealthBar` | Shrinks the red bar when the hero is hurt |
| `AimUpDown` | Tilts the gun and camera up and down |
| `CameraFollow` | Keeps the camera behind the hero and out of walls |
| `Crosshair` | Puts the crosshair where the bullet will land |

## Ideas to try

Easy (change a number in the Inspector):

- Select **Hero** and change `Speed` on `PlayerMovement`.
- Select **EnemySpawner** and change `How Many` or `Time Between Enemies`.
- Open the **Bullet** prefab and change `Speed` or `Damage`.

Medium (change a script):

- Make the hero run while Shift is held.
- Keep shooting while the mouse button is held.
- Add a limited number of bullets and a reload key.

Harder:

- Make a fourth enemy that is slower but has more health.
- Add a health pickup.
- Add a second wave after the first one is finished.

## Something is wrong?

- **Pink, missing or invisible objects:** the Starter Pack is not in the project yet. Close the scene without saving, do steps 4 and 5, then open it again.
- **The scene is broken and you want a fresh one:** use **Tools > Shooter Workshop > Build Final Game**. It rebuilds the scene and the prefabs from scratch, so it **replaces your changes to them**. Save a copy first. It needs the pack to be in `Assets/Synty`.
- **Unity says the project was made with another version:** install 6000.5.0f1 from Unity Hub.

## Credits

- 3D art: POLYGON Starter Pack by Synty Studios (not included)
- Fonts: Lilita One and Lalezar. Their licenses are in `Assets/ShooterWorkshop/UI`.
