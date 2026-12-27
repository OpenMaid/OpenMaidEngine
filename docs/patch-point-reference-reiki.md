<!-- DO NOT EDIT -- generated from vm-map/patch-points-reiki.toml by tools/patch_points_build.py --build -->
# Named patch points — reiki (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `reiki.base.taken`

Script: `ALLMAP.BIN`

A legion has taken a base: chosen_map is the base, base[chosen_map].owner the country that has it now, and battle_loser_country the one that had it. The battle has halved its level (ADDMAPLV). When it was a capital the country has fallen already (reiki.country.fallen).

| Revision | Site |
|---|---|
| `sha256:60343563ec9c7ae001761fede22150657b99310e33b2446a99c29a2e4f93e854` | `0x3015` |
| `sha256:2df0c42521fffaa63fd3552eb8e1971d09ee8c26e06996d976ddd63ec16d044e` | `0x3023` |

## `reiki.battle.began`

Script: `BTL.BIN`

A battle begins: battle_legions holds the two legions, side 1 the player's or a friend's when one is in it. Their units are counted (battle_unit_count, battle_order), a base's guard is made, and nothing is drawn yet. The first round starts next. battles, battle_kinds and battle_places say at battle_now who attacks whom, where and in what kind of fight. A play with the option that wins every battle ends it before this place.

| Revision | Site |
|---|---|
| `sha256:9ee3045235ee71288e6c007ba958a23ddad7b427c4300718907c952fdce11c13` | `0xbc6` |
| `sha256:9be146dfac6230e0bdfeb10ce8d7ccca3df8b1dc207c7cfbbd26ce9b495162ec` | `0xbc6` |

## `reiki.battle.done`

Script: `BTL.BIN`

BTL's last instruction: the battle is over and its screen gone. battle_winner_side is the side that won, 0 the one that attacked (battles), and battle_winner_country and battle_loser_country are the countries. The units that fell are out of their legions, and the points, the morale and the finds are given. A plot's battles come here too. A play with the option that wins every battle does not.

| Revision | Site |
|---|---|
| `sha256:9ee3045235ee71288e6c007ba958a23ddad7b427c4300718907c952fdce11c13` | `0x8169` |
| `sha256:9be146dfac6230e0bdfeb10ce8d7ccca3df8b1dc207c7cfbbd26ce9b495162ec` | `0x8188` |

## `reiki.battle.skills_chosen`

Script: `CALCBTL.BIN`

A round of a battle is about to be worked out, and every unit has chosen: battle_skill_choice (0 a plain attack, below 0 a retreat), battle_target_sides and battle_target_slots, by side and slot. battle_round is the round, 1 to 3.

| Revision | Site |
|---|---|
| `sha256:dec5426d75d4cf6863a92a20a6e87eb651a8c60ca50ad6969d477aac1836f155` | `0xfd` |

## `reiki.boot.data_layered`

Script: `INIT2.BIN`

INIT2 has run the 21 table scripts of the boot and written the names of the relations, races, kinds and difficulties and the countries' capitals: the tables are as the game has them. No script of the game runs an append catalog's scripts, so with a mod that has a startup script the link puts op 0x143 here, before everything mods insert: an insertion here, and a hook here, find the tables as the startup scripts left them. Two scripts run INIT2: SYSTEM3 at every boot, and CALLBACK_LOAD at every load, with the save's cells back already (docs/reiki-data-tables.md, "The start" and "Where the data is"). INIT2 goes on from here to what a save has of the tables: it cuts the people of each legion's units to unit_people and works out their most hit points anew.

Role `startup-scripts`: the link puts the call that runs the mods' startup scripts here.

| Revision | Site |
|---|---|
| `sha256:af0b129fc5cb053db805e0d097a95583de8b294bd111107510044c6ad3fb5dac` | `0x1c5` |
| `sha256:aba472ba810b5f070cb5f86076a87759ad3f7ca5ceae2a02566225d3cca40146` | `0x21f` |

## `reiki.country.acts`

Script: `CNRTN.BIN`

CNRTN's first instruction: a country that the player does not lead has its turn, and goes through its routine next: acting_country is the country. What a mod changes of its row in country_routine counts for this turn already.

| Revision | Site |
|---|---|
| `sha256:4b7388d1eeb023b802630453e27ad38f3fd0a71fb3a6340526f93caa0718f19b` | `0x0` |
| `sha256:7ab2369c6779bf5f65ad1d788ae93bec7a937ce49e1fd71a6d593f5ab2edde74` | `0x0` |

## `reiki.country.fallen`

Script: `REMOVECN.BIN`

A country has fallen: target_country is the country and acting_country the one that beat it. Its legions are gone, its bases belong to the winner, and it has no relations any more (country_relation[…].relations is 0).

| Revision | Site |
|---|---|
| `sha256:cd4964a1ca28b662f2c4d1b1f9c3df9dc73f0362e828875313c30827dc4814df` | `0x1cb` |

## `reiki.damage.calculated`

Script: `CALCDMG.BIN`

CALCDMG's exit: one attack is reckoned: damage_result is the damage and damage_hit_chance the chance to hit in percent. damage_attacker_legion and damage_attacker_slot name the unit that attacks, damage_target_legion and damage_target_slot the one that is hit, damage_skill the skill, and damage_place where it is. damage_by_plot is 1 for a plot's attack, which has no attacker.

| Revision | Site |
|---|---|
| `sha256:fa61f63b4d244066b0b1cdad6177b6cfe29ce75cf5ff6c0dc1a4e1275656e3ae` | `0x2919` |
| `sha256:46f080923fd4772ca9f3a9cfb4f007b988946c6c6f3a92c5e6d912ba4476b769` | `0x2a1a` |

## `reiki.frame.passed`

Script: `ALLMAP.BIN`

A frame of the week has passed on the map: frame has its number, 1 to 100. The legions have moved, the battles of the frame are fought, and the countries whose turn came have acted. After frame 100 the week ends. Control reaches here a hundred times a week.

| Revision | Site |
|---|---|
| `sha256:60343563ec9c7ae001761fede22150657b99310e33b2446a99c29a2e4f93e854` | `0x1037` |
| `sha256:2df0c42521fffaa63fd3552eb8e1971d09ee8c26e06996d976ddd63ec16d044e` | `0x1037` |

## `reiki.game.started`

Script: `GAMESTART.BIN`

GAMESTART's last instruction: a play begins. Every country has its money, items and reserve (country_state), its first legions stand (legion), and so do the guards of the labyrinths. week and frame are 0, start_kind, extra_mode and difficulty say what the player chose, and the first scene waits in scene_queue. A player who turns back goes to the title without coming here.

| Revision | Site |
|---|---|
| `sha256:b5f70a39c622af4b4db5fb867cc2762ef5077231f7e4f792d78aed7e9556b764` | `0x17fe` |
| `sha256:3e63554aaf54ee7d98f54ab38cb3b0998811e2adeedf5a6b20b80bef97b4a12a` | `0x1dee` |

## `reiki.legion.organized`

Script: `ORGANIZE.BIN`

ORGANIZE has made a legion of its template, or filled one up: legion_arg is the legion, acting_country its country (0 for a labyrinth's guard), and legion holds its units, people, morale, items and routines. A country that could not pay does not come here. GAMESTART makes the first legions and the labyrinths' guards this way too, and BTL a base's own guard, legion 291.

| Revision | Site |
|---|---|
| `sha256:3efb9b7d4d591967c1d89f4b2f6f40734783666ec6991d0d4d6af6567c795990` | `0x101f` |
| `sha256:60291c91395f32e61e9dfd8501ab3a370303c3861e5bd884d349491a315c0c7d` | `0x1074` |

## `reiki.plot.begins`

Script: `PLOT.BIN`

PLOT's first instruction: a plot is carried out and has cost nothing yet: plot_arg is the plot, acting_country the country that does it, legion_arg and slot_arg the unit that does it when the plot takes one, and target_country, chosen_map, target_legion and plot_option are what it is aimed at. The player's plots and the other countries' both come here.

| Revision | Site |
|---|---|
| `sha256:1dd8c61a3a4319f4b38aa5a59e8b811a093c5c452f6852862daa395d5a4a1fde` | `0x0` |
| `sha256:ecc6a98016af06d988482dc40ee57636c594033b2ac0b2041ba89c846bbdbe3b` | `0x0` |

## `reiki.plot.done`

Script: `PLOT.BIN`

The plot has had its effect, a battle that it came to is over, and the page that tells of it comes next: message_plot_part says which of its messages, and plot_result_values the numbers in it. A plot whose page is left out goes past here too.

| Revision | Site |
|---|---|
| `sha256:1dd8c61a3a4319f4b38aa5a59e8b811a093c5c452f6852862daa395d5a4a1fde` | `0x2892` |
| `sha256:ecc6a98016af06d988482dc40ee57636c594033b2ac0b2041ba89c846bbdbe3b` | `0x2892` |

## `reiki.shop.stocked`

Script: `SHOP.BIN`

The shop opens and its goods are drawn: gifts_drawn holds the twelve entries of the list gift_list (gift). Nothing is shown yet. What a mod changes in gifts_drawn is on sale.

| Revision | Site |
|---|---|
| `sha256:76752cf0d7e8d5dc2f6e171c20a1aaf164d29053a6677f7a3c10afb0bc6a6020` | `0x76` |
| `sha256:aedce3c09ff389956d9fcbf362bc88b4cc7c6a195f982e300827a62b62385d26` | `0x76` |

## `reiki.start.written`

Script: `INIT.BIN`

INIT's exit: the values a new game starts with are written: the heroines and the leader (CHINIT), the bases (MPINIT, base) and the countries' relations, friendship, money, items, legions and units (CNINIT, country_relation and country_start). Control reaches here at a boot, before the title, and once more as a new game begins, before GAMESTART puts the countries' start into what they have. A load does not come here: it brings the save's values.

| Revision | Site |
|---|---|
| `sha256:78f2acd718846389f98522b511a49bf8a4b3876941598c101d61948486946a14` | `0xef` |
| `sha256:0de76d1b1540663592cd23e8dcdfca407cf9099f7905ea6dffdf23cd17d9fc29` | `0x109` |

## `reiki.units.decided`

Script: `DECIDESUMMON.BIN`

DECIDESUMMON's exit: unit_player_may_have says for each unit whether the player can get it. The script clears the list and goes through the game's own units, by the items and units had and the story flags, so a unit that a mod adds is 0 until something here sets it: 1 lets the troop page raise it and the shop mark it, below 0 is a single hero that only an affair gives. Control reaches here each time the troop page or the shop opens, when a unit is changed, twice at the end of a week, and for each unit given to the player (ADDUNIT).

| Revision | Site |
|---|---|
| `sha256:bb76841a4e715619eac62cbc7e2fb1d2089d963591450d0fd29c927c4d5ec794` | `0x46ef` |
| `sha256:89785f571c99cfde497d124cbac451aad36c534bde868cbd961cebf2939a90bb` | `0x4701` |

## `reiki.week.affairs_decided`

Script: `AFFAIR.BIN`

The week is over, and its affairs are chosen: affairs_now is 1 for each, 2 for one whose page has to be opened. Nothing of them has come about yet. The relations have moved (DECIDEREL), and unit_player_may_have says which units the player can get. The affairs a plot asked for (affair_forced) are forgotten next. COMMITAFFAIR carries out whatever affairs_now says.

| Revision | Site |
|---|---|
| `sha256:07beb9990ed65d44264e8caf06b6058abe4ce81077443ca88fe1cab2689e57b9` | `0x142` |
| `sha256:a6c693f36d6d67c47d1f746f21104e0873ddb530ff59293520b77f0f3f0ef6b0` | `0x142` |

## `reiki.week.began`

Script: `AFFAIR.BIN`

AFFAIR's exit: a new week begins. week has its number, counted from 0, and frame is 0. The scenes that open the week wait in scene_queue. The first week of a play does not come here (reiki.game.started).

| Revision | Site |
|---|---|
| `sha256:07beb9990ed65d44264e8caf06b6058abe4ce81077443ca88fe1cab2689e57b9` | `0x1e60` |
| `sha256:a6c693f36d6d67c47d1f746f21104e0873ddb530ff59293520b77f0f3f0ef6b0` | `0x1ecc` |

## `reiki.week.settled`

Script: `AFFAIR.BIN`

The week's accounts are made: the affairs have come about (COMMITAFFAIR), each base has its new people and each country its income and magic (SETTLEMENT). The cells that end in last_week hold what was before. The review pages come next, with an autosave before them. Its load goes on there and does not come here again.

| Revision | Site |
|---|---|
| `sha256:07beb9990ed65d44264e8caf06b6058abe4ce81077443ca88fe1cab2689e57b9` | `0x1f7` |
| `sha256:a6c693f36d6d67c47d1f746f21104e0873ddb530ff59293520b77f0f3f0ef6b0` | `0x20b` |
