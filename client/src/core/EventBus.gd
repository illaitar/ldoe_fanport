extends Node
## Autoload: EventBus — strictly-typed decoupled signals across gameplay, world, and UI layers.

signal player_hp_changed(hp: int, max_hp: int)
signal player_needs_changed(hunger: float, thirst: float, cold: float)
signal player_xp_changed(level: int, xp: int, xp_next: int)
signal player_sneak_changed(active: bool)
signal player_auto_changed(active: bool)
signal player_died()

signal inventory_changed()
signal equipment_changed()
signal weapon_changed(item_id: String, durability: int, max_durability: int)

signal interact_target_changed(target: Node)
signal attack_target_changed(target: Node)
signal search_progress_changed(active: bool, progress: float, world_pos: Vector3)

signal damage_dealt(target: Node, amount: int, is_crit: bool, world_pos: Vector3)
signal toast_requested(text: String)
signal floating_delta_requested(text: String, is_alert: bool)
signal speech_bubble_requested(text: String, duration: float)

signal location_changed(location_id: String, sub_floor: int)
signal travel_arrived(location_id: String)
signal settings_changed()
signal bunker_state_changed()
signal world_state_changed()

signal modal_opened(modal_name: String)
signal modal_closed(modal_name: String)
