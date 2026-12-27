<!-- DO NOT EDIT -- generated from vm-map/patch-points-kuutei.toml by tools/patch_points_build.py --build -->
# Named patch points — kuutei (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `kuutei.battle.before_calc`

Script: `CALCBTL.BIN`

CALCBTL's first instruction: a round of a battle is about to be worked out. Both sides have chosen: battle_cards holds the cards of the five posts, for the first ship, the one with the lower number, and for the second. battle_attacker and battle_defender are the two ships. A battle has three rounds at most, and control comes here in each.

| Revision | Site |
|---|---|
| `sha256:db7f5ebef79c1a2f723a034fd6d3016ef1a30f0cea00a6fe661b179151a980b0` | `0x0` |

## `kuutei.battle.done`

Script: `FIELD.BIN`

A battle on the map is over and BTL's screen is gone: battle_attacker and battle_defender are the two who fought, and ship has the HP each has left. FIELD has not looked at the result yet. A ship with no HP left loses; where both live, JUDGE names battle_winner and battle_loser next. Then the winner takes money and cards, the sunk ship goes, and the events that wait for the battle run.

| Revision | Site |
|---|---|
| `sha256:afaf3014c08d1506f83cbc678e3ce5c69471184f1d72c991ab1b7f5a5c560347` | `0x3b48` |
| `sha256:ed3c4c4c1c6ed7ca690ff23cc39cdad963773d76683fb64c86b75ab0eacfd86e` | `0x3ac5` |

## `kuutei.boot.data_layered`

Script: `SYSTEM3.BIN`

After SYSTEM3 has run INIT2, which runs the seven table scripts (AMINIT, EBINIT, RTINIT, CDINIT, SPINIT, EFINIT, MOINIT). The game has no append and no script that runs an append catalog's scripts, so with a mod that has a startup script the link puts op 0x143 here, before everything mods insert: an insertion here, and a hook here, find the tables as the startup scripts left them. Control reaches here at every boot, and again while a load restores, with the save's cells back already (docs/kuutei-data-tables.md, "The start" and "What is saved"). At a boot SYSTEM3 goes on to LOGO and OP, then to INIT, which writes the start values, and to TITLE.

Role `startup-scripts`: the link puts the call that runs the mods' startup scripts here.

| Revision | Site |
|---|---|
| `sha256:c1dcc0ce84429c2ab955dedacb4f85e8bc53fbc1d5af6bf2a131345fbba923ee` | `0x26b` |

## `kuutei.card.used`

Script: `USECARD.BIN`

USECARD's first instruction: an event card is used, and has done nothing yet: card_in_use is the card, battle_attacker the ship in turn, which uses it, and card_user the ship it is used on. The player's cards and the others' both come here.

| Revision | Site |
|---|---|
| `sha256:7a613c6612bb3ced7f977dbcfbe3538daea871fa3b577806a1898bcb279733ed` | `0x0` |

## `kuutei.game.started`

Script: `GAMESTART.BIN`

GAMESTART's exit: a play begins. The player has chosen the captain and the difficulty: chosen_captain, difficulty and arena_mode are set, the story flags, the places and the results of the last play are cleared, and a captain who has finished no play yet has the cards and values of the start. A captain who has goes on with that ship, its cards and the storage. A player who turns back goes to the title without coming here. SC000, the prologue, has run it, and goes on with its first picture.

| Revision | Site |
|---|---|
| `sha256:bf56b4d408257197b46212c06c877fc80156143e1132e0aae4a273c562d36de2` | `0xee0` |
| `sha256:c85dee553da36ea0bf1b8c2e30f35a72a91cb868861fb514df5b547d1b5f0d88` | `0xe2b` |

## `kuutei.map.after_loader`

Script: `FIELD.BIN`

After FIELD has run the map's own script (map_script_id, MP...), EIINIT and EPINIT. They have written the map: map_code and map_name, its cells, objects and events, what it takes to win and what it pays, and the ships that play (map_ship): who flies them, their level, crew, cards, money and routines. FIELD has not used them yet: SETENP works the ships' values out next. Control reaches here once for each time a map begins, and once more when the save FIELD keeps of the map's start (slot 200) is loaded. A save made on the map holds all of it, so its load goes on without the scripts.

| Revision | Site |
|---|---|
| `sha256:afaf3014c08d1506f83cbc678e3ce5c69471184f1d72c991ab1b7f5a5c560347` | `0x3cf` |
| `sha256:ed3c4c4c1c6ed7ca690ff23cc39cdad963773d76683fb64c86b75ab0eacfd86e` | `0x3cf` |

## `kuutei.map.won`

Script: `STAGECLEAR.BIN`

STAGECLEAR's first instruction: a map ends well for the player, and nothing is shown yet. map_won_rank is 1 for gold, 2 for silver, 3 for bronze. The map's event script calls it, and has set the next scene or sets it after. A map that is lost does not come here.

| Revision | Site |
|---|---|
| `sha256:0d890795df114b42c758d49680ad87bb94e6ef0b88fd896740aea4ea5cbd833b` | `0x0` |

## `kuutei.round.began`

Script: `FIELD.BIN`

A round of the map has begun: map_round has its number, the ships that come with it stand on their cells, and the events of the round have run. The first ship's turn comes next. The first round, map_round 1, comes here too, after the map's opening. A load of a save made on the map comes here again: FIELD puts turn_index at the end and starts the round over, without counting map_round up and without new ships.

| Revision | Site |
|---|---|
| `sha256:afaf3014c08d1506f83cbc678e3ce5c69471184f1d72c991ab1b7f5a5c560347` | `0x2ada` |
| `sha256:ed3c4c4c1c6ed7ca690ff23cc39cdad963773d76683fb64c86b75ab0eacfd86e` | `0x2a57` |

## `kuutei.ships.after_build`

Script: `SETENP.BIN`

SETENP's exit: every ship of the map has its values (ship), worked out from its record, its level, the difficulty and the ship's type: HP, attack, armor, speed, how many cards it takes. FIELD runs it as a map begins, for the ships that come later too, right after kuutei.map.after_loader. The values are on a save, so its load does not come here.

| Revision | Site |
|---|---|
| `sha256:d0cf485edc4d1a4075651530cc138ef713d55e2ea9a5394fdf8d0a3059ef8a36` | `0xa9a` |
| `sha256:3b627995a2d1f076b430c8954f12002a14692d5458f3fb3f6a9e574b49d20b4d` | `0x862` |

## `kuutei.shop.opened`

Script: `SHOP.BIN`

SHOP's first instruction: the player enters Eushully's shop, from a map's cell, by a card or at a place. SHOPSUB makes the list when the player buys: every card the captain ever had that may be traded and has a number in the book.

| Revision | Site |
|---|---|
| `sha256:27612615a5d16aa383cbdd7d3a7e1280cad8dca5c3bd452073b33a975d72afec` | `0x0` |
| `sha256:ef4ee22a9dad12990e5654b0031519bb4dd0529280bd21c58ae886ba5d776c51` | `0x0` |

## `kuutei.start.written`

Script: `INIT.BIN`

INIT's exit: the values a new game starts with are written (CHINIT): the four captains' ships, crew, cards and money, in captain. SYSTEM3 runs INIT before each TITLE, so control reaches here at a boot and each time the title comes back. A load does not come here: it brings the save's values.

| Revision | Site |
|---|---|
| `sha256:a7ce76faa283863afa874f6c3935d164c60d02b03690be4f424efb78bcc6ed61` | `0x3` |

## `kuutei.turn.began`

Script: `FIELD.BIN`

A ship's turn begins: battle_attacker is the ship, 1 for the player's, and turn_abilities what its crew can do. The cards laid on the map have not aged yet, and the ship has not turned the roulette. Control reaches here for every ship of turn_order, once a turn. After a load of a save made on the map the round starts over, with the first ship's turn.

| Revision | Site |
|---|---|
| `sha256:afaf3014c08d1506f83cbc678e3ce5c69471184f1d72c991ab1b7f5a5c560347` | `0x20c0` |
| `sha256:ed3c4c4c1c6ed7ca690ff23cc39cdad963773d76683fb64c86b75ab0eacfd86e` | `0x203d` |

## `kuutei.world_map.entered`

Script: `ALLMAP.BIN`

The world map comes up: place_states says which places the captain knows, and each of their scenes has been asked whether something waits there (place_has_event). Nothing is drawn yet. A load of a save made on the world map asks again and comes here too.

| Revision | Site |
|---|---|
| `sha256:2bc2b646808fca624c4634f4532839bd43de32fd5251142f937f84c00c3a36d9` | `0xa` |
