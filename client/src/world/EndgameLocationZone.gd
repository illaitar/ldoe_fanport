class_name EndgameLocationZone
extends Node3D
## Unified APK 3D loader & gameplay orchestrator for Port, Sewers, Genesis Laboratory (Sector A1 & A2),
## and Northern/Eastern Watchtowers.
## Audited IL2CPP RVAs:
##   - Port Delivery: DeliveryContractsDialog (0x51F8E44), DeliveryContractsViewModel::StartDelivery (0x51FD7A8),
##     FinalizeContract (0x51F4E24), GenerateEvents (0x51FDA40), UpdateReputationLevel (0x5200D6C)
##   - Genesis Lab: BioreactorDialog::DropStackToBioreactor (0x51584E8), OnBioreactorEnergyAmountChanged (0x5157DCC),
##     LaboratoryTerminalPerksDialog::OnApplyPerkButton (0x4FCF3B4), OnApplyPerkConfirmButton (0x4FCF4A8)
##   - Watchtowers: UseWatchtowerLocationAction::CompleteByAction (0x45C9558),
##     WatchtowerCollectionStructureController::OnCollectionIsCompleted (0x4C4E020)
##   - Motorboat: BoatCollectionStructureController::OnCollectionIsCompleted (0x4BEC800)

signal request_exit_to_map()
signal request_enter_subzone(target_loc_id: String)
signal request_port_delivery()
signal request_lab_terminal()
signal request_chopper()
signal request_motorboat_voyage(destination_id: String)
signal sewer_ladder_warning(wing_id: String)
signal watchtower_unlocked(region_id: String, unlocked_locations: Array[String])

const ENDGAME_ZONE_IDS := ["port", "sewers", "genesis_lab", "watchtower_north", "watchtower_east"]
const MAX_PORT_REP_LEVEL: int = 50
const PORT_REP_XP_PER_LEVEL: int = 100
const SUNKEN_KEY_MILESTONES := [2, 5, 10, 15, 20, 25, 30, 35, 40, 45, 50]
const MOTORBOAT_REQUIRED_PARTS := {
	"propeller": 2,
	"water_pump": 4,
	"glass": 8,
	"rubber_hose": 8,
	"fiberglass": 6,
	"engine_parts": 6,
}

const DELIVERY_CRATES := {
	"delivery_box_wood": {
		"id": "delivery_box_wood",
		"name": "Ящик с материалами",
		"icon_sprite": "Icon_Box_Delivery_Post1",
		"cost": {"wood_log": 6, "stone": 4},
		"rep_xp": 55,
		"coins": 6,
	},
	"delivery_box_med": {
		"id": "delivery_box_med",
		"name": "Медицинский контейнер",
		"icon_sprite": "Icon_Box_Delivery_Post2",
		"cost": {"bandage": 3, "cloth": 4},
		"rep_xp": 90,
		"coins": 10,
	},
	"delivery_box_mil": {
		"id": "delivery_box_mil",
		"name": "Военный груз «Генезис»",
		"icon_sprite": "Icon_Box_Delivery_Post3",
		"cost": {"iron_ore": 6, "rope": 4},
		"rep_xp": 135,
		"coins": 16,
	},
}

const DELIVERY_ROUTES := {
	"local_pier": {
		"id": "local_pier",
		"name": "Ближний причал",
		"risk_pct": 15,
		"rep_mult": 1.0,
		"desc": "Короткий маршрут вдоль берега. Низкий риск, стабильная репутация.",
	},
	"quarantine_bridge": {
		"id": "quarantine_bridge",
		"name": "Карантинный мост",
		"risk_pct": 35,
		"rep_mult": 1.45,
		"desc": "Средний риск засады или кислотного тумана. +45% репутации порта.",
	},
	"genesis_barge": {
		"id": "genesis_barge",
		"name": "Баржа «Генезис»",
		"risk_pct": 55,
		"rep_mult": 2.0,
		"desc": "Опасный рейс через заражённые воды. Двойная репутация и шанс на бонус-ключ.",
	},
}

const DELIVERY_EVENTS := [
	{"id": "clear_sailing", "title": "Чистый проход", "rep_bonus": 25, "loss_pct": 0.0, "positive": true},
	{"id": "rescue_beacon", "title": "Спасён маяк «Генезис»", "rep_bonus": 45, "loss_pct": 0.0, "positive": true},
	{"id": "acid_fog", "title": "Кислотный туман", "rep_bonus": 0, "loss_pct": 0.25, "positive": false},
	{"id": "bandit_ambush", "title": "Засада рейдеров", "rep_bonus": 0, "loss_pct": 0.35, "positive": false},
]

const BIOREACTOR_FUEL_VALUES := {
	"spore_sample": 35,
	"seaweed": 20,
	"berries": 12,
	"wood_log": 10,
	"plant_fiber": 8,
}

const LAB_PERKS := {
	"perk_agility": {
		"id": "perk_agility",
		"name": "Боевая ловкость",
		"desc": "+20% к урону игрока и ускоренная перезарядка",
		"icon_sprite": "Icon_Perk_25_Max_Hit",
		"damage_mult": 1.20,
	},
	"perk_pass": {
		"id": "perk_pass",
		"name": "Пропуск «Генезис»",
		"desc": "Отключает ловушки и автоматически открывает защитные двери",
		"icon_sprite": "Icon_Perk_All_Traps_Shutdown",
		"unlock_all_doors": true,
	},
	"perk_jagged_wounds": {
		"id": "perk_jagged_wounds",
		"name": "Охотник на боссов",
		"desc": "+35% урона по Некро-Гибриду и Карриону Mk VII",
		"icon_sprite": "Icon_Perk_Antiboss",
		"boss_damage_mult": 1.35,
	},
	"perk_new_rules": {
		"id": "perk_new_rules",
		"name": "Новые правила",
		"desc": "+1 гарантированная Карта ранга A с каждого босса сектора",
		"icon_sprite": "Icon_Perk_Additional_Loot",
		"bonus_cards": 1,
	},
	"perk_clean_slate": {
		"id": "perk_clean_slate",
		"name": "Чистый лист",
		"desc": "Защита от токсичных спор и кислотных луж Лаборатории",
		"icon_sprite": "Icon_Perk_Disease_Immune",
		"spore_immune": true,
	},
}

const LAB_THREATS := {
	"threat_iron_skin": {
		"id": "threat_iron_skin",
		"name": "Железная шкура",
		"desc": "Запас здоровья врагов Лаборатории увеличен на 30%",
		"icon_sprite": "Icon_Threat_Increased_Health",
		"enemy_hp_mult": 1.30,
	},
	"threat_bloodlust": {
		"id": "threat_bloodlust",
		"name": "Жажда крови",
		"desc": "Враги наносят на 25% больше урона в ближнем бою",
		"icon_sprite": "Icon_Threat_Increased_Damage",
		"enemy_dmg_mult": 1.25,
	},
	"threat_thorns": {
		"id": "threat_thorns",
		"name": "Бронированная мутация",
		"desc": "Враги получают +20% дополнительной брони и прочности",
		"icon_sprite": "Icon_Threat_Increased_Armor",
		"enemy_hp_mult": 1.20,
	},
	"threat_explosive": {
		"id": "threat_explosive",
		"name": "Споровый взрыв",
		"desc": "Заражённые взрываются облаком спор после гибели",
		"icon_sprite": "Icon_Threat_Explosive_Zombies",
		"explosive_death": true,
	},
	"threat_boss_enrage": {
		"id": "threat_boss_enrage",
		"name": "Ярость прототипов",
		"desc": "Боссы Секторов A1 и A2 получают +20% ОЗ и +15% урона",
		"icon_sprite": "Icon_Threat_Boss_Damage_And_Hp",
		"boss_hp_mult": 1.20,
		"boss_dmg_mult": 1.15,
	},
}

const WATCHTOWER_UNLOCKS := {
	"north": {
		"region_name": "Северный регион (Дубы и Зима)",
		"locations": ["oak_woods", "oak_bushes", "winter_pine_forest", "winter_copper_hills"],
	},
	"east": {
		"region_name": "Восточный регион (Блэкпорт ПУ и Болота)",
		"locations": ["police_station", "swamp_mire", "swamp_ruins"],
	},
}

const NEW_ITEMS_SNIPPET := {
	"propeller": {
		"id": "propeller",
		"name": "Гребной винт",
		"description": "Редкая деталь из канализации порта для сборки моторной лодки.",
		"category": "resource",
		"max_stack": 10,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "boat_screw",
	},
	"water_pump": {
		"id": "water_pump",
		"name": "Водяной насос",
		"description": "Узел охлаждения двигателя моторной лодки. Находится в канализации порта.",
		"category": "resource",
		"max_stack": 10,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "boat_pump",
	},
	"glass": {
		"id": "glass",
		"name": "Стекло",
		"description": "Прочное листовое стекло для кабины лодки и лабораторных приборов.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "res_glass",
	},
	"rubber_hose": {
		"id": "rubber_hose",
		"name": "Резиновый шланг",
		"description": "Гибкий армированный шланг из портовой канализации для моторной лодки.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "res_rubber_hose",
	},
	"fiberglass": {
		"id": "fiberglass",
		"name": "Стекловолокно",
		"description": "Композитный материал для корпуса моторной лодки и укреплений.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "res_fiberglass",
	},
	"sunken_crane_key": {
		"id": "sunken_crane_key",
		"name": "Ключ от крана порта",
		"description": "Активирует портовый кран, чтобы поднять затонувший ящик со дна.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "genesis_reputation_key",
	},
	"sunken_box": {
		"id": "sunken_box",
		"name": "Затонувший ящик",
		"description": "Тяжёлый проржавевший контейнер со дна порта. Требуется кислотная ванна.",
		"category": "resource",
		"max_stack": 1,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "sunken_box",
	},
	"delivery_box_wood": {
		"id": "delivery_box_wood",
		"name": "Ящик с материалами",
		"description": "Упакованный контрактный груз для станции доставки порта.",
		"category": "resource",
		"max_stack": 10,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "Icon_Box_Delivery_Post1",
	},
	"delivery_box_med": {
		"id": "delivery_box_med",
		"name": "Медицинский контейнер",
		"description": "Контейнер с медикаментами для доставки в порту.",
		"category": "resource",
		"max_stack": 10,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "Icon_Box_Delivery_Post2",
	},
	"delivery_box_mil": {
		"id": "delivery_box_mil",
		"name": "Военный груз «Генезис»",
		"description": "Защищённый контейнер с высоким вознаграждением репутации порта.",
		"category": "resource",
		"max_stack": 10,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "Icon_Box_Delivery_Post3",
	},
	"lab_card_a": {
		"id": "lab_card_a",
		"name": "Карта ранга A",
		"description": "Ключ-карта доступа Сектора A Лаборатории «Генезис».",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "lab_pass_card_a",
	},
	"lab_card_a_hard": {
		"id": "lab_card_a_hard",
		"name": "Карта ранга A+",
		"description": "Элитная карта доступа Сектора A повышенной сложности.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "lab_pass_card_a_hard",
	},
	"spore_sample": {
		"id": "spore_sample",
		"name": "Образец спор",
		"description": "Высокоэнергетическое биотопливо для биореактора Лаборатории «Генезис».",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "res_sample_spore",
	},
	"seaweed": {
		"id": "seaweed",
		"name": "Водоросли",
		"description": "Органическое сырьё из прибрежных вод. Заряжает биореактор Лаборатории.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "res_seaweed",
	},
	"titanium_bar": {
		"id": "titanium_bar",
		"name": "Титановый слиток",
		"description": "Сверхпрочный сплав из хранилищ Лаборатории «Генезис».",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "res_titanium_alloy_bar",
	},
	"generator": {
		"id": "generator",
		"name": "Электрогенератор",
		"description": "Переносной дизельный генератор для запуска сторожевых вышек.",
		"category": "resource",
		"max_stack": 1,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "generator",
	},
}

const NEW_ENEMIES_SNIPPET := {
	"toxic_spewer": {
		"id": "toxic_spewer",
		"name": "Токсичный извергатель",
		"max_hp": 140,
		"damage": 16,
		"attack_cooldown": 1.0,
		"attack_range": 1.7,
		"move_speed": 3.4,
		"aggro_radius": 8.5,
		"sneak_aggro_mult": 0.45,
		"ranged_spit": true,
		"spit_damage": 22,
		"spit_range": 8.0,
		"spit_cooldown": 3.0,
		"spit_windup": 0.6,
		"spit_radius": 1.8,
		"loot_table": "zombie_toxic",
		"rig": "toxic_spitter",
	},
	"berserker": {
		"id": "berserker",
		"name": "Берсерк канализации",
		"max_hp": 420,
		"damage": 58,
		"attack_cooldown": 1.45,
		"attack_range": 2.1,
		"move_speed": 2.45,
		"aggro_radius": 9.0,
		"sneak_aggro_mult": 0.5,
		"scale_mult": 1.18,
		"loot_table": "zombie_frenzied_giant",
		"rig": "frenzied_giant",
	},
	"fetid_corpse": {
		"id": "fetid_corpse",
		"name": "Зловонный труп",
		"max_hp": 260,
		"damage": 18,
		"attack_cooldown": 1.4,
		"attack_range": 1.95,
		"move_speed": 2.35,
		"aggro_radius": 8.0,
		"sneak_aggro_mult": 0.45,
		"aoe_damage": 40,
		"aoe_radius": 3.5,
		"aoe_telegraph": 1.0,
		"aoe_cooldown": 4.4,
		"loot_table": "zombie_toxic_fat",
		"rig": "floater_bloater",
	},
	"lab_screamer": {
		"id": "lab_screamer",
		"name": "Крикун Лаборатории",
		"max_hp": 160,
		"damage": 18,
		"attack_cooldown": 0.85,
		"attack_range": 1.65,
		"move_speed": 3.85,
		"aggro_radius": 9.5,
		"sneak_aggro_mult": 0.55,
		"loot_table": "zombie_toxic",
		"rig": "fast_biter",
	},
	"lab_juggernaut": {
		"id": "lab_juggernaut",
		"name": "Джаггернаут «Генезис»",
		"max_hp": 520,
		"damage": 45,
		"armor": 15,
		"attack_cooldown": 1.5,
		"attack_range": 2.1,
		"move_speed": 2.2,
		"aggro_radius": 9.0,
		"sneak_aggro_mult": 0.5,
		"aoe_damage": 55,
		"aoe_radius": 3.8,
		"aoe_telegraph": 1.0,
		"aoe_cooldown": 4.2,
		"scale_mult": 1.24,
		"loot_table": "zombie_toxic_fat",
		"rig": "toxic_abomination",
	},
	"necrotic_hybrid": {
		"id": "necrotic_hybrid",
		"name": "Некро-Гибрид (Босс A1)",
		"max_hp": 1400,
		"damage": 52,
		"armor": 12,
		"attack_cooldown": 1.3,
		"attack_range": 2.35,
		"move_speed": 3.0,
		"aggro_radius": 11.5,
		"sneak_aggro_mult": 0.9,
		"scale_mult": 1.26,
		"boss": true,
		"is_boss": true,
		"loot_table": "zombie_necrotic_hybrid",
		"rig": "blind_one",
	},
	"carrion_mk7": {
		"id": "carrion_mk7",
		"name": "Каррион Mk VII (Босс A2)",
		"max_hp": 1800,
		"damage": 60,
		"armor": 18,
		"attack_cooldown": 1.35,
		"attack_range": 2.45,
		"move_speed": 2.75,
		"aggro_radius": 12.0,
		"sneak_aggro_mult": 0.95,
		"aoe_damage": 65,
		"aoe_radius": 4.2,
		"aoe_telegraph": 1.05,
		"aoe_cooldown": 4.0,
		"scale_mult": 1.32,
		"boss": true,
		"is_boss": true,
		"loot_table": "zombie_carrion_mk7",
		"rig": "toxic_abomination",
	},
}

const NEW_LOOT_SNIPPET := {
	"port_dock_crate": {
		"id": "port_dock_crate",
		"min_drops": 3,
		"entries": [
			{"item_id": "glass", "chance": 0.85, "min_count": 2, "max_count": 4},
			{"item_id": "fiberglass", "chance": 0.75, "min_count": 1, "max_count": 3},
			{"item_id": "rubber_hose", "chance": 0.70, "min_count": 1, "max_count": 3},
			{"item_id": "seaweed", "chance": 0.80, "min_count": 2, "max_count": 5},
			{"item_id": "engine_parts", "chance": 0.55, "min_count": 1, "max_count": 2},
			{"item_id": "medkit", "chance": 0.65, "min_count": 1, "max_count": 2},
		],
	},
	"sewer_boat_parts": {
		"id": "sewer_boat_parts",
		"min_drops": 4,
		"entries": [
			{"item_id": "propeller", "chance": 1.0, "min_count": 1, "max_count": 2},
			{"item_id": "water_pump", "chance": 1.0, "min_count": 1, "max_count": 2},
			{"item_id": "glass", "chance": 1.0, "min_count": 2, "max_count": 5},
			{"item_id": "rubber_hose", "chance": 1.0, "min_count": 2, "max_count": 4},
			{"item_id": "fiberglass", "chance": 0.85, "min_count": 1, "max_count": 3},
			{"item_id": "spore_sample", "chance": 0.70, "min_count": 1, "max_count": 2},
		],
	},
	"lab_sector_a_crate": {
		"id": "lab_sector_a_crate",
		"min_drops": 4,
		"entries": [
			{"item_id": "lab_card_a", "chance": 1.0, "min_count": 2, "max_count": 4},
			{"item_id": "spore_sample", "chance": 0.90, "min_count": 2, "max_count": 4},
			{"item_id": "carbon_fiber", "chance": 0.80, "min_count": 1, "max_count": 3},
			{"item_id": "titanium_bar", "chance": 0.65, "min_count": 1, "max_count": 2},
			{"item_id": "medkit", "chance": 0.85, "min_count": 2, "max_count": 4},
		],
	},
	"lab_boss_chest": {
		"id": "lab_boss_chest",
		"min_drops": 5,
		"entries": [
			{"item_id": "lab_card_a", "chance": 1.0, "min_count": 4, "max_count": 6},
			{"item_id": "lab_card_a_hard", "chance": 0.75, "min_count": 1, "max_count": 2},
			{"item_id": "titanium_bar", "chance": 1.0, "min_count": 2, "max_count": 4},
			{"item_id": "carbon_fiber", "chance": 1.0, "min_count": 2, "max_count": 4},
			{"item_id": "ak47", "chance": 0.80, "min_count": 1, "max_count": 1},
			{"item_id": "medkit", "chance": 0.95, "min_count": 3, "max_count": 5},
		],
	},
	"zombie_necrotic_hybrid": {
		"id": "zombie_necrotic_hybrid",
		"min_drops": 3,
		"entries": [
			{"item_id": "lab_card_a", "chance": 1.0, "min_count": 5, "max_count": 7},
			{"item_id": "spore_sample", "chance": 1.0, "min_count": 3, "max_count": 5},
			{"item_id": "titanium_bar", "chance": 0.85, "min_count": 1, "max_count": 3},
			{"item_id": "carbon_fiber", "chance": 0.90, "min_count": 2, "max_count": 3},
		],
	},
	"zombie_carrion_mk7": {
		"id": "zombie_carrion_mk7",
		"min_drops": 4,
		"entries": [
			{"item_id": "lab_card_a", "chance": 1.0, "min_count": 6, "max_count": 8},
			{"item_id": "lab_card_a_hard", "chance": 1.0, "min_count": 2, "max_count": 3},
			{"item_id": "titanium_bar", "chance": 1.0, "min_count": 2, "max_count": 4},
			{"item_id": "carbon_fiber", "chance": 1.0, "min_count": 2, "max_count": 4},
		],
	},
	"watchtower_crate": {
		"id": "watchtower_crate",
		"min_drops": 3,
		"entries": [
			{"item_id": "engine_parts", "chance": 0.85, "min_count": 1, "max_count": 3},
			{"item_id": "medkit", "chance": 0.85, "min_count": 1, "max_count": 3},
			{"item_id": "glock", "chance": 0.65, "min_count": 1, "max_count": 1},
			{"item_id": "rubber_parts", "chance": 0.80, "min_count": 2, "max_count": 4},
		],
	},
}

const NEW_LOCATIONS_SNIPPET := {
	"port": {
		"id": "port",
		"name": "Порт",
		"kind": "port",
		"biome": "stone",
		"danger": 2,
		"preview_sprite": "Image_Port",
		"global_map_pos": [14.2, 0.0, 19.6],
		"desc": "Порт «Генезис»: станция доставки, кран затонувших ящиков, причал катера, канализация и Лаборатория.",
	},
	"sewers": {
		"id": "sewers",
		"name": "Канализация порта",
		"kind": "sewers",
		"biome": "underground",
		"danger": 3,
		"preview_sprite": "Image_Port",
		"subzone_of": "port",
		"desc": "Затопленные туннели под портом. Берсерки, аварийные лестницы с риском обвала и гарантированные детали катера.",
	},
	"genesis_lab": {
		"id": "genesis_lab",
		"name": "Лаборатория «Генезис»",
		"kind": "genesis_lab",
		"biome": "underground",
		"danger": 4,
		"preview_sprite": "Image_Genesis_Reputation_Lab",
		"subzone_of": "port",
		"desc": "Секторы A1 и A2. Биореактор, терминал перков/угроз, Карты ранга A, Некро-Гибрид и Каррион Mk VII.",
	},
	"watchtower_north": {
		"id": "watchtower_north",
		"name": "Северная сторожевая вышка",
		"kind": "watchtower",
		"biome": "pine",
		"danger": 3,
		"preview_sprite": "Image_Watchtower",
		"global_map_pos": [-11.5, 0.0, -14.8],
		"desc": "Установите генератор на площадку, чтобы рассеять туман и открыть Дубовые рощи и Зимние локации.",
	},
	"watchtower_east": {
		"id": "watchtower_east",
		"name": "Восточная сторожевая вышка",
		"kind": "watchtower",
		"biome": "stone",
		"danger": 3,
		"preview_sprite": "Image_Signal_Tower",
		"global_map_pos": [15.8, 0.0, -4.5],
		"desc": "Установите генератор на площадку, чтобы рассеять туман и открыть Блэкпорт ПУ и Болота.",
	},
	"oak_woods": {
		"id": "oak_woods",
		"name": "Дубовая роща",
		"kind": "resource",
		"biome": "oak",
		"danger": 3,
		"preview_sprite": "Image_Oaks_Forest",
		"requires_watchtower": "north",
		"global_map_pos": [10.86, 0.0, 23.88],
		"desc": "Северная дубовая роща, открываемая после запуска Северной вышки.",
	},
	"winter_pine_forest": {
		"id": "winter_pine_forest",
		"name": "Заснеженный лес",
		"kind": "resource",
		"biome": "winter",
		"danger": 3,
		"preview_sprite": "Image_Forest_Winter",
		"requires_watchtower": "north",
		"global_map_pos": [-14.0, 0.0, -24.5],
		"desc": "Холодные залежи медной руды на севере. Требуется тёплая экипировка.",
	},
	"swamp_mire": {
		"id": "swamp_mire",
		"name": "Гнилые болота",
		"kind": "resource",
		"biome": "swamp",
		"danger": 4,
		"preview_sprite": "Image_Swamp",
		"requires_watchtower": "east",
		"global_map_pos": [24.0, 0.0, -8.5],
		"desc": "Восточные болота с залежами торфа, ясеня и свинца. Открываются Восточной вышкой.",
	},
}

static var _scratch_scenes_cache: Dictionary = {}
static var _configs_registered: bool = false

static var state: Dictionary = {
	"port_rep_level": 1,
	"port_rep_xp": 0,
	"port_sunken_keys_claimed_levels": [],
	"port_deliveries_completed": 0,
	"port_packed_crates": [],
	"port_last_delivery_log": "",
	"motorboat_built": false,
	"motorboat_parts": {"propeller": 0, "water_pump": 0, "glass": 0, "rubber_hose": 0, "fiberglass": 0, "engine_parts": 0},
	"sewer_upper_risk_active": false,
	"sewer_ladders_collapsed": {},
	"lab_bioreactor_charge": 0,
	"lab_selected_perk": "",
	"lab_selected_threat": "",
	"lab_active_sector": "lobby",
	"lab_a1_powered": false,
	"lab_a2_powered": false,
	"lab_bosses_killed": {},
	"watchtower_north_powered": false,
	"watchtower_east_powered": false,
	"fog_cleared_regions": {},
	"unlocked_locations": {},
}

var location_id: String = "port"
var nav_grid: NavGrid = null
var fog: BunkerFogOfWar = null
var spawn_pos: Vector3 = Vector3.ZERO
var assembled_mesh_count: int = 0
var missing_mesh_count: int = 0

var _player: PlayerController = null
var _vfx: VfxPool = null
var _spec: Dictionary = {}
var _exit_half_x: float = 28.0
var _exit_half_z: float = 28.0
var _is_underground: bool = false
var _exiting_to_map: bool = false
var _fog_timer: float = 0.0
var _door_groups: Dictionary = {}
var _spawned_enemies: Array[EnemyController] = []
var _spawned_chests: Array[LootContainer] = []
var _horde_spawns: Array[Vector3] = []
var _horde_enemies: Array[EnemyController] = []
var _installed_gen_visual: Node3D = null


static func reset_state() -> void:
	state = {
		"port_rep_level": 1,
		"port_rep_xp": 0,
		"port_sunken_keys_claimed_levels": [],
		"port_deliveries_completed": 0,
		"port_packed_crates": [],
		"port_last_delivery_log": "",
		"motorboat_built": false,
		"motorboat_parts": {"propeller": 0, "water_pump": 0, "glass": 0, "rubber_hose": 0, "fiberglass": 0, "engine_parts": 0},
		"sewer_upper_risk_active": false,
		"sewer_ladders_collapsed": {},
		"lab_bioreactor_charge": 0,
		"lab_selected_perk": "",
		"lab_selected_threat": "",
		"lab_active_sector": "lobby",
		"lab_a1_powered": false,
		"lab_a2_powered": false,
		"lab_bosses_killed": {},
		"watchtower_north_powered": false,
		"watchtower_east_powered": false,
		"fog_cleared_regions": {},
		"unlocked_locations": {},
	}
	if WorldState != null:
		for zid in ENDGAME_ZONE_IDS:
			WorldState.clear_zone_persistence(zid)


static func serialize_state() -> Dictionary:
	return state.duplicate(true)


static func deserialize_state(d: Dictionary) -> void:
	reset_state()
	for k in state.keys():
		if d.has(k):
			var v: Variant = d[k]
			state[k] = v.duplicate(true) if (v is Dictionary or v is Array) else v
	if bool(state.get("motorboat_built", false)) and WorldState != null and WorldState.endgame_vehicles != null:
		WorldState.endgame_vehicles.boat_built = true
		WorldState.endgame_vehicles.boat_fuel = maxf(WorldState.endgame_vehicles.boat_fuel, 60.0)


static func register_endgame_configs() -> void:
	if _configs_registered:
		return
	_configs_registered = true
	for k in NEW_ITEMS_SNIPPET.keys():
		if not ConfigDB.items.has(k):
			ConfigDB.items[k] = (NEW_ITEMS_SNIPPET[k] as Dictionary).duplicate(true)
	for k in NEW_ENEMIES_SNIPPET.keys():
		if not ConfigDB.enemies.has(k):
			ConfigDB.enemies[k] = (NEW_ENEMIES_SNIPPET[k] as Dictionary).duplicate(true)
	for k in NEW_LOOT_SNIPPET.keys():
		if not ConfigDB.loot_tables.has(k):
			ConfigDB.loot_tables[k] = (NEW_LOOT_SNIPPET[k] as Dictionary).duplicate(true)
	for k in NEW_LOCATIONS_SNIPPET.keys():
		if not ConfigDB.locations.has(k):
			ConfigDB.locations[k] = (NEW_LOCATIONS_SNIPPET[k] as Dictionary).duplicate(true)


static func load_scene_spec(loc_id: String) -> Dictionary:
	var pack_spec := AssetRegistry.get_scene_spec(loc_id)
	if not pack_spec.is_empty():
		return pack_spec
	if _scratch_scenes_cache.is_empty():
		var candidates := [
			ProjectSettings.globalize_path("res://../scratch/endgame_scenes_compiled.json"),
			"/Users/nik/Desktop/AI-Projects/ldoe/scratch/endgame_scenes_compiled.json",
		]
		for p in candidates:
			if FileAccess.file_exists(p):
				var parsed: Variant = JSON.parse_string(FileAccess.get_file_as_string(p))
				if parsed is Dictionary:
					_scratch_scenes_cache = parsed as Dictionary
					break
	var found: Variant = _scratch_scenes_cache.get(loc_id, {})
	return found as Dictionary if found is Dictionary else {}


static func has_compiled_scene(loc_id: String) -> bool:
	if not (loc_id in ENDGAME_ZONE_IDS):
		return false
	return not load_scene_spec(loc_id).is_empty()


static func is_underground_zone(loc_id: String) -> bool:
	return loc_id in ["sewers", "genesis_lab"]


static func is_region_unlocked(region_id: String) -> bool:
	var cleared: Dictionary = state.get("fog_cleared_regions", {}) as Dictionary
	return bool(cleared.get(region_id, false))


static func is_location_unlocked(loc_id: String) -> bool:
	var loc_def := ConfigDB.get_location(loc_id)
	var req := str(loc_def.get("requires_watchtower", ""))
	if req.is_empty():
		return true
	var unlocked: Dictionary = state.get("unlocked_locations", {}) as Dictionary
	return bool(unlocked.get(loc_id, false)) or is_region_unlocked(req)


func build(loc_id: String, player: PlayerController, vfx: VfxPool, p_nav: NavGrid) -> Vector3:
	register_endgame_configs()
	location_id = loc_id
	_player = player
	_vfx = vfx
	nav_grid = p_nav
	_exiting_to_map = false
	_door_groups.clear()
	_spawned_enemies.clear()
	_spawned_chests.clear()
	_horde_spawns.clear()
	_horde_enemies.clear()
	assembled_mesh_count = 0
	missing_mesh_count = 0
	name = "EndgameZone_" + loc_id

	_spec = load_scene_spec(loc_id)
	if _spec.is_empty():
		nav_grid.setup(Vector2(-28.0, -28.0), Vector2(28.0, 28.0), 0.5)
		add_child(BunkerZone._make_wasteland_ground(60.0))
		spawn_pos = Vector3(0.0, 0.0, 12.0)
		return spawn_pos

	_is_underground = bool(_spec.get("is_underground", is_underground_zone(loc_id)))
	var assembled := _assemble_from_spec(_spec)

	var b: Dictionary = _spec.get("bounds", {"min_x": -28.0, "min_z": -28.0, "max_x": 28.0, "max_z": 28.0}) as Dictionary
	var min_x := float(b.get("min_x", -28.0))
	var max_x := float(b.get("max_x", 28.0))
	var min_z := float(b.get("min_z", -28.0))
	var max_z := float(b.get("max_z", 28.0))
	nav_grid.setup(Vector2(min_x - 4.0, min_z - 4.0), Vector2(max_x + 4.0, max_z + 4.0), 0.5)

	var eb: Array = _spec.get("exit_border", [28.0, 28.0]) as Array
	_exit_half_x = float(eb[0]) if eb.size() >= 1 else 28.0
	_exit_half_z = float(eb[1]) if eb.size() >= 2 else _exit_half_x

	if not _is_underground:
		var ground_sz := maxf(maxf(_exit_half_x, _exit_half_z) * 2.0 + 28.0, 68.0)
		var ground := BunkerZone._make_wasteland_ground(ground_sz)
		ground.position.y = float(_spec.get("ground_y", -0.08))
		add_child(ground)
		call_deferred("_apply_border_shader")

	for c_v in (assembled.get("valid_colliders", _spec.get("colliders", [])) as Array):
		if not (c_v is Dictionary):
			continue
		var cd := c_v as Dictionary
		var pa: Array = cd.get("pos", [0.0, 1.0, 0.0]) as Array
		var sa: Array = cd.get("size", [1.0, 2.0, 1.0]) as Array
		var qa: Array = cd.get("quat", [0.0, 0.0, 0.0, 1.0]) as Array
		nav_grid.stamp_box(
			Vector3(float(pa[0]), float(pa[1]), float(pa[2])),
			Vector3(float(sa[0]), float(sa[1]), float(sa[2])),
			Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized(),
			true
		)

	var sp_a: Array = _spec.get("spawn", [0.0, 0.0, 0.0]) as Array
	spawn_pos = Vector3(float(sp_a[0]), 0.0, float(sp_a[2])) if sp_a.size() >= 3 else Vector3.ZERO
	if loc_id == "genesis_lab":
		# Step slightly clear of the lobby floor crack decal onto clean intact Sector A metal grating!
		spawn_pos = Vector3(4.8, 0.0, -13.6)

	_setup_doors(assembled.get("doors", []) as Array)

	var room_nodes: Dictionary = assembled.get("rooms", {}) as Dictionary
	if not room_nodes.is_empty():
		fog = BunkerFogOfWar.new()
		add_child(fog)
		fog.setup(room_nodes, _spec.get("rooms", {}) as Dictionary)
		fog.reveal_near(spawn_pos, 8.5, nav_grid)

	_setup_chopper_parking()
	_setup_terminals()
	_setup_npcs()
	_setup_chests()
	_setup_enemies()
	_cache_horde_spawns()

	if location_id == "watchtower_north" and bool(state.get("watchtower_north_powered", false)):
		_mount_installed_generator_visual()
	elif location_id == "watchtower_east" and bool(state.get("watchtower_east_powered", false)):
		_mount_installed_generator_visual()

	if location_id == "genesis_lab":
		_apply_lab_modifiers_to_spawned_enemies()

	return spawn_pos


func _assemble_from_spec(spec: Dictionary) -> Dictionary:
	var static_root := Node3D.new()
	static_root.name = "StaticWorld"
	add_child(static_root)
	for ri_v in (spec.get("render_items", []) as Array):
		if ri_v is Dictionary:
			var d := ri_v as Dictionary
			var mk := str(d.get("mesh", ""))
			if mk.is_empty():
				continue
			if SceneAssembler.build_render_item(d, static_root, true) != null:
				assembled_mesh_count += 1
			else:
				missing_mesh_count += 1

	var doors_root := Node3D.new()
	doors_root.name = "Doors"
	add_child(doors_root)
	var door_nodes: Array[Dictionary] = []
	var doors_arr: Array = spec.get("doors", []) as Array
	for di in range(doors_arr.size()):
		var dd := doors_arr[di] as Dictionary
		var d_mi := SceneAssembler.build_render_item(dd, doors_root, true)
		if d_mi != null:
			d_mi.name = "Door_%d" % di
			assembled_mesh_count += 1
			door_nodes.append({"spec": dd, "node": d_mi})
		elif not str(dd.get("mesh", "")).is_empty():
			missing_mesh_count += 1

	var roofs_root := Node3D.new()
	roofs_root.name = "RoomRoofs"
	add_child(roofs_root)
	var room_nodes: Dictionary = {}
	var rooms_dict: Dictionary = spec.get("rooms", {}) as Dictionary
	for rname in rooms_dict.keys():
		var rn := Node3D.new()
		rn.name = str(rname)
		roofs_root.add_child(rn)
		for ri_v in (rooms_dict[rname] as Array):
			if ri_v is Dictionary:
				if SceneAssembler.build_render_item(ri_v as Dictionary, rn, false) != null:
					assembled_mesh_count += 1
				elif not str((ri_v as Dictionary).get("mesh", "")).is_empty():
					missing_mesh_count += 1
		room_nodes[rname] = rn

	# Collect visible mesh AABBs so meshless Unity boundary/trigger colliders never create invisible walls!
	var mesh_aabbs: Array[AABB] = []
	var mstack: Array[Node] = [static_root, doors_root, roofs_root]
	while not mstack.is_empty():
		var mn := mstack.pop_back() as Node
		if mn is MeshInstance3D:
			var mi := mn as MeshInstance3D
			if mi.visible and mi.mesh != null:
				var ma := mi.get_aabb()
				if ma.size.length() > 0.05 and not (ma.size.y < 0.15 and maxf(ma.size.x, ma.size.z) > 25.0):
					mesh_aabbs.append(mi.transform * ma)
		for ch in mn.get_children():
			mstack.append(ch)

	var col_body := StaticBody3D.new()
	col_body.name = "StaticColliders"
	col_body.collision_layer = 1
	col_body.collision_mask = 1
	add_child(col_body)
	var valid_colliders: Array[Dictionary] = []
	for c_v in (spec.get("colliders", []) as Array):
		if not (c_v is Dictionary):
			continue
		var cd := c_v as Dictionary
		var sa: Array = cd.get("size", [1.0, 2.0, 1.0]) as Array
		var pa: Array = cd.get("pos", [0.0, 1.0, 0.0]) as Array
		var qa: Array = cd.get("quat", [0.0, 0.0, 0.0, 1.0]) as Array
		var csize := Vector3(float(sa[0]), float(sa[1]), float(sa[2]))
		var cpos := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
		if not mesh_aabbs.is_empty() and cpos.y + csize.y * 0.5 >= 0.4 and cpos.y - csize.y * 0.5 <= 2.2:
			var caabb := AABB(cpos - csize * 0.5 - Vector3(0.45, 0.45, 0.45), csize + Vector3(0.9, 0.9, 0.9))
			var backed := false
			for ma in mesh_aabbs:
				if caabb.intersects(ma):
					backed = true
					break
			if not backed:
				continue
		valid_colliders.append(cd)
		var cs := CollisionShape3D.new()
		var bs := BoxShape3D.new()
		bs.size = csize
		cs.shape = bs
		var q := Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()
		cs.transform = Transform3D(Basis(q), cpos)
		col_body.add_child(cs)

	var lights_root := Node3D.new()
	lights_root.name = "SceneLights"
	add_child(lights_root)
	var light_budget := 0
	for l_v in (spec.get("lights", []) as Array):
		if not (l_v is Dictionary) or light_budget >= 96:
			continue
		var ld := l_v as Dictionary
		var lt := int(ld.get("type", 2))
		var pa: Array = ld.get("pos", [0.0, 2.5, 0.0]) as Array
		var ca: Array = ld.get("color", [1.0, 0.95, 0.85]) as Array
		if lt == 2:
			var pl := OmniLight3D.new()
			pl.position = Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
			pl.light_color = Color(float(ca[0]), float(ca[1]), float(ca[2]))
			pl.light_energy = clampf(float(ld.get("energy", 1.0)) * 0.85, 0.3, 2.4)
			pl.omni_range = clampf(float(ld.get("range", 8.0)), 4.0, 14.0)
			pl.shadow_enabled = false
			lights_root.add_child(pl)
			light_budget += 1
		elif lt == 0:
			var sl := SpotLight3D.new()
			sl.position = Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
			if ld.has("quat"):
				var qa: Array = ld.get("quat", [0.0, 0.0, 0.0, 1.0]) as Array
				sl.quaternion = Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()
			else:
				sl.rotation_degrees = Vector3(-90.0, 0.0, 0.0)
			sl.light_color = Color(float(ca[0]), float(ca[1]), float(ca[2]))
			sl.light_energy = clampf(float(ld.get("energy", 1.0)) * 0.85, 0.3, 2.4)
			sl.spot_range = clampf(float(ld.get("range", 10.0)), 4.0, 18.0)
			sl.spot_angle = clampf(float(ld.get("spot_angle", 50.0)) * 0.5, 14.0, 72.0)
			sl.shadow_enabled = false
			lights_root.add_child(sl)
			light_budget += 1

	return {
		"spec": spec,
		"doors": door_nodes,
		"rooms": room_nodes,
		"colliders": col_body,
		"valid_colliders": valid_colliders,
	}


func _apply_border_shader() -> void:
	RenderingServer.global_shader_parameter_set("ldoe_border_color", Color(0.082, 0.463, 0.133, 1.0))
	RenderingServer.global_shader_parameter_set("ldoe_border_offset", Vector2(_exit_half_x, _exit_half_z))
	RenderingServer.global_shader_parameter_set("ldoe_chunk_size", 3.5)


func _setup_doors(assembled_doors: Array) -> void:
	for entry_v in assembled_doors:
		if not (entry_v is Dictionary):
			continue
		var entry := entry_v as Dictionary
		var ds: Dictionary = entry.get("spec", {}) as Dictionary
		var leaf := entry.get("node", null) as MeshInstance3D
		if leaf == null:
			continue
		var gid := str(ds.get("group_id", ""))
		if gid.is_empty():
			continue
		if not _door_groups.has(gid):
			var rp: Array = ds.get("root_pos", ds.get("pos", [0.0, 0.0, 0.0])) as Array
			_door_groups[gid] = {
				"group_id": gid,
				"kind": str(ds.get("door_kind", "normal")),
				"swing_style": str(ds.get("swing_style", "hinge")),
				"root_pos": Vector3(float(rp[0]), float(rp[1]), float(rp[2])),
				"leaves": [],
				"colliders": [],
				"col_specs": [],
				"open": false,
				"interact": null,
			}
		var g: Dictionary = _door_groups[gid] as Dictionary
		(g["leaves"] as Array).append({
			"node": leaf,
			"closed_pos": leaf.position,
			"closed_rot_y": leaf.rotation.y,
			"name": str(ds.get("name", "")),
		})

	var door_body := StaticBody3D.new()
	door_body.name = "EndgameDoorColliders"
	door_body.collision_layer = 2
	door_body.collision_mask = 0
	add_child(door_body)

	for dc_v in (_spec.get("door_colliders", []) as Array):
		if not (dc_v is Dictionary):
			continue
		var dc := dc_v as Dictionary
		var pa: Array = dc.get("pos", [0.0, 1.1, 0.0]) as Array
		var sa: Array = dc.get("size", [1.3, 2.2, 0.26]) as Array
		var qa: Array = dc.get("quat", [0.0, 0.0, 0.0, 1.0]) as Array
		var dpos := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
		var dsz := Vector3(float(sa[0]), float(sa[1]), float(sa[2]))
		var dq := Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()

		var cs := CollisionShape3D.new()
		var bs := BoxShape3D.new()
		bs.size = dsz
		cs.shape = bs
		cs.transform = Transform3D(Basis(dq), dpos)
		door_body.add_child(cs)

		var target_gid := str(dc.get("group_id", ""))
		if not target_gid.is_empty() and _door_groups.has(target_gid):
			var g: Dictionary = _door_groups[target_gid] as Dictionary
			(g["colliders"] as Array).append(cs)
			(g["col_specs"] as Array).append({"pos": dpos, "size": dsz, "quat": dq})
			if nav_grid != null:
				nav_grid.stamp_box(dpos, dsz, dq, true)

	for gid in _door_groups.keys():
		var g: Dictionary = _door_groups[gid] as Dictionary
		var kind := str(g["kind"])
		var rp: Vector3 = g["root_pos"] as Vector3
		var ic := InteractableComp.new()
		ic.interact_id = "%s_door_%s" % [location_id, str(gid)]
		ic.interact_kind = "door"
		if kind == "bioreactor_a1":
			ic.display_name = "Шлюз Сектора A1 (требуется питание биореактора)"
		elif kind == "bioreactor_a2":
			ic.display_name = "Шлюз Сектора A2 (требуется 80% биореактора)"
		else:
			ic.display_name = "Открыть дверь"
		ic.radius = 2.4
		ic.ring_radius = 0.9
		ic.position = Vector3(rp.x, 0.0, rp.z)
		ic.add_to_group("interactables")
		add_child(ic)
		g["interact"] = ic
		var gid_s := str(gid)
		ic.interacted.connect(func(actor: Node3D) -> void: try_open_door(gid_s, actor))


func try_open_door(group_id: String, _actor: Node3D = null) -> bool:
	if not _door_groups.has(group_id):
		return false
	var g: Dictionary = _door_groups[group_id] as Dictionary
	if bool(g["open"]):
		return true
	var kind := str(g["kind"])
	if kind == "bioreactor_a1" and not bool(state.get("lab_a1_powered", false)):
		EventBus.toast_requested.emit("Заправьте Биореактор (≥40%) и выберите перк/угрозу на Терминале!")
		AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -4.0)
		return false
	if kind == "bioreactor_a2" and not bool(state.get("lab_a2_powered", false)):
		EventBus.toast_requested.emit("Для Сектора A2 требуется ≥80% заряда Биореактора!")
		AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -4.0)
		return false

	g["open"] = true
	var ic := g.get("interact", null) as InteractableComp
	if ic != null:
		ic.enabled = false
	for cs_v in (g["colliders"] as Array):
		(cs_v as CollisionShape3D).disabled = true
	if nav_grid != null:
		for cspec_v in (g["col_specs"] as Array):
			var cspec := cspec_v as Dictionary
			nav_grid.stamp_box(
				cspec["pos"] as Vector3,
				(cspec["size"] as Vector3) + Vector3(0.45, 0.0, 0.45),
				cspec["quat"] as Quaternion,
				false
			)

	var style := str(g.get("swing_style", "hinge"))
	var leaves: Array = g["leaves"] as Array
	var mid := Vector3.ZERO
	if leaves.size() >= 2:
		for lv in leaves:
			mid += (lv as Dictionary)["closed_pos"] as Vector3
		mid /= float(leaves.size())
	for li in range(leaves.size()):
		var ld := leaves[li] as Dictionary
		var leaf := ld["node"] as MeshInstance3D
		if not is_instance_valid(leaf):
			continue
		var tw := leaf.create_tween()
		if style == "double_slide":
			var base_p := ld["closed_pos"] as Vector3
			var out_v := base_p - mid
			out_v.y = 0.0
			var slide_dir := (out_v.normalized() * 1.05) if out_v.length_squared() > 0.001 else (leaf.global_transform.basis.x.normalized() * (1.05 if li == 0 else -1.05))
			tw.tween_property(leaf, "position", base_p + slide_dir, 0.38).set_trans(Tween.TRANS_SINE)
		else:
			var target_rot := float(ld["closed_rot_y"]) + deg_to_rad(95.0)
			tw.tween_property(leaf, "rotation:y", target_rot, 0.36).set_trans(Tween.TRANS_SINE)

	AudioHub.play_sfx("audio_sounds_laboratory gate" if location_id == "genesis_lab" else "sounds_loot_stone_wood_open", -3.0)
	if fog != null:
		fog.reveal_near(g["root_pos"] as Vector3, 9.0, nav_grid)
	return true


func _setup_chopper_parking() -> void:
	if _is_underground:
		return
	if not WorldState.chopper_built and WorldState.travel_mode != "ride":
		return
	var cp: Array = _spec.get("chopper_pos", []) as Array
	if cp.size() < 3:
		return
	var bike_pos := Vector3(float(cp[0]), 0.0, float(cp[2]))
	var bike_yaw := float(cp[3]) if cp.size() >= 4 else 20.0
	var ch := ChopperController.new()
	ch.name = "ParkedChopper"
	add_child(ch)
	ch.global_position = bike_pos
	ch.rotation_degrees.y = bike_yaw
	ch.exit_border_m = maxf(_exit_half_x, _exit_half_z)
	ch.setup(_vfx, WorldState.chopper_trunk, int(WorldState.chopper_trunk.get("capacity", 4)))
	ch.assembly_requested.connect(func(_c: ChopperController) -> void: request_chopper.emit())
	ch.request_exit_to_map_mounted.connect(func() -> void:
		if not _exiting_to_map:
			_exiting_to_map = true
			WorldState.arrived_by_chopper = true
			request_exit_to_map.emit()
	)


func _setup_terminals() -> void:
	for tm_v in (_spec.get("terminals", []) as Array):
		if not (tm_v is Dictionary):
			continue
		var tm := tm_v as Dictionary
		var pa: Array = tm.get("pos", [0.0, 0.0, 0.0]) as Array
		var tpos := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
		var ic := InteractableComp.new()
		ic.interact_id = str(tm.get("id", "term"))
		ic.interact_kind = "terminal"
		ic.display_name = str(tm.get("name", "Терминал"))
		ic.radius = 2.8
		ic.ring_radius = 1.0
		ic.position = Vector3(tpos.x, 0.0, tpos.z)
		ic.add_to_group("interactables")
		add_child(ic)

		var tkind := str(tm.get("kind", ""))
		var wing_id := str(tm.get("wing", "upper"))
		match tkind:
			"port_delivery":
				ic.interacted.connect(func(_a: Node3D) -> void: request_port_delivery.emit())
			"port_crane":
				ic.interacted.connect(func(actor: Node3D) -> void: hoist_sunken_box(actor))
			"port_sewers_entry":
				ic.interacted.connect(func(_a: Node3D) -> void: request_enter_subzone.emit("sewers"))
			"port_lab_entry":
				ic.interacted.connect(func(_a: Node3D) -> void: request_enter_subzone.emit("genesis_lab"))
			"port_dock_boat":
				ic.interacted.connect(func(actor: Node3D) -> void: interact_motorboat_dock(actor))
			"sewer_exit_to_port":
				ic.interacted.connect(func(_a: Node3D) -> void:
					state["sewer_upper_risk_active"] = false
					request_enter_subzone.emit("port")
				)
			"sewer_risk_ladder":
				ic.interacted.connect(func(actor: Node3D) -> void: climb_sewer_risk_ladder(wing_id, actor))
			"lab_exit_to_port":
				ic.interacted.connect(func(_a: Node3D) -> void: request_enter_subzone.emit("port"))
			"lab_terminal":
				ic.interacted.connect(func(_a: Node3D) -> void: request_lab_terminal.emit())
			"watchtower_generator":
				ic.interacted.connect(func(actor: Node3D) -> void: try_install_generator(actor))


func _setup_npcs() -> void:
	for npc_v in (_spec.get("npcs", []) as Array):
		if not (npc_v is Dictionary):
			continue
		var nd := npc_v as Dictionary
		var pa: Array = nd.get("pos", [0.0, 0.0, 0.0]) as Array
		var npos := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
		var nyaw := float(nd.get("yaw", 0.0))
		var rig := RigBuilder.build_rig(str(nd.get("rig", "trader_npc")), true)
		if not rig.is_empty():
			var nr := rig["root"] as Node3D
			nr.position = npos
			nr.rotation_degrees.y = nyaw
			add_child(nr)
		var ic := InteractableComp.new()
		ic.interact_id = str(nd.get("id", "npc"))
		ic.interact_kind = "npc"
		ic.display_name = str(nd.get("name", "Диспетчер"))
		ic.radius = 2.6
		ic.ring_radius = 0.9
		ic.position = Vector3(npos.x, 0.0, npos.z)
		ic.add_to_group("interactables")
		add_child(ic)
		if str(nd.get("kind", "")) == "port_delivery":
			ic.interacted.connect(func(_a: Node3D) -> void: request_port_delivery.emit())


func _setup_chests() -> void:
	var persist_fl := 0 if WorldState.ZONE_CYCLE_SEC.has(location_id) else -1
	for ch_v in (_spec.get("chests", []) as Array):
		if not (ch_v is Dictionary):
			continue
		var cd := ch_v as Dictionary
		var pa: Array = cd.get("pos", [0.0, 0.0, 0.0]) as Array
		var cpos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		var tbl := _resolve_loot_table(str(cd.get("loot_table", "yellow_crate")), str(cd.get("fallback_loot_table", "yellow_crate")))
		var lc := LootContainer.new()
		lc.setup(
			str(cd.get("id", "chest")),
			str(cd.get("name", "Ящик")),
			str(cd.get("prefab", "crate")),
			tbl,
			persist_fl,
			1.05,
			0.9,
			location_id if persist_fl >= 0 else ""
		)
		var guar: Array = cd.get("guaranteed_items", []) as Array
		if not lc.searched:
			for gi_v in guar:
				var gid := str(gi_v)
				if not gid.is_empty() and ConfigDB.items.has(gid) and not _chest_has_item(lc, gid):
					lc.items.append({"item_id": gid, "count": 1, "durability": int(ConfigDB.get_item(gid).get("durability", 0))})
		lc.position = cpos
		add_child(lc)
		_spawned_chests.append(lc)


func _chest_has_item(lc: LootContainer, item_id: String) -> bool:
	for s in lc.items:
		if str(s.get("item_id", "")) == item_id:
			return true
	return false


func _setup_enemies() -> void:
	var spawns: Array = _spec.get("enemy_spawns", []) as Array
	var persist_fl := 0 if WorldState.ZONE_CYCLE_SEC.has(location_id) else -1
	for ei in range(spawns.size()):
		if not (spawns[ei] is Dictionary):
			continue
		var ed := spawns[ei] as Dictionary
		var euid := "%s_z_%d" % [location_id, ei]
		if persist_fl >= 0 and WorldState.is_zone_enemy_killed(location_id, persist_fl, euid):
			continue
		var pa: Array = ed.get("pos", [0.0, 0.0, 0.0]) as Array
		var epos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		var etype := _resolve_enemy_type(str(ed.get("type", "roaming_zombie")), str(ed.get("fallback", "roaming_zombie")))
		var en := EnemyController.new()
		en.persist_zone = location_id if persist_fl >= 0 else ""
		en.setup(etype, euid, persist_fl, _player, nav_grid, _vfx, false)
		en.position = epos
		en.rotation_degrees.y = float(ed.get("yaw", 0.0))
		en.set_meta("sector", str(ed.get("sector", "")))
		en.set_meta("is_endgame_boss", bool(ed.get("is_boss", false)))
		add_child(en)
		_spawned_enemies.append(en)
		if bool(ed.get("is_boss", false)) and en.health != null:
			var boss_id := etype
			en.health.died.connect(func(_killer: Node) -> void: _on_lab_boss_died(boss_id))


func _cache_horde_spawns() -> void:
	for ap_v in (_spec.get("arena_spawns", []) as Array):
		if ap_v is Array and (ap_v as Array).size() >= 3:
			var a := ap_v as Array
			_horde_spawns.append(Vector3(float(a[0]), 0.0, float(a[2])))


# ==============================================================================
# PORT: DELIVERY STATION, REPUTATION LV.1-50, SUNKEN CRANE & MOTORBOAT DOCK
# ==============================================================================

static func pack_delivery_crate(crate_id: String, inv: InventoryComp) -> Dictionary:
	register_endgame_configs()
	if not DELIVERY_CRATES.has(crate_id) or inv == null:
		return {"ok": false, "reason": "Неверный тип ящика"}
	var cfg: Dictionary = DELIVERY_CRATES[crate_id] as Dictionary
	var cost: Dictionary = cfg.get("cost", {}) as Dictionary
	for req_id in cost.keys():
		var need := int(cost[req_id])
		if inv.count_item(str(req_id)) < need:
			var rname := str(ConfigDB.get_item(str(req_id)).get("name", str(req_id)))
			return {"ok": false, "reason": "Не хватает ресурса: %s (%d/%d)" % [rname, inv.count_item(str(req_id)), need]}
	for req_id in cost.keys():
		inv.remove_item(str(req_id), int(cost[req_id]))
	var packed: Array = state.get("port_packed_crates", []) as Array
	packed.append(crate_id)
	state["port_packed_crates"] = packed
	AudioHub.play_sfx("audio_sounds_builder_landing", -4.0)
	EventBus.toast_requested.emit("Ящик «%s» упакован для доставки (%d на погрузке)." % [str(cfg["name"]), packed.size()])
	return {"ok": true, "crate_id": crate_id, "packed_count": packed.size()}


static func dispatch_delivery(route_id: String, inv: InventoryComp, insured: bool = false, deterministic_event_idx: int = -1) -> Dictionary:
	register_endgame_configs()
	var packed: Array = state.get("port_packed_crates", []) as Array
	if packed.is_empty():
		return {"ok": false, "reason": "Сначала упакуйте хотя бы 1 ящик!"}
	if not DELIVERY_ROUTES.has(route_id):
		return {"ok": false, "reason": "Неизвестный маршрут доставки"}

	var route: Dictionary = DELIVERY_ROUTES[route_id] as Dictionary
	var base_rep := 0
	var base_coins := 0
	for cid_v in packed:
		var ccfg: Dictionary = DELIVERY_CRATES.get(str(cid_v), {}) as Dictionary
		base_rep += int(ccfg.get("rep_xp", 50))
		base_coins += int(ccfg.get("coins", 5))

	var ev_idx := deterministic_event_idx
	if ev_idx < 0 or ev_idx >= DELIVERY_EVENTS.size():
		var roll := randi() % 100
		if roll < int(route["risk_pct"]):
			ev_idx = 2 + (randi() % 2)
		else:
			ev_idx = randi() % 2
	var ev: Dictionary = DELIVERY_EVENTS[ev_idx] as Dictionary

	var rep_gain := int(round(float(base_rep) * float(route["rep_mult"]))) + int(ev.get("rep_bonus", 0))
	if not bool(ev.get("positive", true)) and not insured:
		rep_gain = maxi(20, int(round(float(rep_gain) * (1.0 - float(ev.get("loss_pct", 0.25))))))

	var prev_lvl := int(state.get("port_rep_level", 1))
	var cur_xp := int(state.get("port_rep_xp", 0)) + rep_gain
	var cur_lvl := prev_lvl
	while cur_lvl < MAX_PORT_REP_LEVEL and cur_xp >= PORT_REP_XP_PER_LEVEL:
		cur_xp -= PORT_REP_XP_PER_LEVEL
		cur_lvl += 1
	if cur_lvl >= MAX_PORT_REP_LEVEL:
		cur_lvl = MAX_PORT_REP_LEVEL
		cur_xp = 0

	state["port_rep_level"] = cur_lvl
	state["port_rep_xp"] = cur_xp
	state["port_deliveries_completed"] = int(state.get("port_deliveries_completed", 0)) + 1
	state["port_packed_crates"] = []
	WorldState.coins += base_coins

	var bonus_keys := 0
	if route_id == "genesis_barge" and bool(ev.get("positive", false)) and inv != null:
		inv.add_item("sunken_crane_key", 1)
		bonus_keys = 1

	var log_txt := "Маршрут «%s» | Событие: %s | +%d реп. (Ур. %d -> %d) | +%d монет" % [
		str(route["name"]), str(ev["title"]), rep_gain, prev_lvl, cur_lvl, base_coins
	]
	state["port_last_delivery_log"] = log_txt
	WorldState.notify_progression_event("port_delivery", route_id, 1)
	AudioHub.play_sfx("audio_sounds_interface_cargo_delivered", -3.0)
	if cur_lvl > prev_lvl:
		AudioHub.play_sfx("sounds_character_level_up", -3.0)
	EventBus.toast_requested.emit(log_txt)
	return {
		"ok": true,
		"route": route_id,
		"event": ev,
		"rep_gained": rep_gain,
		"prev_level": prev_lvl,
		"new_level": cur_lvl,
		"coins_gained": base_coins,
		"bonus_keys": bonus_keys,
		"claimable_sunken_keys": get_claimable_sunken_keys_count(),
	}


static func get_claimable_sunken_keys_count() -> int:
	var lvl := int(state.get("port_rep_level", 1))
	var claimed: Array = state.get("port_sunken_keys_claimed_levels", []) as Array
	var cnt := 0
	for m in SUNKEN_KEY_MILESTONES:
		if lvl >= m and not (m in claimed):
			cnt += 1
	return cnt


static func claim_sunken_keys(inv: InventoryComp) -> int:
	register_endgame_configs()
	if inv == null:
		return 0
	var lvl := int(state.get("port_rep_level", 1))
	var claimed: Array = state.get("port_sunken_keys_claimed_levels", []) as Array
	var given := 0
	for m in SUNKEN_KEY_MILESTONES:
		if lvl >= m and not (m in claimed):
			claimed.append(m)
			inv.add_item("sunken_crane_key", 1)
			given += 1
	state["port_sunken_keys_claimed_levels"] = claimed
	if given > 0:
		AudioHub.play_sfx("sounds_character_level_up", -3.0)
		EventBus.toast_requested.emit("Получено ключей от крана порта: +%d!" % given)
	return given


func hoist_sunken_box(actor: Node3D) -> Node3D:
	register_endgame_configs()
	if not (actor is PlayerController):
		return null
	var pc := actor as PlayerController
	if pc.inventory.count_item("sunken_crane_key") <= 0:
		EventBus.toast_requested.emit("Нужен Ключ от крана порта (получается за репутацию доставки)!")
		AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -4.0)
		return null

	pc.inventory.remove_item("sunken_crane_key", 1)
	AudioHub.play_sfx("audio_sounds_port_crane", -2.0)
	var drop_pos := Vector3(8.5, 0.0, -5.2)
	var pickup := DragBoxCarrier.spawn_world_pickup("infected_box", self, drop_pos, 0.0)
	if pickup != null:
		pickup.set_meta("sunken_box", true)
		pickup.set_meta("acid_bath_required", true)
		for ch in pickup.get_children():
			if ch is InteractableComp:
				(ch as InteractableComp).display_name = "Поднять: Затонувший ящик (для Кислотной ванны)"
	EventBus.toast_requested.emit("Кран поднял Затонувший ящик! Отнесите его к Кислотной ванне.")
	return pickup


func interact_motorboat_dock(actor: Node3D) -> Dictionary:
	register_endgame_configs()
	if not (actor is PlayerController):
		return {"ok": false}
	var pc := actor as PlayerController
	if bool(state.get("motorboat_built", false)):
		AudioHub.play_sfx("audio_sounds_port_boat", -2.0)
		EventBus.toast_requested.emit("Моторная лодка готова к отплытию на Мёртвый остров!")
		request_motorboat_voyage.emit("dead_island")
		return {"ok": true, "boarded": true}

	var installed := 0
	var parts: Dictionary = state.get("motorboat_parts", {}) as Dictionary
	for pid in MOTORBOAT_REQUIRED_PARTS.keys():
		var need := int(MOTORBOAT_REQUIRED_PARTS[pid])
		var have := int(parts.get(pid, 0))
		if have < need:
			var in_inv := pc.inventory.count_item(str(pid))
			var take := mini(need - have, in_inv)
			if take > 0:
				pc.inventory.remove_item(str(pid), take)
				parts[pid] = have + take
				installed += take
	state["motorboat_parts"] = parts

	var complete := true
	for pid in MOTORBOAT_REQUIRED_PARTS.keys():
		if int(parts.get(pid, 0)) < int(MOTORBOAT_REQUIRED_PARTS[pid]):
			complete = false
			break
	if complete:
		state["motorboat_built"] = true
		if WorldState != null and WorldState.endgame_vehicles != null:
			WorldState.endgame_vehicles.boat_built = true
			WorldState.endgame_vehicles.boat_fuel = maxf(WorldState.endgame_vehicles.boat_fuel, 60.0)
			WorldState.endgame_vehicles.vehicle_changed.emit("boat")
		WorldState.notify_progression_event("assemble_vehicle", "motorboat", 1)
		AudioHub.play_sfx("audio_sounds_port_boat_incoming", -2.0)
		EventBus.toast_requested.emit("Моторная лодка собрана! Открыты Песчаный карьер и Мёртвый остров.")
		return {"ok": true, "built": true, "installed": installed}
	if installed > 0:
		AudioHub.play_sfx("audio_sounds_builder_landing", -3.0)
		EventBus.toast_requested.emit("Установлено деталей в моторную лодку: +%d." % installed)
	else:
		EventBus.toast_requested.emit("Нужны детали катера из Канализации порта (винт, насос, стекло, шланг).")
	return {"ok": installed > 0, "built": false, "installed": installed}


# ==============================================================================
# SEWERS: UPPER-FLOOR RISK LADDERS (PERMANENT LOSS WARNING) & BOAT PARTS
# ==============================================================================

func climb_sewer_risk_ladder(wing_id: String, actor: Node3D) -> Dictionary:
	register_endgame_configs()
	var collapsed: Dictionary = state.get("sewer_ladders_collapsed", {}) as Dictionary
	if bool(collapsed.get(wing_id, false)):
		EventBus.toast_requested.emit("Эта аварийная лестница уже обрушилась!")
		return {"ok": false, "collapsed": true}

	collapsed[wing_id] = true
	state["sewer_ladders_collapsed"] = collapsed
	state["sewer_upper_risk_active"] = true
	sewer_ladder_warning.emit(wing_id)
	AudioHub.play_sfx("audio_sounds_belltower_alarm", -4.0)
	EventBus.toast_requested.emit("ВНИМАНИЕ! Лестница обрушилась — при гибели на верхнем ярусе снаряжение будет ПОТЕРЯНО НАВСЕГДА!")

	var origin := actor.global_position if is_instance_valid(actor) else spawn_pos
	var ambush_types := ["toxic_spewer", "berserker"]
	var spawned_ambush: Array[EnemyController] = []
	for i in range(ambush_types.size()):
		var en := EnemyController.new()
		en.setup(ambush_types[i], "sewer_upper_%s_%d" % [wing_id, i], -1, _player, nav_grid, _vfx, false)
		en.position = origin + Vector3(2.2 if i == 0 else -2.2, 0.0, 1.5)
		add_child(en)
		en.alert_from_noise(origin)
		_spawned_enemies.append(en)
		spawned_ambush.append(en)

	var bonus_chest := LootContainer.new()
	bonus_chest.setup("sewer_upper_vault_" + wing_id, "Ящик верхнего яруса (детали катера)", "crate", "sewer_boat_parts", -1, 1.0)
	for gid in ["propeller", "water_pump", "glass", "rubber_hose"]:
		if not _chest_has_item(bonus_chest, gid):
			bonus_chest.items.append({"item_id": gid, "count": 1, "durability": 0})
	bonus_chest.position = origin + Vector3(0.0, 0.0, 2.0)
	add_child(bonus_chest)
	_spawned_chests.append(bonus_chest)

	return {
		"ok": true,
		"wing": wing_id,
		"permanent_loss_risk": true,
		"ambush_count": spawned_ambush.size(),
		"bonus_chest": bonus_chest,
	}


# ==============================================================================
# GENESIS LABORATORY: BIOREACTOR FUEL, PERK + THREAT MODIFIERS & SECTOR A1/A2
# ==============================================================================

static func fuel_bioreactor(inv: InventoryComp, item_id: String, count: int = 1) -> Dictionary:
	register_endgame_configs()
	if inv == null or not BIOREACTOR_FUEL_VALUES.has(item_id):
		return {"ok": false, "reason": "Этот предмет не подходит для биореактора"}
	var cur := int(state.get("lab_bioreactor_charge", 0))
	if cur >= 100:
		return {"ok": false, "reason": "Биореактор уже заряжен на 100%", "charge": 100}
	var avail := inv.count_item(item_id)
	var take := mini(maxi(1, count), avail)
	if take <= 0:
		return {"ok": false, "reason": "Нет топлива «%s» в инвентаре" % str(ConfigDB.get_item(item_id).get("name", item_id))}
	inv.remove_item(item_id, take)
	var gain := int(BIOREACTOR_FUEL_VALUES[item_id]) * take
	var next_charge := mini(100, cur + gain)
	state["lab_bioreactor_charge"] = next_charge
	state["lab_a1_powered"] = next_charge >= 40
	state["lab_a2_powered"] = next_charge >= 80
	AudioHub.play_sfx("audio_sounds_bioreactor_drop_fuel", -3.0)
	EventBus.toast_requested.emit("Биореактор заряжен: %d%% (A1: %s, A2: %s)" % [
		next_charge,
		"ВКЛ" if bool(state["lab_a1_powered"]) else "выкл",
		"ВКЛ" if bool(state["lab_a2_powered"]) else "выкл",
	])
	return {
		"ok": true,
		"charge": next_charge,
		"a1_powered": bool(state["lab_a1_powered"]),
		"a2_powered": bool(state["lab_a2_powered"]),
	}


func select_lab_modifiers(perk_id: String, threat_id: String) -> Dictionary:
	if not LAB_PERKS.has(perk_id) or not LAB_THREATS.has(threat_id):
		return {"ok": false, "reason": "Выберите 1 перк и 1 угрозу для забега"}
	state["lab_selected_perk"] = perk_id
	state["lab_selected_threat"] = threat_id
	_apply_lab_modifiers_to_spawned_enemies()
	var p_cfg: Dictionary = LAB_PERKS[perk_id] as Dictionary
	var t_cfg: Dictionary = LAB_THREATS[threat_id] as Dictionary
	if bool(p_cfg.get("unlock_all_doors", false)):
		for gid in _door_groups.keys():
			if str((_door_groups[gid] as Dictionary).get("kind", "")) == "normal":
				try_open_door(str(gid), _player)
	AudioHub.play_sfx("sounds_character_level_up", -4.0)
	EventBus.toast_requested.emit("Терминал Лаборатории: [%s] + угроза [%s]" % [str(p_cfg["name"]), str(t_cfg["name"])])
	return {"ok": true, "perk": perk_id, "threat": threat_id}


func enter_lab_sector(sector_id: String) -> Dictionary:
	if sector_id == "A1":
		if not bool(state.get("lab_a1_powered", false)):
			return {"ok": false, "reason": "Заправьте Биореактор минимум до 40% для Сектора A1!"}
		if str(state.get("lab_selected_perk", "")).is_empty() or str(state.get("lab_selected_threat", "")).is_empty():
			return {"ok": false, "reason": "Выберите 1 перк и 1 угрозу на Терминале Лаборатории!"}
		state["lab_active_sector"] = "A1"
		try_open_door("lab_sector_a1_gate", _player)
		return {"ok": true, "sector": "A1"}
	if sector_id == "A2":
		if not bool(state.get("lab_a2_powered", false)):
			return {"ok": false, "reason": "Заправьте Биореактор минимум до 80% для Сектора A2!"}
		if str(state.get("lab_selected_perk", "")).is_empty() or str(state.get("lab_selected_threat", "")).is_empty():
			return {"ok": false, "reason": "Выберите 1 перк и 1 угрозу на Терминале Лаборатории!"}
		state["lab_active_sector"] = "A2"
		try_open_door("lab_sector_a2_gate", _player)
		return {"ok": true, "sector": "A2"}
	return {"ok": false, "reason": "Неизвестный сектор"}


func _apply_lab_modifiers_to_spawned_enemies() -> void:
	var tid := str(state.get("lab_selected_threat", ""))
	if tid.is_empty() or not LAB_THREATS.has(tid):
		return
	var tcfg: Dictionary = LAB_THREATS[tid] as Dictionary
	var hp_mult := float(tcfg.get("enemy_hp_mult", 1.0))
	var boss_hp_mult := float(tcfg.get("boss_hp_mult", 1.0))
	var dmg_mult := float(tcfg.get("enemy_dmg_mult", 1.0))
	var boss_dmg_mult := float(tcfg.get("boss_dmg_mult", 1.0))
	var extra_armor := 15 if tid == "threat_thorns" else 0
	var explosive := bool(tcfg.get("explosive_death", false))
	for en in _spawned_enemies:
		if not is_instance_valid(en) or not en.is_alive_enemy() or en.health == null:
			continue
		if bool(en.get_meta("lab_mod_applied", false)):
			continue
		var is_boss := bool(en.get_meta("is_endgame_boss", false))
		var mult := hp_mult * (boss_hp_mult if is_boss else 1.0)
		if mult > 1.001:
			en.health.max_hp = int(round(float(en.health.max_hp) * mult))
			en.health.hp = en.health.max_hp
		var dmult := dmg_mult * (boss_dmg_mult if is_boss else 1.0)
		if dmult > 1.001 or extra_armor > 0:
			en.def = en.def.duplicate(true)
			if dmult > 1.001:
				en.def["damage"] = maxi(1, int(round(float(en.def.get("damage", 15)) * dmult)))
			if extra_armor > 0:
				en.def["armor"] = int(en.def.get("armor", 0)) + extra_armor
		if explosive:
			en.set_meta("explosive_death", true)
		en.set_meta("lab_mod_applied", true)


func _on_lab_boss_died(boss_id: String) -> void:
	var killed: Dictionary = state.get("lab_bosses_killed", {}) as Dictionary
	killed[boss_id] = true
	state["lab_bosses_killed"] = killed
	if is_instance_valid(_player):
		var cards := 2
		var pid := str(state.get("lab_selected_perk", ""))
		if LAB_PERKS.has(pid):
			cards += int((LAB_PERKS[pid] as Dictionary).get("bonus_cards", 0))
		_player.inventory.add_item("lab_card_a", cards)
		if boss_id == "carrion_mk7":
			_player.inventory.add_item("lab_card_a_hard", 1)
		WorldState.add_xp(350)
		EventBus.toast_requested.emit("Босс «%s» повержен! Получено Карт ранга A: +%d" % [str(ConfigDB.get_enemy(boss_id).get("name", boss_id)), cards])


# ==============================================================================
# WATCHTOWERS (NORTH & EAST): DRAGBOX GENERATOR INSTALLATION, FOG CLEAR & HORDE
# ==============================================================================

func try_install_generator(actor: Node3D) -> Dictionary:
	register_endgame_configs()
	var region := str(_spec.get("watchtower_region", "north" if location_id == "watchtower_north" else "east"))
	var state_key := "watchtower_north_powered" if region == "north" else "watchtower_east_powered"
	if bool(state.get(state_key, false)):
		EventBus.toast_requested.emit("Сторожевая вышка уже запитана и работает!")
		return {"ok": true, "already_powered": true, "region": region}

	if not (actor is PlayerController):
		return {"ok": false, "reason": "Неверный актёр"}
	var pc := actor as PlayerController

	var used_source := ""
	var carrier := pc.get_node_or_null("DragBoxCarrier") as DragBoxCarrier
	if carrier != null and carrier.carried_cargo_id == "generator":
		carrier._release_carried_state()
		carrier.cargo_changed.emit("")
		used_source = "dragbox"
	elif pc.inventory.count_item("generator") > 0:
		pc.inventory.remove_item("generator", 1)
		used_source = "inventory"
	else:
		EventBus.toast_requested.emit("Принесите Электрогенератор (в руках / на багажнике чоппера или в инвентаре)!")
		AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -4.0)
		return {"ok": false, "reason": "Требуется генератор"}

	state[state_key] = true
	var fog_cleared: Dictionary = state.get("fog_cleared_regions", {}) as Dictionary
	fog_cleared[region] = true
	state["fog_cleared_regions"] = fog_cleared

	var unlock_cfg: Dictionary = WATCHTOWER_UNLOCKS.get(region, WATCHTOWER_UNLOCKS["north"]) as Dictionary
	var unlocked_list: Array[String] = []
	var umap: Dictionary = state.get("unlocked_locations", {}) as Dictionary
	for lid_v in (unlock_cfg.get("locations", []) as Array):
		var lid := str(lid_v)
		umap[lid] = true
		unlocked_list.append(lid)
	state["unlocked_locations"] = umap

	_mount_installed_generator_visual()
	AudioHub.play_sfx("sounds_other_diesel_generator_start", -2.0)
	AudioHub.play_sfx("audio_sounds_belltower_alarm", -3.0)
	var horde_cnt := _spawn_watchtower_horde_wave()
	WorldState.notify_progression_event("deliver_cargo", "watchtower_generator", 1)
	watchtower_unlocked.emit(region, unlocked_list)
	EventBus.world_state_changed.emit()
	EventBus.toast_requested.emit("Вышка запитана! Туман рассеян — открыт %s! Осторожно: шум привлёк орду (%d зомби)!" % [
		str(unlock_cfg.get("region_name", region)), horde_cnt
	])
	return {
		"ok": true,
		"source": used_source,
		"region": region,
		"unlocked": unlocked_list,
		"horde_count": horde_cnt,
	}


func _mount_installed_generator_visual() -> void:
	if is_instance_valid(_installed_gen_visual):
		return
	_installed_gen_visual = DragBoxCarrier.build_cargo_visual("generator", true)
	_installed_gen_visual.name = "InstalledWatchtowerGenerator"
	_installed_gen_visual.position = Vector3(0.0, 0.0, 2.2)
	add_child(_installed_gen_visual)


func _spawn_watchtower_horde_wave() -> int:
	if not is_instance_valid(_player):
		return 0
	var pool := ["fast_biter", "toxic_spitter", "floater_bloater", "toxic_abomination"]
	var count := 6
	for i in range(count):
		var etype: String = pool[i % pool.size()]
		var en := EnemyController.new()
		en.setup(etype, "%s_horde_%d" % [location_id, i], -1, _player, nav_grid, _vfx, false)
		if not _horde_spawns.is_empty():
			en.position = _horde_spawns[i % _horde_spawns.size()]
		else:
			var ang := float(i) * TAU / float(count)
			en.position = Vector3(cos(ang) * 11.0, 0.0, sin(ang) * 11.0)
		add_child(en)
		en.alert_from_noise(_player.global_position)
		_horde_enemies.append(en)
		_spawned_enemies.append(en)
	return count


func get_spawned_enemies() -> Array[EnemyController]:
	return _spawned_enemies


func get_spawned_chests() -> Array[LootContainer]:
	return _spawned_chests


func get_horde_enemies() -> Array[EnemyController]:
	return _horde_enemies


func _resolve_enemy_type(preferred: String, fallback: String) -> String:
	if ConfigDB.enemies.has(preferred):
		return preferred
	if not fallback.is_empty() and ConfigDB.enemies.has(fallback):
		return fallback
	return "roaming_zombie"


func _resolve_loot_table(preferred: String, fallback: String) -> String:
	if ConfigDB.loot_tables.has(preferred):
		return preferred
	if not fallback.is_empty() and ConfigDB.loot_tables.has(fallback):
		return fallback
	return "yellow_crate"


func _process(delta: float) -> void:
	if fog == null or not is_instance_valid(_player):
		return
	_fog_timer += delta
	if _fog_timer >= 0.25:
		_fog_timer = 0.0
		fog.reveal_near(_player.global_position, 8.5, nav_grid)


func _physics_process(_delta: float) -> void:
	if _is_underground or _exiting_to_map or not is_instance_valid(_player) or _player.state == PlayerController.State.DEAD:
		return
	var p := _player.global_position
	if absf(p.x) >= _exit_half_x or absf(p.z) >= _exit_half_z:
		_exiting_to_map = true
		request_exit_to_map.emit()
