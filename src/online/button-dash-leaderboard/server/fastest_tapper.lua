local nk = require("nakama")

-- "desc" puts the highest first, and "best" keeps a player's best
nk.leaderboard_create("fastest_tapper", true, "desc", "best")

local function whole(value, least, most)
  return type(value) == "number" and value % 1 == 0 and value >= least and value <= most
end

nk.register_rpc(function(context, payload)
  local sent = nk.json_decode(payload)
  if sent.taps then
    -- Players can change their game, so refuse what can't be true: a race takes 60 to 80 taps and at most a minute
    if not whole(sent.taps, 60, 80) or not whole(sent.frames, 1, 3600) then
      error({ "That race isn't possible.", 3 })
    end
    local tenths = math.floor(sent.taps * 600 / sent.frames)   -- taps a second, times ten. There are 60 frames in a second
    if tenths > 200 then error({ "Nobody taps that fast.", 3 }) end
    nk.leaderboard_record_write("fastest_tapper", context.user_id, context.username, tenths)
  end

  local best = nk.leaderboard_records_list("fastest_tapper", nil, 1)[1]
  if not best then return "{}" end
  return nk.json_encode({ name = best.username, tenths = best.score })
end, "fastest_tapper")
