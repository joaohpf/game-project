extends Node
## Estado global do jogo: flags de escolha, provas coletadas e save.
## Nomes de flags: docs/design/escolhas-e-flags.md (fonte da verdade).

const SAVE_PATH := "user://save.json"

var flags: Dictionary = {}
var evidence: Array[String] = []
var current_chapter: int = 0
var current_scene: String = ""


func set_flag(flag_name: String, value: Variant) -> void:
	flags[flag_name] = value
	Events.flag_changed.emit(flag_name, value)


func get_flag(flag_name: String, default: Variant = null) -> Variant:
	return flags.get(flag_name, default)


func has_flag(flag_name: String) -> bool:
	return flags.has(flag_name)


func add_evidence(evidence_id: String) -> void:
	if evidence_id in evidence:
		return
	evidence.append(evidence_id)
	Events.evidence_collected.emit(evidence_id)


func has_evidence(evidence_id: String) -> bool:
	return evidence_id in evidence


func save_game() -> void:
	var data := {
		"flags": flags,
		"evidence": evidence,
		"current_chapter": current_chapter,
		"current_scene": current_scene,
	}
	var file := FileAccess.open(SAVE_PATH, FileAccess.WRITE)
	if file:
		file.store_string(JSON.stringify(data, "\t"))


func load_game() -> bool:
	if not FileAccess.file_exists(SAVE_PATH):
		return false
	var file := FileAccess.open(SAVE_PATH, FileAccess.READ)
	var data = JSON.parse_string(file.get_as_text())
	if typeof(data) != TYPE_DICTIONARY:
		return false
	flags = data.get("flags", {})
	evidence.assign(data.get("evidence", []))
	current_chapter = int(data.get("current_chapter", 0))
	current_scene = data.get("current_scene", "")
	return true


func reset() -> void:
	flags.clear()
	evidence.clear()
	current_chapter = 0
	current_scene = ""
