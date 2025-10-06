# BlockDash

## Game Overview
**BlockDash** is a short 2D platformer built in Unity. You play as a small square character that can run, jump, and collect stars scattered across the level. Each star gives points, and when you reach the goal, a "You Win!" message and sound play to end the game.  

The goal is simple: grab as many stars as you can, then make it to the finish line. The level is small but complete — it’s designed to show off solid 2D mechanics like movement, collisions, triggers, and score tracking.  

---

## How It Works
### Level & Sprites
The game takes place on a single ground platform with collectible stars placed at different heights.  
I used Unity’s 2D sprites for the player, ground, goal, and stars to keep things simple and easy to read.

### Prefabs
- **Star prefab:** reusable object with a trigger collider, particle burst, and point value.
- **CollectBurst prefab:** quick visual effect that plays when a star is collected.

### Colliders & Rigidbodies
- The **player** uses a `Rigidbody2D` for gravity and jump physics.
- **BoxCollider2D** for the ground and player.
- **CircleCollider2D** for stars so collection feels natural.

### Triggers & UI
- Stars and the goal both use trigger colliders.
- A score counter at the top updates every time you collect a star.
- When you reach the goal, the UI switches to display “You Win!”

### Audio
I added three sounds to make everything feel more alive:
- A **jump sound** each time the player jumps.
- A **collect sound** when a star is picked up.
- A **finish sound** when the player reaches the goal.

These small effects make a big difference and help the game feel responsive.

### Particle Effects
- The **CollectBurst** plays when stars are collected.
- The **Goal effect** plays when you win.

### Object Management
Collected stars are destroyed, particle effects auto-destroy after a short delay, and score text updates on the fly.

### Build
The final game is built as a Windows executable inside the `Builds/` folder. Everything runs smoothly with no errors.

---

## Future Plans
If I expand this project, I’d add:
- More levels with new layouts and difficulty.
- A main menu with restart and quit buttons.
- Background music and a mute option.
- Enemies or hazards that lower score or reset progress.
- A simple leaderboard or timer for replay value.

---

## Reflection
The hardest part was connecting all the scripts together so collisions, sounds, and UI worked in sync.  
I learned a lot about how Unity’s components talk to each other — especially `Rigidbody2D`, `Collider2D`, and `AudioSource`.  
Once everything started working together, it really clicked how all the pieces fit to make a full game.  

If I had more time, I’d polish the visuals, add animation, and create multiple stages. But overall, I’m happy with how BlockDash turned out — it’s simple, playable, and shows everything I’ve learned about Unity 2D.

---

### Made by D’Ante Dean  
Built with Unity (2D Built-In Render Pipeline)
