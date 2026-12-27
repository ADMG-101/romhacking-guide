# Run your own server

Your hack has an online game, and it works in two windows on your own PC. On this page you put its server on the
internet, so that players can find it in the launcher.

You'll have a server that is listed on your hack's page, gives every player your mod, and doesn't show players your IP
address.

**You need:**

- the mod from [Make a game for an online room](make-an-online-game.md), as a `.zip`
- your hack's ID, from the `id` line in its `admg-meta.txt`
- the server's folder, which you made on that page. `shard.env` is in it
- a computer that stays on while people play, with [Docker](https://docs.docker.com/get-started/get-docker/) 28 or
  later. Your own PC is enough to start with
- a GitHub account, for the listing

The examples use a made-up hack, Cinder Hollow, by sam-example. Run every command in the server's folder.

## 1. Fill in the settings

Open `shard.env` in the server's folder. Set three lines and leave the rest:

```sh
LISTING=sam-example.cinder-hollow-online
SERVER=main
GAMES=sam-example.cinder-hollow
```

- `LISTING` is the ID your listing will have: your GitHub name, a dot, and a name you choose, all in small letters.
- `SERVER` is a short name for this server, up to 15 letters, digits and dashes. You could run a second one later.
- `GAMES` is your hack's ID. On the last page it was `metroid-zero-mission`.

**Choose `LISTING` and `SERVER` for good.** Together they're your server's identity. If you change one, the server
doesn't recognize its players any more, and their points are gone.

## 2. Add your mod

Put your mod's `.zip` in a folder named after your hack's ID:

```text
mods/sam-example.cinder-hollow/button-dash-1.0.0.zip
```

Every player who joins gets it from your server, so they don't have to install anything first. To release a new
version, delete the old file and add the new one. The server notices within a few seconds.

## 3. Make the server's key

```powershell
docker compose run --rm new-key
```

This writes `keys/world.key` and prints a line like this one:

```json
{ "id": "main", "keySha256": "1d205195ce28…", "kind": "shard", "tunnel": true }
```

Copy the line; it goes into the listing. **Never share the key file or put it on GitHub.** Anyone who has it can
pretend to be your server. Keep a copy outside this folder, such as on a USB stick.

## 4. List the server

Players find servers through the Exchange, ADMG-101's list of mods and servers. Each listing is a public GitHub
repository with one file that matters.

Make a public repository with any name. On its GitHub page choose **Add file**, then **Create new file**, and type
`.admg/exchange.json` as the name, which makes the folder too. Put this in it:

```json
{
  "schema": 1,
  "project": {
    "id": "sam-example.cinder-hollow-online",
    "type": "server-listing",
    "title": "Cinder Hollow Online",
    "summary": "Races for the Cinder Hollow hack.",
    "categories": ["multiplayer"]
  },
  "listing": {
    "region": "US East",
    "game": "sam-example.cinder-hollow",
    "terms": "2026-12-23",
    "servers": [
      { "id": "main", "name": "Cinder Hollow East", "keySha256": "1d205195ce28…", "kind": "shard", "tunnel": true }
    ]
  }
}
```

Use your own IDs, and the line you copied. Then:

- `name` is what players see in the launcher. `new-key` doesn't print it, so add it to your line as shown.
- `region` is where the server is. It's one of `US West`, `US Central`, `US East`, `South America`, `EU West`, `EU
  Central`, `Asia East`, `Asia Southeast` and `Oceania`.
- `terms` is the date of the ADMG-101 Terms of Service that you agree to. If yours is out of date, the Creator Hub
  shows the right one.
- `"tunnel": true` asks ADMG-101 for an address, which the next step explains.

In the launcher, open the Exchange's **Creator Hub**, choose **Game server** and follow its steps. They check the file
and send it to a person for review. The Creator Hub shows how far it is. Go on once it's approved.

## 5. Go online

If the server still runs in local mode, stop it with Ctrl+C. Without `-f local.yml`, it starts for everyone:

```powershell
docker compose up -d
docker compose logs -f agent
```

When the log says `Players can join at wss://…`, you're online. Open your hack's page in the launcher, choose
**Dedicated Servers**, and join it yourself. Ctrl+C stops the log, not the server.

Your server got that address from ADMG-101, through Cloudflare. You don't have to open a port on your router, and
players don't see your IP address. [The server's own
instructions](https://github.com/ADMG-101/admg-101/blob/master/server/shard/README.md#how-players-reach-it) explain
how to use your own domain or your IP address instead.

If the log says something else:

| The log says | Do this |
|---|---|
| ADMG-101 doesn't know the server | Wait until the listing is approved. If it is, check that `LISTING`, `SERVER` and the key line match it |
| There was no connection to Cloudflare for 3 minutes | Turn off your VPN, or allow port 7844 in your firewall |
| Players can join, and they still can't | Check the computer's clock. It can be at most 30 seconds ahead |

If your hack has no rooms, look at `docker compose logs mods`. It names any mod the server couldn't use, and why.

## 6. Look after it

- **Back it up.** Points and everything else your players have are in the server's database. These two commands copy
  it to `shard.dump`, and [the server's
  instructions](https://github.com/ADMG-101/admg-101/blob/master/server/shard/README.md#back-up) say how to put it
  back:

  ```powershell
  docker compose exec db pg_dump -U nakama -Fc -f /tmp/shard.dump nakama
  docker compose cp db:/tmp/shard.dump shard.dump
  ```

- **Watch the traffic.** Each player uses about 55 MB an hour in a room for two and 215 MB in a full room of eight, so
  that room uses about 1.7 GB. The log shows the total every hour, and warns you when a day passes 20 GB. ADMG-101 can
  stop sending players to a server that uses far too much.
- **Set a limit you're happy with.** `MOST_PLAYERS` in `shard.env` is 100. After a change, run `docker compose up -d`
  again. That ends the rooms that are open.
- **Tell players before you stop it.** `docker compose down` takes it offline and ends every room. The data stays.

Next: [Keep a leaderboard](keep-a-leaderboard.md).
