# BATTLE-ZONE-X

Original Android 3D battle-royale project. The uploaded **Free Fire Style Battle Royale — Complete AI Prompt & Design Blueprint** is the product source of truth. This project is not affiliated with or a copy of Free Fire.

## Engine and targets
- Unity 2022.3 LTS (3D, Android-first)
- C# gameplay code under `Game/Assets/Scripts`
- Cloudflare Worker API: `https://battle-zone-api.vishal1604422.workers.dev`
- Persistent game data: Cloudflare D1 database `jarvis-users`, using only `bzx_*` tables. JARVIS authentication/OAuth tables and secrets are kept separate and unchanged.

## Blueprint scope
1. Island terrain, mountains, trees, roads, water, sky and dynamic lighting/shadows.
2. Third-person character rig, locomotion, crouch/prone/jump and mobile controls.
3. Enterable buildings, interiors, stairs/rooftops and animated doors.
4. Jeep, sports car and motorcycle driving, enter/exit controls.
5. 3D lobby, persistent guest identity, inventory/loadout and match start.
6. Transport plane, jump, free-fall, parachute and landing.
7. Weapons, ammo, loot, healing, armor, helmet, backpack and grenades.
8. Shrinking safe zone, HP/EP, alive counter, mini-map, hit direction and kill feed.
9. AI opponents, 3D directional audio and mobile graphics presets.

## Repository layout
- `Game/`: Unity gameplay source.
- `backend/`: Cloudflare Worker source and D1 schema migration.
- `docs/`: implementation notes and acceptance checklist.

## Backend
Guest sessions and player profile/history endpoints are deployed separately from the JARVIS auth Worker. The game API does not read or modify JARVIS user, session, Google OAuth or token records.

Health check: `GET https://battle-zone-api.vishal1604422.workers.dev/health`

Create/recover a guest session: `POST /api/guest/session` with optional JSON `{"guestId":"stable-client-id","displayName":"Guest"}`.

Authenticated player: `GET /api/player/me` with `Authorization: Bearer <accessToken>`.

Match history: `GET /api/matches/history` with the same bearer token.

## Build status
This repository is the source project, not a finished game release. Unity scenes, created/licensed 3D assets, animation controllers, complete weapon content, online matchmaking, authoritative real-time simulation, anti-cheat and Android APK still require implementation and device/server verification. A feature is not complete until it works in an actual Unity build.
