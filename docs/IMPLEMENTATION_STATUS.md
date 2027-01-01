# Blueprint implementation and verification

The attached three-page PDF remains authoritative. Check off a requirement only after it has been exercised in a Unity Android build or against the deployed service.

## Implemented source / backend foundation
- [x] Cloudflare D1 game-only tables: `bzx_players`, `bzx_guest_sessions`, `bzx_matches`, `bzx_match_players`, `bzx_inventory`, `bzx_loadouts`.
- [x] Separate `battle-zone-api` Worker bound to the existing `jarvis-users` D1 database.
- [x] Guest session creation and token hashing; player profile lookup; match-history read endpoint.
- [x] Unity C# source for third-person locomotion, orbit camera, touch joystick, HP/EP, hitscan fire/reload/aim state, door animation, raycast interaction, loot pickup, vehicle physics/seat flow, safe-zone shrink/damage, parachute descent, basic NavMesh bot patrol/chase/combat prototype and graphics presets.

## Not yet verified / still required
- [ ] Unity project generated, scene authored, Android build succeeds on target devices.
- [ ] Full island terrain and enterable house interiors with stairs, windows, rooftops and loot spawn placement.
- [ ] Production character model, rig, animation controller, IK foot placement and VFX.
- [ ] Jeep, sports car and motorcycle prefabs with tuned physics, steering, brake, horn and boost.
- [ ] Lobby UI, 360-degree character preview, inventory UI and graphics settings.
- [ ] Transport plane path, eject flow, free-fall steering, parachute deployment and landing animation.
- [ ] Complete weapon catalogue, ammo economy, grenades, armor/helmet/backpack, medkits and persistent inventory integration (a basic hitscan weapon controller exists, but this full system is not complete).
- [ ] EP gameplay rules, mini-map, alive counter, hit-direction indicator and kill feed.
- [ ] Advanced AI bots that loot, use cover and fight tactically (a basic NavMesh patrol/chase/attack prototype exists).
- [ ] 3D spatial audio, footsteps, door/engine/gun/water sounds.
- [ ] Real-time authoritative multiplayer, matchmaking, room lifecycle, reconnect handling and anti-cheat.
- [ ] Device profiling and tuning of Smooth/Standard/Ultra/Max Shadows presets across low/mid/high Android devices (preset switching source exists; device validation remains).
- [ ] End-to-end guest API test, automated tests, Unity compile, Android APK and device test.

## Architecture guardrails
- Do not put game rows in JARVIS auth/OAuth tables. Game persistence uses only the `bzx_*` namespace.
- D1 is persistent account/profile/inventory/match-history storage, not a high-frequency 50-player simulation transport. Real-time match state needs an authoritative room server (for example, Cloudflare Durable Objects with WebSockets) and must be implemented/tested separately.
- Do not ship a Unity project with missing scenes/assets as a finished game. Do not describe a feature as complete until its acceptance check passes.
- All completed changes are committed directly to `main`, per project owner instruction.
