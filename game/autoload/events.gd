extends Node
## Sinais globais. Sistemas emitem aqui; UI e cenas escutam.

signal flag_changed(flag_name: String, value: Variant)
signal evidence_collected(evidence_id: String)
signal dialogue_started(dialogue_id: String)
signal dialogue_finished(dialogue_id: String)
signal choice_made(choice_id: String, option: int)
signal mission_updated(text: String, progress: int, total: int)
signal analysis_mode_toggled(active: bool)
signal dissociation_started(intensity: float)
signal dissociation_ended
signal chapter_started(chapter: int)
signal chapter_finished(chapter: int)
