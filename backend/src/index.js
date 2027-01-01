const json = (data, status = 200) => new Response(JSON.stringify(data), { status, headers: { "content-type": "application/json; charset=utf-8", "access-control-allow-origin": "*", "access-control-allow-headers": "content-type,authorization", "access-control-allow-methods": "GET,POST,PATCH,OPTIONS" } });
const now = () => Math.floor(Date.now() / 1000);
const sha256 = async (value) => { const digest = await crypto.subtle.digest("SHA-256", new TextEncoder().encode(value)); return [...new Uint8Array(digest)].map((b) => b.toString(16).padStart(2, "0")).join(""); };
async function getPlayer(request, db) {
  const header = request.headers.get("authorization") || "";
  if (!header.startsWith("Bearer ")) return null;
  const token = header.slice(7);
  if (token.length < 32) return null;
  return db.prepare("SELECT p.player_id,p.guest_id,p.display_name,p.level,p.xp FROM bzx_guest_sessions s JOIN bzx_players p ON p.player_id=s.player_id WHERE s.token_hash=? AND s.revoked_at IS NULL AND s.expires_at>?").bind(await sha256(token), now()).first();
}
export default {
  async fetch(request, env) {
    if (request.method === "OPTIONS") return new Response(null, { status: 204, headers: { "access-control-allow-origin": "*", "access-control-allow-headers": "content-type,authorization", "access-control-allow-methods": "GET,POST,PATCH,OPTIONS" } });
    const url = new URL(request.url);
    try {
      if (url.pathname === "/health" && request.method === "GET") return json({ ok: true, service: "battle-zone-api", storage: "cloudflare-d1" });
      if (url.pathname === "/api/guest/session" && request.method === "POST") {
        const body = await request.json().catch(() => ({}));
        const guestId = typeof body.guestId === "string" && /^[a-zA-Z0-9_-]{8,80}$/.test(body.guestId) ? body.guestId : crypto.randomUUID();
        const displayName = typeof body.displayName === "string" ? body.displayName.trim().slice(0, 24) : "Guest";
        const stamp = now();
        let player = await env.BATTLE_DB.prepare("SELECT player_id,guest_id,display_name,level,xp FROM bzx_players WHERE guest_id=?").bind(guestId).first();
        if (!player) {
          const playerId = crypto.randomUUID();
          player = { player_id: playerId, guest_id: guestId, display_name: displayName || "Guest", level: 1, xp: 0 };
          await env.BATTLE_DB.prepare("INSERT INTO bzx_players(player_id,guest_id,display_name,created_at,updated_at) VALUES(?,?,?,?,?)").bind(playerId, guestId, player.display_name, stamp, stamp).run();
        }
        const token = [...crypto.getRandomValues(new Uint8Array(32))].map((b) => b.toString(16).padStart(2, "0")).join("");
        await env.BATTLE_DB.prepare("INSERT INTO bzx_guest_sessions(token_hash,player_id,created_at,expires_at) VALUES(?,?,?,?)").bind(await sha256(token), player.player_id, stamp, stamp + 30 * 24 * 60 * 60).run();
        return json({ player, accessToken: token, expiresIn: 30 * 24 * 60 * 60 }, 201);
      }
      if (url.pathname === "/api/player/me" && request.method === "GET") {
        const player = await getPlayer(request, env.BATTLE_DB);
        return player ? json({ player }) : json({ error: "unauthorized" }, 401);
      }
      if (url.pathname === "/api/matches/history" && request.method === "GET") {
        const player = await getPlayer(request, env.BATTLE_DB);
        if (!player) return json({ error: "unauthorized" }, 401);
        const result = await env.BATTLE_DB.prepare("SELECT m.match_id,m.status,m.map_id,m.started_at,m.ended_at,mp.kills,mp.placement FROM bzx_match_players mp JOIN bzx_matches m ON m.match_id=mp.match_id WHERE mp.player_id=? ORDER BY mp.joined_at DESC LIMIT 30").bind(player.player_id).all();
        return json({ matches: result.results || [] });
      }
      return json({ error: "not_found" }, 404);
    } catch { return json({ error: "internal_error", message: "Request could not be completed" }, 500); }
  }
};
