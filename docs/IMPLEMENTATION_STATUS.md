# Blueprint implementation and verification

The attached three-page PDF remains authoritative. Check off a requirement only after it has been exercised in a Unity Android build or against the deployed service.

## Implemented source / backend foundation
- [x] Unity project skeleton pinned to Unity 2022.3 LTS with UGUI and AI Navigation package declarations.
- [x] Startup sequence: BATTLE-ZONE-X splash, island reveal, guest-login screen, and lobby transition.
- [x] Runtime island blockout with terrain base, hills, trees, roads, water, simple enterable house shells and hinged doors.
- [x] Lobby camera framing and rotating operator placeholder. This is a blockout capsule, not a realistic character model or animation rig.
- [x] Cloudflare D1 game-only tables: `bzx_players`, `bzx_guest_sessions`, `bzx_matches`, `bzx_match_players`, `bzx_inventory`, `bzx_loadouts`.
- [x] Separate `battle-zone-api` Worker bound to the existing `jarvis-users` D1 database.
- [x] Guest session creation and token hashing; player profile lookup; match-history read endpoint.
- [x] Unity C# source for third-person locomotion, orbit camera, touch joystick, HP/EP, hitscan fire/reload/aim state, door animation, raycast interaction, loot pickup, vehicle physics/seat flow, safe-zone shrink/damage, parachute descent, basic NavMesh bot patrol/chase/combat prototype and graphics presets.

## Not yet verified / still required
- [ ] Unity project opened in Unity 2022.3.62f1, scene and Android build compile successfully; runtime-generated blockout has not yet been built or device-tested.
- [ ] Full island terrain and enterable house interiors with stairs, windows, rooftops and loot spawn placement.
- [ ] Production character model, rig, animation controller, IK foot placement and VFX.
- [ ] Jeep, sports car and motorcycle prefabs with tuned physics, steering, brake, horn and boost.
- [ ] Production lobby polish, realistic 360-degree character model/rig, inventory/loadout UI and persistent settings. Current lobby preview is a rotating placeholder.
- [ ] Transport plane path, eject flow, free-fall steering, parachute deployment and landing animation.
- [ ] Complete weapon catalogue, ammo economy, grenades, armor/helmet/backpack, medkits and persistent inventory integration (a basic hitscan weapon controller exists, but this full system is not complete).
- [ ] EP gameplay rules, mini-map, alive counter, hit-direction indicator and kill feed.
- [ ] Advanced AI bots that loot, use cover and fight tactically (a basic NavMesh patrol/chase/attack prototype exists).
- [ ] 3D spatial audio, footsteps, door/engine/gun/water sounds.
- [ ] Real-time authoritative multiplayer, matchmaking, room lifecycle, reconnect handling and anti-cheat.
- [ ] Google Sign-In: the existing Google OAuth secrets and browser callback belong to the JARVIS auth Worker and create JARVIS sessions in JARVIS auth tables. No game-specific Android OAuth client/package SHA-1 or isolated BZX token-verification flow is configured, so only guest login is currently offered. Reusing the JARVIS callback would mix game and assistant identities; do not do that.
- [ ] Device profiling and tuning of Smooth/Standard/Ultra/Max Shadows presets across low/mid/high Android devices (preset switching source exists; device validation remains).
- [ ] End-to-end guest API test, automated tests, Unity compile, Android APK and device test.

## Architecture guardrails
- Do not put game rows in JARVIS auth/OAuth tables. Game persistence uses only the `bzx_*` namespace.
- D1 is persistent account/profile/inventory/match-history storage, not a high-frequency 50-player simulation transport. Real-time match state needs an authoritative room server (for example, Cloudflare Durable Objects with WebSockets) and must be implemented/tested separately.
- Do not ship a Unity project with missing scenes/assets as a finished game. Do not describe a feature as complete until its acceptance check passes.
- All completed changes are committed directly to `main`, per project owner instruction.

## Startup flow added in this iteration
Splash logo → island reveal → Guest Login → rotating lobby operator placeholder → Start Match prototype screen. The island and operator are procedural blockout visuals; they are not production art. Start Match currently routes to a training placeholder, not a playable online match.
