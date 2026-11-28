# ForgeNPC — ideas and locked start

Saved 2026-11-14, updated 2026-11-15. Unity ignores this folder because its name ends with `~`. No `.meta` file. This is notes, not an asset.

The package now has working code. "Where the package stands" below is the current truth. The sections after it are the research and the decisions the code was built from, kept as they were written.

## One-liner

Open-source Unity Editor plugin that makes it easier to author and debug NPC brains. A person stacks small pieces into the behavior they want. Not a game. Not a chatbot NPC. Not “wrap ChatGPT and hope.”

Package id: `com.mmelooch.forgenpc`. Display name: `ForgeNPC`. Author: Miguel Melo Ochoa. Version in `package.json`: `1.0.0`. Keep the id lowercase. Do not rename the package id or the existing asmdef GUIDs unless asked.

## Why this exists

Miguel wants a hobby project that is actually about AI brains (behavior, agents, directors), that other people can install, and that transfers to software engineering (package API, Editor UX, data model, debugger) without shipping a full game.

The gap: you know what you want an NPC to do, but today that is `if` spaghetti, a hand-rolled state machine, or a black-box LLM. The plugin sits in the Editor and makes that job inspectable.

Games already in progress (Sozas, Freakrooms, freakware2/REAK) are test beds later, not this repo.

## Paths

| What | Path |
| --- | --- |
| Work here (embedded package) | `C:\Users\Anthony\!game-dev\unity\custom_packages\Packages\com.mmelooch.forgenpc` |
| Host Unity project (open this in Hub) | `C:\Users\Anthony\!game-dev\unity\custom_packages` |

The folders moved from `plugin-dev` to `unity` on 2026-11-15. The Brainforge prototype is no longer at its old path, and nothing here depends on it.

Unity version around this work: 6000.6.5f1 (Unity 6). Package `unity` field can stay `6000.0`.

`custom_packages` already embeds this package. No “add from disk” step.

## Where the package stands (2026-11-15)

### The model

A route is an `NpcBrain` asset. The inspector calls it a route. It holds named states. Each state has two lists:

- **Steps** run top to bottom, then repeat.
- **Reactions** are checked every frame. The first one that is true switches state and interrupts the steps.

A route names places and sensors. It never holds a scene object, so many NPCs share one route. `NpcAgent` on the body holds the route, the speed, the movement mode (Straight, NavMesh, NavMesh only when the straight line is blocked), and the named places. Sensors are separate components on the body.

### The pieces

| Kind | Built in |
| --- | --- |
| Steps | Go to, Wait, Look at, Wander, Flee, Keep distance, Say, Send signal, Make noise, Attack, Play animation |
| Reactions | Always, Timer, Sensor has a target, Sensor lost its target, Steps finished, Distance to a place, Time of day, Health, Awareness |
| Sensors | Sphere, Cone, Hearing, Damage |
| On the body | Health, Awareness, Speech Bubble, Status Board, Signal Receiver, NPC Target |
| In the scene | Day Clock, Noise Emitter, Damage Pulse, Example Tour |

Rules that are easy to forget:

- Sphere and cone sensors notice objects that have an `NpcTarget` component.
- A sensor keeps the last spot it noticed after the target is gone. "Go to" and "Look at" aimed at a sensor use that spot. This is how an NPC walks to where it last heard or saw something.
- Sphere and cone keep tracking a target for a moment after it slips out of view (`forgetSeconds`). Without that, an NPC whose target sits at the edge of its view flips between two states several times a second.
- `Wait` with 0 seconds holds until a reaction fires. `Look at` with 0 seconds does the same.
- "Make noise" is how one NPC calls another. Anything with a Hearing sensor in range reacts. An NPC does not hear its own noise.
- "Send signal" plus a Signal Receiver is the no-code bridge to everything else: a door, a sound, an Animator trigger.
- A leash needs two states. "Distance to a place, farther than" sends the NPC to a Return state that only walks home. Returning straight to the watching state makes it flip back and forth every frame.

### Adding a piece

Each of these is one class, found automatically. Nothing is registered by hand.

- A step: subclass `BrainStep`. It shows in "Add step".
- A reaction: subclass `BrainCheck`. It shows in "Add reaction".
- A sensor: subclass `NpcSensor`. It shows in the "Add" menu for a missing sense.

Steps and checks live on the shared route asset, so they must not store anything about one NPC. Per-NPC progress goes in `agent.clock`. `CollectNeeds` tells the inspector which places, sensors, and components the piece relies on. `[PlaceName]` and `[SensorName]` on a string field give it a "Pick" menu of existing names. The inspector draws whatever serialized fields the class has.

There are no preset routes. Patrol, chase, guard, and the rest are built in the route inspector from these pieces.

### The editor

- **NPC Agent inspector.** The shared route, "Places on this NPC", and "What this route needs" with Add buttons for anything missing.
- **NPC Brain inspector.** The same route editor, plus "Select NPCs using this route".
- **ForgeNPC > Debugger.** For the selected NPC in Play mode: state, step, each reaction and whether it is true, what each sense has, health, and the last switch with its reason.
- **Documentation~/GettingStarted.md.** How to assemble a route with no preset.

### Cost with many NPCs

- One route asset for any number of NPCs.
- Sensors scan ten times a second, spread across frames.
- Status text and the "why it switched" string are built only in the Editor. A build skips them.
- The route line and place labels draw only for the selected NPC.

### Checked in Play mode, and not

The preset routes and their example scenes were removed. Behavior is authored on the route asset from the pieces above.

Not checked yet:

- The two NavMesh movement modes. No scene has a baked NavMesh.
- Line of sight through walls. No example has a wall.
- "Send signal" with a Signal Receiver.
- How the inspector looks. It compiles and draws without errors, but nobody has looked at it.
- There are no automated tests.

Unity does not advance Play mode while its window is in the background, unless Player Settings > Run In Background is on. A check that only waits a few seconds with Unity unfocused proves nothing.

### Next

1. Look at the inspector and fix what reads badly.
2. A walled example with a baked NavMesh, to prove both NavMesh modes and line of sight.
3. Tests for the runner: step order, interrupts, Steps finished, sensor memory.
4. Use a nearby object: sit, sleep, work a forge. One NPC per object.
5. Group rules: only one investigator at a time, attack turns.
6. Animator bridge without code: speed parameter and triggers.
7. Awareness that fills before "spotted".
8. Graph view of the same asset.
9. Ollama proposals the user accepts.
10. `package.json`: description, declared module dependencies, samples. A README.

## The Brainforge prototype

It had:

- `NpcBrain` ScriptableObject — states plus transitions
- `BrainState` / `BrainTransition` / `BrainCondition`: `Always`, `Timer`, `SeePlayer`, `LostPlayer`
- `NpcAgent` — runs the brain, one hardcoded overlap sphere, gizmos, `LastReason`
- Editor window: Brainforge > Brain Debugger (live state plus last reason)
- Namespaces and menus still say `Brainforge`

That prototype is thinner than the spec below. States only store transitions. Nothing inside a state moves the NPC. Sight is baked onto the agent as “see the player.” The port should grow into the piece model, not copy the `SeePlayer` enum.

## How the code is written

Miguel, 2026-11-14: clean, architectural, reusable, and scalable applies to the **whole project**, for its whole life. Every runtime type, editor window, sensor, check, preset, motor, debugger, graph, and later feature follows these four rules. The walking cube is only the first code that has to obey them.

- **Clean.** One type, one job. Names match the domain. Runtime code stays in the Runtime assembly. Editor code stays in the Editor assembly. The package holds the tool. Scenes and brain assets made for trying it out live in the host project. Brainforge names stay behind.
- **Architectural.** Assets describe what an NPC should do. Components on the NPC own scene objects, sensing, and movement. Editor code displays and edits that data. A step stores a destination name and a stop distance. A sensor writes memory. A check reads memory. Each new feature joins that split.
- **Reusable.** One brain asset is shared by many NPCs. Each body fills in waypoint names and sensor names. A new capability is a new class on the existing base, then data on the asset. The same pieces compose a guard, a dog, or a villager.
- **Scalable.** There is one brain model for the life of the package: states, ordered steps, named links, and the agent that runs them. Senses, NavMesh modes, transitions, a debugger, and a node canvas extend that model. A later milestone keeps this asset and these types.

The first hands-on pass only walks between named points, so the loop is visible in Play mode. That pass already uses `NpcBrain`, named states, ordered `GoTo` steps, and `NpcAgent`. Speed lives on the agent. The step only names the point.

## Product rules

- The brain asset is the source of truth.
- An optional local LLM (Ollama) may propose edits later. It never is the brain.
- A node canvas is a later view of the same asset. Do not start with GraphView.
- Do not turn the package folder into a Unity game project.
- Do not publish or commit unless Miguel asks.
- First public slice, much later: one small interior, one player, two NPCs, about eight nodes, an overlay, and a README. No voice, no multiplayer, no “every genre.”

## What the research said

Sources that shaped this: Unity’s “How Enemy AI Works” guide, GDC material on F.E.A.R. (Jeff Orkin), Halo’s alert cycle, The Last of Us human AI writeups, Skyrim Creation Kit AI packages, Reddit threads on FSM vs behavior trees vs GOAP, and a combat-AI talk covering aggression, behavior, target selection, attack allowance, and hit reactions.

Architectures people actually ship, from beginner toward specialist:

| Architecture | Idea | Where it shows up | Why it was not the first runtime |
| --- | --- | --- | --- |
| Finite state machine | One active state, explicit transitions | Pac-Man ghosts, most simple enemies, Unity’s own beginner guide | This is the start. Easy to debug. One current state. |
| Hierarchical FSM | Modes that contain sub-states | Ambient / alert / combat, animation graphs | Later, if a flat list of states gets noisy |
| Behavior tree | Priority selectors and sequences, ticked | Halo 2, Unreal, a lot of action combat | The sequence-inside-a-state is the small version of this. A full tree editor waits. |
| Utility AI | Score every option, pick the highest | The Sims, RimWorld, target choice | Harder to read. A later piece, not the brain. |
| GOAP / HTN | Goals plus actions with preconditions; a planner searches | F.E.A.R., Killzone 2, Horizon | Powerful and hard to art-direct. Far later. |
| LLM | Natural-language intent, then hand the result to a cheaper model | Current experiments | Propose-only. Never the source of truth. |

Shipped games mix these. The usual ladder is states for the mode, small sequences for the steps, extra systems only when a behavior needs them.

Behaviors that show up over and over:

- Ambient: idle, wander, patrol a route, daily schedule, sandbox (sleep, eat, use nearby furniture). Skyrim’s “Radiant AI” is mostly a stack of scheduled packages, not a planner.
- Notice: vision cone, hearing radius, damage, awareness meter (unaware, suspicious, spotted). Fairness matters more than realistic senses. A bark (“Did you hear that?”) tells the player why.
- React: investigate a noise, search the last known area, call for help, return to post, leash back home when the target cannot be reached.
- Combat: chase, attack, keep distance, cover, reload, flee, hit reaction. Squads add roles with caps so five guards do not all investigate one brick. F.E.A.R. layered dodge, melee, cover, blind fire, and reposition as goals plus actions, and used barks so the plan was visible.
- Life sim: needs, and smart objects that advertise what you can do with them (The Sims).

The designer questions Unity’s guide ends on, which this package should make easy to answer:

- What does it do when it has not noticed anyone?
- How does it notice someone?
- What does it do once it has noticed them?
- How does it warn before it acts?
- When does it give up, retreat, or change tactics?

## The idea Miguel locked

Very simple pieces, stacked, until they become the behavior you wanted. Same idea as a Unity graph: a few node kinds, wired together, kept obvious. Anybody should be able to build their own kind of NPC by turning pieces on and combining them. Beginners stay in the inspector. A programmer adds a missing piece as a short class, without forking the package.

Genre templates are not the product. A guard, a dog, a villager, and a coward are different stacks of the same bricks.

## Locked spec — first version that runs

### Where data lives

**Brain asset** (ScriptableObject, shareable):

- State names
- Ordered presets inside each state
- Transitions
- References by name only (`Post`, `Hearing`)

The asset never stores a scene transform. Several NPCs can share one brain.

**Each NPC**:

- Which brain
- Sensor components, each registered under a name
- Placed points, each under a name
- One movement dropdown for the whole body

### While it runs

- Presets in the current state play top to bottom. When the list finishes, it starts over.
- Transitions are checked every frame. The first matching check wins and interrupts the list immediately.
- `Wait` finishes after its seconds.
- `GoTo` finishes inside a stop distance.
- `LookAt` finishes after its seconds facing the target.

### Aim

Each `GoTo` and each `LookAt` chooses its own aim:

- A named point on this NPC, or
- The last fact stored by one named sensor

### Sensors and memory

Sensors are separate components. Each writes into a shared memory: what it noticed, where, and when. Checks read that memory. Nothing is hardcoded to “the player.”

- **Sphere:** overlap. Clears when the overlap is empty. This is 360° and does not test facing or walls.
- **Hearing:** hears `Emit(position, radius)` from any script, or a Noise Emitter component (a trigger or a direct call). Keeps the fact for a memory time set on that sensor.
- **Damage:** hears `Notify(amount, source)`. Keeps the fact for a memory time set on that sensor.

“Sensor has a target” and “sensor lost its target” are checks aimed at a sensor by name.

### Movement

`GoTo` only stores a destination. The NPC dropdown decides how the body gets there:

- Straight
- NavMesh
- NavMesh only when the straight line is blocked

The choice should read as a simple mode.

### First box of pieces

Sensors: sphere, hearing, damage.

Presets: `Wait`, `GoTo`, `LookAt`.

Checks: always, timer, a chosen sensor has a target, a chosen sensor lost its target.

Extension: a small base class for a new sensor, a new preset, or a new check.

### Editor

Lists on the brain asset, plus a debugger that shows the current state, which sensors have a fact, and which check passed or failed. A node canvas comes after that loop feels right, and it draws this same asset.

### Example brain

`Patrol`: `GoTo` PostA, `Wait`, `GoTo` PostB, `Wait`, then loop.

Hearing has a target → `Investigate`.

`Investigate`: `GoTo` the remembered noise, `LookAt` it, `Wait`.

Timer, or hearing lost → `Patrol`.

A second transition on the sphere can send the same NPC toward whatever entered the overlap. A damage check can send it to a named burrow.

## What the first box can already be

Anything whose job is notice, go, look, wait, and switch state.

- A route walker: pacing animal, merchant loop, guard posts. Two NPCs, one brain, different points.
- A proximity watcher: greeter, a turret that only turns, a pet that walks to the last overlap and stops when the sphere empties.
- A noise investigator: guard or dog. “Call for help” means walking to a named alarm point.
- A damage reactor: turn toward the attacker, walk up to them, or run to a safe point. The fact means “hit recently,” not “health below a number,” and not “flee in the opposite direction.”
- A crude escort: advance while the sphere has someone, wait when it does not.

## What needs one new class later

Same asset, new piece.

- Vision cone, line of sight, and walls
- Attack, animation, play-a-bark
- Flee away from a position, wander, follow smoothly
- A clock for sleep and work, health below a value
- Use a nearby object (chair, forge, bed)
- Squad roles, attack tokens, a director
- Utility scores, a planner, a node canvas, an LLM that proposes an edit the user accepts

Build the route-plus-noise scene before any of those. That scene is how you learn whether stacking `Wait`, `GoTo`, and `LookAt` feels like building a behavior.

## Build order

Steps 1 to 4 are done as of 2026-11-15. "Where the package stands" lists what exists and what comes next.

1. Done. Movement only: `NpcBrain` plus `NpcAgent`, one state, ordered `GoTo` steps by place name, straight movement, loop.
2. Done. Transitions, sensor components, the three move modes, `Wait` and `LookAt`.
3. Done. Debugger on that same agent: current state, what each sensor has, which reaction is true.
4. Done for nine starters. More pieces get added the same way.
5. Graph editor on the same data.
6. Optional Ollama suggestions, accepted into the asset by the user.
