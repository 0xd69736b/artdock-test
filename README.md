# ArtDock co-op prototype — Unity network test task

Small co-op prototype for 2–4 players: players join a host, load into a level together and interact
with shared physics cubes (spawn, grab, carry, throw, delete).

- Unity 6000.3.28f1, Netcode for GameObjects 2.14, Unity Transport 2.7 (IP:port)
- Listen server (host-client); the host is the authority for the world state
- Input System, uGUI + TextMeshPro, Zenject (vendored source) for DI
- Multiplayer Tools network simulator for in-build latency/loss tests

Build: [Windows build](https://drive.proton.me/urls/BQC8208ZZ4#18uzm3CODc7h) · Video: [part 1](https://drive.proton.me/urls/5JT5H74X6M#M8jxJiAWFNj3), [part 2](https://drive.proton.me/urls/7R6ANAAE2R#L2LyBWaZgRQd) · Time spent: `32 h`

## Running

### Host and join
1. Start `artdock-test.exe`, enter a player name.
2. **Host:** enter the port as `:7777` (listens on all interfaces) or `IP:port`, press **Host**.
3. **Join:** enter the host address as `IP:port` (e.g. `192.168.0.10:7777`, `127.0.0.1:7777` on the same PC), press **Join**.
4. In the lobby the host presses **Start**; everyone loads the level together.

Notes: `localhost` is not accepted by Unity Transport, use `127.0.0.1`. On two PCs allow the app
in Windows Firewall, otherwise incoming UDP is silently dropped.

Over the internet the host must be reachable directly: forward UDP port 7777 on the host's router
(does not work behind CGNAT) or put all players into one virtual LAN (Tailscale, ZeroTier, Radmin VPN).
There is no NAT punch-through or relay.

Port `7777` is just an example; any free port works.

### Command-line arguments

| Argument | Example | Meaning |
|---|---|---|
| `-mode host\|client` | `-mode client` | Skip the menu and host / join right away |
| `-address` | `-address 127.0.0.1:7777` | Address in `IP:port` format (host: `:7777`) |
| `-name` | `-name Bob` | Player name |
| `-netDelay` | `-netDelay 75` | Simulated delay per direction, ms (RTT ≈ 2×) |
| `-netJitter` | `-netJitter 20` | Simulated jitter, ms |
| `-netLoss` | `-netLoss 5` | Simulated packet loss, % |
| `-loadDelay` | `-loadDelay 10` | Test: hang N s while loading the level (loading timeout test) |
| `-buildVersion` | `-buildVersion 0.0.0-test` | Test: fake another build version (rejected by the host) |
| `-playerId` | `-playerId dup` | Test: fixed player id (duplicate player test) |

### Running from the command line
Arguments work from any terminal (cmd, PowerShell) or from a shortcut's *Target* field. Each
command starts a separate game window; run them from the build folder:
```
artdock-test.exe -mode host -address :7777 -name Host
artdock-test.exe -mode client -address 127.0.0.1:7777 -name Client1
artdock-test.exe -mode client -address 127.0.0.1:7777 -name Client2 -netDelay 75
```
Standard Unity player arguments also work, e.g. `-logFile Client1.log` for a separate log per
instance and `-screen-width 960 -screen-height 540` for a smaller window.

### Controls

| Key | Action |
|---|---|
| WASD / arrows, mouse | Move, look |
| Shift / Space | Sprint / jump |
| Q | Spawn a cube in front of you |
| E | Grab the cube you look at / drop the held cube |
| LMB | Throw the held cube |
| X | Delete the held cube |
| C | Next player color |
| Esc | Pause menu: player list with ping, Kick (host), Leave |

## Architecture

Scenes: `Boot` (DI setup, launch arguments) → `Menu` (host / join) → `Lobby` → `Game`.

### Modules
```
Infrastructure
├─ Launch        LaunchOptions (command line), LaunchAutoStarter, BuildInfo
├─ Installers    ProjectInstaller (project-wide), GameInstaller (Game scene)
├─ EntryPoints   Boot / Menu / Lobby / Game scene entry points
└─ Network
   ├─ ConnectionService       host / join / leave, connection state, disconnect reason
   ├─ ITransportAdapter       transport-specific setup behind one interface (UTP/UnityTransportAdapter)
   ├─ Approve                 ConnectionApprovalHandler + IApproveRule list, payload providers
   ├─ Session                 replicated session state (phase, players, ping, color), host logic, kick
   ├─ Levels                  synchronized level loading with timeout
   └─ Spawn                   player spawner, Zenject injection into network prefabs
Player   input (IPlayerInput), motor, camera, name plate, color (PlayerView)
Items    NetworkPhysicalItem, ItemAuthority (host-side rules), ItemRegistry, PlayerItemHands (owner input)
UI       menu, lobby / player list, HUD, loading screen
```
Dependencies point inward: UI and gameplay depend on interfaces and services from `Infrastructure`,
nothing in `Infrastructure` knows about UI. Only `UnityTransportAdapter` and the composition root
(`ProjectInstaller.InstallTransport`) reference Unity Transport; everything else uses NGO's abstract
`NetworkTransport` (e.g. ping reads `GetCurrentRtt`, which every NGO transport implements).

### Composition (Zenject)
- `ProjectContext` holds the long-lived services: `NetworkManager`, `ConnectionService`, the transport
  adapter, approval rules, session state, level loading, input, item rules.
- Network prefabs (player, cube, session state) are instantiated through a custom prefab handler
  (`NetworkPrefabInjector`), so `[Inject]` works on spawned `NetworkBehaviour`s on every peer.
- Configs are ScriptableObjects: `SessionConfig` (max players, load timeout, colors), `ItemConfig`
  (limits, ranges, speeds).

### Extension points
- **Transport:** implement `ITransportAdapter` (transport instance, address format, host/client setup)
  and rebind it in `ProjectInstaller.InstallTransport`. Nothing else changes.
- **Approval rule:** implement `IApproveRule` and bind it; rules run in binding order, the first
  failure becomes the disconnect reason.
- **Connection payload:** `IConnectionPayloadProvider` (e.g. a platform account ID instead of a per-launch GUID).
- **Item type:** a prefab with `NetworkObject` + `NetworkPhysicalItem` (or a subclass), registered in
  the network prefab list; grab/throw/ownership logic is shared.

## Networking

### Who owns what

| State | Authority | How it is replicated |
|---|---|---|
| Session phase, player list, ping, color | Host | `NetworkVariable` + `NetworkList` on `SessionNetworkState` |
| Player avatar | Owner (client) | Owner-authoritative `NetworkTransform` |
| Free cube | Host physics | Host-owned `NetworkTransform`, kinematic on clients |
| Held cube | Holder | Ownership moves to the holder; owner writes the pose |
| Spawn / grab / release / delete | Host decides | Client RPC → validation in `ItemAuthority` |

### Connection and session lifecycle
- **Approval:** the client sends a JSON payload (name, player id, build version). Rules in order:
  build version → name → session phase → max players (4) → duplicate player id. The client sees a
  readable reason: session full, different version, already in session, invalid name, game loading,
  loading timeout, kicked.
- **Lobby:** a replicated player list; only the host can press Start.
- **Loading:** the host loads the Game scene with NGO scene management. Clients that do not finish
  within 30 s are disconnected with `loading_timeout`; the rest start playing.
- **Late join:** allowed in the lobby and in game (blocked only while loading). The joiner gets the
  scene, the session list (names, colors) and all spawned cubes with their current owner/holder,
  then the host spawns its avatar.
- **Client leaves** (menu or Alt+F4): the host removes it from the list; a cube it held is dropped
  where it is and becomes host-simulated again.
- **Host leaves:** clients return to the menu with "Host left the session". No host migration.

### Characters
Owner-authoritative: the owner moves its `CharacterController` locally and `NetworkTransform`
replicates position and yaw (camera pitch stays local). Remote avatars are interpolated with
`Lerp`, whose buffer follows RTT; half-float precision is off (see *Bad networks*). No server
validation of movement — acceptable for a co-op prototype, called out in *Known issues*.

### Items: grab and throw
- **Free cube** is simulated by the host only (`IsServer && !IsHeld`).
- **Grab:** client sends `RequestGrabRpc(NetworkObjectReference)`. The host checks range (with lag
  tolerance), that the cube is free and the client holds nothing; **the first request wins**, the
  loser gets a rejection. The host sets `holder` (server-written `NetworkVariable`) and gives
  ownership to the holder, who places the cube at its hold anchor every `LateUpdate`.
- **Throw / drop:** client sends the release pose and the desired velocity; the host takes ownership back, restores
  physics and applies the velocity clamped to `maxThrowSpeed`.
- **No prediction:** the initiator waits one RTT before the cube reacts. In exchange there are no
  rollbacks or corrections; grab prediction would be the next step.
- **Limits:** spawn cooldown 0.4 s, max 40 cubes, cubes that fall below the level are despawned.

### What is sent, and how often
- NGO tick rate 30 Hz. `NetworkTransform` sends only changed axes above a small threshold, so
  resting cubes and idle players cost nothing.
- Session list: only on change; ping is written once per second and only if it changed by ≥ 2 ms.
- RPCs only on player actions (spawn, grab, release, delete, color) and kick.

### Bad networks
Tested with the built-in simulator (`-netDelay/-netJitter/-netLoss`) and with Clumsy on loopback
(150 ms per direction ≈ 300 ms RTT; 100 ms + 5 % drop). Findings:
- **Half-float positions + ownership change** made a thrown cube jump sideways under jitter (a delta
  arrived before the new base). Half-float is off for players and cubes.
- **`LegacyLerp`** keeps a fixed 1–2 tick buffer and stutters under jitter; **`Lerp`** sizes the
  buffer from RTT.
- **Disconnect reasons can be lost:** NGO sends the reason and closes the connection in the same frame;
  under latency the close can overtake the message. The client then shows a fallback ("The host
  rejected the connection" / "Host left the session"). Kick does not rely on it: the host first tells the client by RPC (reliable,
  survives loss), the client leaves by itself, and the host force-disconnects only after 3 s.
- **Ping** is the last RTT sample of Unity Transport. Timestamps are per frame, so on one PC at 60 fps
  it shows ~30–50 ms, and unfocused windows produce spikes.

## Known issues and limitations
- No client-side prediction for grab/throw: actions wait one RTT.
- Player movement is not validated by the host (owner-authoritative).
- `PlayerId` is generated per launch, so the duplicate check only works with `-playerId`.
- A disconnect reason can be lost under latency (fallback text is shown); a custom pre-approval
  handshake would fix it the same way the kick does.
- A killed client stays on the host for up to 30 s (transport timeout) and may take a slot.
- Simulated delay above ~4.5 s per direction cannot connect (NGO connection timeout 10 s).
- Direct IP:port only: internet play needs port forwarding or a virtual LAN. Unity Relay (join code)
  or Steam Datagram Relay would remove this; both fit behind a new `ITransportAdapter`.
- Colors are not unique: two players can pick the same color.
- Ping is a single raw sample (no smoothing).

## What to improve
- Split bindings in Zenject, move related to Game scene to Game Installer, related to Lobby - lobby installer and so on
- Replace some Update code with events
- Maybe switch to server authoritative model instead of owner, as client might be modified and cheat other players.
- Add prediction feature for better game feel

## Third-party code
- Zenject (vendored source in `Assets/Plugins`): `[RuntimeInitializeOnLoadMethod]` removed from three
  generic pool classes, because Unity 6 rejects it in generic classes (marked `// PATCH`).
- Unity packages: Netcode for GameObjects, Unity Transport, Multiplayer Tools, Input System, TextMeshPro.
