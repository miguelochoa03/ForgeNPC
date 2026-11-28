# ForgeNPC

You build the route yourself. The package does not ship a Patrol, Guard, or Chase brain. It ships the pieces those brains are made of.

## Make a route

1. In the Project window, **Create > ForgeNPC > NPC Brain**.
2. On the asset, add a state and name it.
3. Add steps: Wait, Go to, Look at, Wander, Flee, Keep distance, Attack, Say, Send signal, Play animation, Make noise.
4. Add reactions: Timer, a sensor has or lost a target, steps finished, distance to a place, time of day, health, awareness, chance, a free role.
5. Put **NPC Agent** on a character and assign the route.
6. Under **Places on this NPC**, create or drag the markers the steps name.
7. Under **What this route needs**, add any missing sense, Health, Awareness, speech, clock, or signal receiver.

Several characters can share one route. Each one keeps its own places and senses.

## Pieces

| Kind | What you add |
| --- | --- |
| Steps | Go to, Wait, Look at, Wander, Flee, Keep distance, Attack, Say, Send signal, Make noise, Play animation, Claim role |
| Reactions | Always, Timer, Sensor has a target, Sensor lost its target, Steps finished, Distance to a place, Time of day, Health, Awareness, Chance, Role free |
| Senses | Sight (sphere, cone, box, or cylinder), Hearing, Damage |
| On the body | Health, Awareness, Speech Bubble, Status Board, Signal Receiver, NPC Target |
| In the scene | Day Clock, Noise Emitter, Damage Pulse, Role Director |

Sphere and cone senses notice objects with **NPC Target**. A sensor remembers the last spot it noticed, so Go to and Look at can aim at that spot after the target is gone.

**ForgeNPC > Debugger** shows the selected NPC’s state, step, reactions, and senses while you play.

A new step, reaction, sensor, or check is one class. The inspector menus pick it up with no registration.
