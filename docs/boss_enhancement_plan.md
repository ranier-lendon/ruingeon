  # Boss Enhancement Plan — Ruingeon 2

  ## Current Boss Architecture (Baseline)

  - **Entity:** `scripts/Enemy/Enemy.cs` (`scenes/enemy.tscn`)
    - Normal, Elite, and Boss enemies share the same `Enemy` class.
    - `MakeBoss()` scales visuals/collision by `2f`, multiplies `MaxHealth` by `5f`, `Damage` by `2f`, sets `StartDormant = true`, and hides the overhead `_healthBarSprite`.
    - Only a single basic melee `Attack()` exists; no phases, telegraphs, VFX, SFX, or intro sequence.
    - Signals: `Died`, `HealthChanged(float currentHealth, float maxHealth)`.
  - **Spawning & Activation:**
    - `scripts/Dungeon/SpawnManager.cs` spawns the boss dormant in `SpawnBoss()` and wakes it via `ActivateBoss()`.
    - `scripts/Dungeon/RoomTrigger.cs` locks the door, calls `StartBossFight()`, binds `BossStatUI`, and listens to `boss.Died`.
  - **Boss UI:**
    - `scripts/UI/BossStatUI.cs` displays the boss name (`"BEHEMOTH"` default), HP bar, and numeric HP label.

  ---

  ## 1. New Boss Attacks

  Design the boss as a **2-Phase Encounter** (Phase 2 triggers at **50% HP**). Each attack uses a **Wind-Up (Telegraph) → Active → Recovery** state flow.

  ### 1.1 Ground Slam (Shockwave AoE)
  - **Mechanic:** Boss leaps slightly or raises both arms, slams the ground at its current position, and emits an expanding radial shockwave that damages and knocks back players within the radius.
  - **Telegraph / Warning Cue:** Expanding translucent red/orange ring decal (`MeshInstance3D` cylinder/disc with shader or `Decal`) on the floor + boss raise-arms wind-up animation (`0.9s` in Phase 1, `0.65s` in Phase 2).
  - **Damage / Effect:** `1.6×` base `Damage` + brief knockback impulse away from boss center.
  - **Cooldown / Phase Trigger:** `8s` cooldown; available in **Phase 1 & Phase 2** (Phase 2 adds a slightly larger radius).

  ### 1.2 Bull Charge (Linear Dash)
  - **Mechanic:** Boss locks onto the player's position at wind-up start, stops tracking, then sprints rapidly in a straight line across the room. Hits deal damage and knockback; colliding with a wall briefly staggers the boss (`1.2s` punish window).
  - **Telegraph / Warning Cue:** Floor lane indicator (long rectangular strip aligned with charge direction) + boss crouched pawing/wind-up pose (`0.8s`) + glowing eye/body rim pulse.
  - **Damage / Effect:** `1.4×` base `Damage` + knockback perpendicular/forward.
  - **Cooldown / Phase Trigger:** `10s` cooldown; **Phase 1 & Phase 2** (Phase 2 chains into a short recovery slam or faster dash speed).

  ### 1.3 Seismic Projectile Barrage (Ranged Fan)
  - **Mechanic:** Boss sweeps and fires a fan of 3 slow-to-medium projectiles (5 in Phase 2) aimed toward the player, reusing/extending `scripts/Combat/Weapons/Projectile.cs` and `ProjectileManager.cs`.
  - **Telegraph / Warning Cue:** Glowing orb charge effect at the boss's hand/mouth (`0.7s`) + sweeping arm wind-up animation + faint directional trajectory shimmer.
  - **Damage / Effect:** `0.8×` base `Damage` per projectile (can be dodged by sidestepping).
  - **Cooldown / Phase Trigger:** `7s` cooldown; **Phase 1 & Phase 2** (triggers more frequently when player stays beyond melee range).

  ### 1.4 Enraged Whirlwind / Nova (Phase 2 Signature)
  - **Mechanic:** After entering Phase 2, the boss unleashes a sustained spinning cleave or pulsing energy nova around itself for `2.5s`, forcing the player to disengage and reposition.
  - **Telegraph / Warning Cue:** Distinct phase-transition roar, darkened room/lighting tint pulse, shrinking/pulsing danger circle around the boss (`1.0s` wind-up).
  - **Damage / Effect:** `0.6×` base `Damage` per tick (`0.4s` tick rate, up to ~6 hits if standing inside) + high visual urgency.
  - **Cooldown / Phase Trigger:** `14s` cooldown; **Phase 2 only** (always performed once immediately after the Phase 2 transition roar).

  ---

  ## 2. VFX Plan (Godot 4-Friendly)

  | Event / Attack | Recommended Approach | Notes |
  | --- | --- | --- |
  | **Attack Telegraphs** | `MeshInstance3D` flat quad/disc with unshaded `ShaderMaterial` | Animate fill/opacity with `Tween` or shader uniform (`progress` 0→1) to show exact impact timing. |
  | **Ground Slam** | `GPUParticles3D` (dust/rock debris burst) + expanding torus/ring mesh | Spawn at boss feet on impact frame; add short `Camera3D` shake via tween/offset. |
  | **Bull Charge** | `GPUParticles3D` (footstep dust trail) + afterimage/speed-line burst | Stop emitting when dash ends; trigger spark/debris burst on wall stagger. |
  | **Projectile Barrage** | Glowing `OmniLight3D` + `GPUParticles3D` trail on each projectile | Impact burst particles when colliding with player or wall (`queue_free` after burst). |
  | **Enraged Whirlwind / Nova** | Ribbon/cone `MeshInstance3D` with scrolling noise shader + ember `GPUParticles3D` | Reuse for Phase 2 aura at lower intensity on the boss body. |
  | **Hit Flash (Boss takes damage)** | `ShaderMaterial` overlay or `material_override` flash (`0.08s`–`0.12s` white/emissive) | Triggered via `HealthChanged` / damage event without modifying base mesh textures. |
  | **Phase 2 Transition** | Radial shockwave ring + persistent body aura (`GPUParticles3D`) + subtle emissive tint | Clearly communicates permanent escalation for the rest of the fight. |
  | **Boss Death** | Slowed dissolve/shrink shader or burst of dark smoke + ember `GPUParticles3D` | Delays final `QueueFree()` briefly so VFX/SFX finish cleanly. |

  ---

  ## 3. Audio / SFX Plan

  Attach `AudioStreamPlayer3D` nodes to the boss scene (and a non-positional `AudioStreamPlayer` for UI/roar/music cues).

  | Cue | Type | Trigger | Notes |
  | --- | --- | --- | --- |
  | **Idle / Heavy Breathing** | Positional loop (`AudioStreamPlayer3D`) | While awake & not attacking | Subtle low-frequency ambience; lower volume during combat. |
  | **Footsteps** | Positional one-shot | Synced via `AnimationPlayer` call-method track | Slightly pitched down (`0.8–0.95` random pitch) to sell boss weight. |
  | **Attack Wind-Up** | Positional one-shot | Start of telegraph (Slam / Charge / Barrage / Nova) | Distinct rising pitch/whoosh per attack so players can react by ear. |
  | **Attack Impact** | Positional one-shot | Active hit frame (slam boom, wall crash, projectile hit) | Layer bass thump + stone debris crunch for Ground Slam. |
  | **Boss Hit / Hurt** | Positional one-shot (rate-limited) | `TakeDamage()` with `>= 0.25s` cooldown | Avoid audio spam on rapid melee/projectile hits. |
  | **Boss Roar** | Non-positional or loud 3D one-shot | Intro cutscene peak & Phase 2 transition | Pair with subtle screen shake. |
  | **Phase 2 Transition** | Non-positional stinger | Crossing `50%` HP | Optional tempo/intensity swap on boss room BGM. |
  | **Boss Death** | Non-positional stinger + 3D collapse | `Die()` | Plays before `DungeonComplete` UI fades in. |

  ---

  ## 4. Boss Intro Cutscene Plan

  Goal: Short, skippable **3.5–4.5s** cinematic sequence when the player enters `scenes/dungeonRooms/boss.tscn`.

  1. **Trigger:** `RoomTrigger.OnBodyEntered()` closes the door and starts `BossIntroDirector` instead of immediately waking the boss AI.
  2. **Input Lock:** Temporarily disable player movement/combat input (via a flag or method on `PlayerControl` / `Player`).
  3. **Camera Pan & Zoom:**
    - Capture the player's active `Camera3D` transform (or switch to a dedicated cutscene `Camera3D` inside `boss.tscn`).
    - Use an `AnimationPlayer` track or `Tween` to smoothly pan/zoom from the player toward the dormant boss (`0.8s`), hold on the boss as it stands up and roars (`2.0s`), then return smoothly to the gameplay camera (`0.8s`).
  4. **Boss Reveal Animation & Audio:**
    - Boss plays its wake-up/roar animation, accompanied by the **Boss Roar** SFX, subtle screen shake, and optional dust particles.
  5. **UI Title Card Reveal:**
    - Fade in a simple `CanvasLayer` title banner (Boss Name + Epithet, e.g., **BEHEMOTH** / *Warden of the Ruin*) using `Tween` or `AnimationPlayer`.
    - Hold for `1.5s`, fade out as the camera returns.
  6. **Handoff to Combat:**
    - Restore player input, bind and show `BossStatUI`, and call `boss.WakeUp()` to start combat AI.
    - Allow skipping (e.g., pressing `ui_cancel` / `ui_accept`) to jump directly to step 6.

  ---

  ## 5. Implementation Checklist

  Follow this order to keep changes modular and decoupled:

  ### Step 1 — Decouple Boss Logic from `Enemy.cs`
  - [ ] Add a dedicated boss controller/behavior component (e.g., `scripts/Enemy/BossController.cs` or subclass `BossEnemy : Enemy`) instead of bloating `Enemy.cs`.
  - [ ] Keep `Enemy.cs` handling shared health, gravity, `IDamageable`, animation helpers, and `Died` / `HealthChanged` signals.
  - [ ] Define lightweight events/signals for VFX, SFX, and UI to subscribe to:
    - `PhaseChanged(int newPhase)`
    - `AttackTelegraphStarted(string attackId, float duration)`
    - `AttackExecuted(string attackId)`
    - `IntroStarted` / `IntroFinished`

  ### Step 2 — Attack State Machine & Data
  - [ ] Create a data/config structure (e.g., `BossAttackData` resource or config class) storing damage multiplier, cooldown, range, telegraph duration, and minimum phase.
  - [ ] Update `scripts/Enemy/EnemyData.cs` / `EnemySystem.cs` (or `SpawnManager.SpawnBoss()`) so boss instances receive the boss controller/scene.
  - [ ] Implement the 4 new attacks (Ground Slam, Bull Charge, Projectile Barrage, Enraged Whirlwind/Nova) with proper cooldowns and Phase 2 (`<= 50%` HP) unlocking.
  - [ ] Reuse `scripts/Combat/Weapons/Projectile.cs` / `ProjectileManager.cs` for the barrage attack (add enemy-targeted collision mask support if needed).

  ### Step 3 — VFX & Telegraph Integration
  - [ ] Create reusable telegraph scene(s) (radial ring, rectangular charge lane) under `scenes/` with unshaded `ShaderMaterial`s under `shaders/`.
  - [ ] Create particle scenes (`GPUParticles3D`) for slam debris, charge dust, projectile trails, Phase 2 aura, and death burst.
  - [ ] Add a small `BossVfxController` node/script on the boss scene that listens to boss signals and spawns/triggers VFX and hit flash.

  ### Step 4 — Audio / SFX Integration
  - [ ] Source/import `.wav`/`.ogg` assets for idle, footsteps, wind-ups, impacts, hit, roar, phase transition, and death.
  - [ ] Add a `BossAudioController` node/script with `AudioStreamPlayer3D` / `AudioStreamPlayer` references triggered by boss signals (and animation call tracks for footsteps).

  ### Step 5 — Intro Cutscene & UI Polish
  - [ ] Add a `BossIntroDirector` node to `scenes/dungeonRooms/boss.tscn` (with a cutscene `Camera3D` or `AnimationPlayer`).
  - [ ] Create a Boss Title Card UI scene (e.g., `scenes/UI/boss_intro_ui.tscn`) or extend `BossStatUI.cs` with an intro reveal method.
  - [ ] Update `scripts/Dungeon/RoomTrigger.cs` (`StartBossFight()`) to run the intro cutscene first, then bind `BossStatUI` and call `WakeUp()`.
  - [ ] Add a clean input-lock toggle on `scripts/Player/PlayerControl.cs` (if not already present) for the duration of the cutscene.

  ### Step 6 — Verification & Tuning
  - [ ] Test dormant spawn → room entry → cutscene playback & skip → combat transition.
  - [ ] Verify Phase 2 triggers cleanly at `50%` HP and does not re-trigger.
  - [ ] Verify all telegraphs match actual hitboxes/timings and audio levels are balanced.
  - [ ] Confirm `Died` still triggers door open, `BossStatUI.Hide()`, and `GameManager.Instance.EmitSignal(SignalName.DungeonComplete)`.
