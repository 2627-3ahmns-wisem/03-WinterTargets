# Tests – Frosty Targets

Getestet im Play Mode von `Assets/MyGame/Scenes/ShootingScene.unity` (Unity 6000.3.24f1).

**Testdatum:** 04.12.2026 · **Getestet von:** Max Buschmann

**Testmethode:** Die Testfälle wurden als automatische Play-Mode-Tests (Unity Test Framework) einmalig ausgeführt. Unity hat das Projekt dafür frisch geöffnet (Batch-Modus), die Szene geladen und jeden Testfall in einer neuen Runde durchgespielt. Mausklicks auf Ziele wurden dabei durch direktes Auslösen von `OnMouseDown()` simuliert, der Neustart durch denselben Aufruf von `StartRound()`, den die Taste **R** auslöst. Die Test-Skripte gehören nicht zum Spiel und wurden danach wieder entfernt.

**Gesamtergebnis:** 10 von 10 Testfällen bestanden.

## Testfälle

| Nr. | Bereich | Vorgehen | Erwartetes Ergebnis | Tatsächliches Ergebnis |
|---|---|---|---|---|
| T1 | Projektstart | Projekt frisch öffnen, Szene laden, Runde starten. | Keine Fehler in der Konsole, Zeit zeigt 60, Score zeigt 0, nach ca. 1 s erscheint das erste Ziel. | ✅ Projekt kompiliert ohne Fehler, Szene startet mit „Zeit: 60“ und Score „0“, nach 1,3 s ist ein Ziel vorhanden. |
| T2 | Punktewerte | Je einen Schneemann, ein Geschenk und einen Eisblock treffen, Score nach jedem Treffer ablesen. | Schneemann +10, Geschenk +20, Eisblock −10. | ✅ Score 10 → 30 → 20, Anzeige zeigt „20“. Prefab-Werte: 10 / 20 / −10. |
| T3 | Negativer Score | Direkt nach Rundenstart nur einen Eisblock treffen. | Score zeigt −10. | ✅ Score −10, Anzeige zeigt „-10“. |
| T4 | Doppeltreffer | Ein Ziel zweimal hintereinander anklicken. | Punkte werden nur einmal gezählt. | ✅ Score bleibt bei 10. Der Collider ist während der Trefferanimation aus, danach wird das Ziel gelöscht. |
| T5 | Spawn-Verteilung | 10 000 Mal den Zieltyp auslosen (`ChooseTargetType()`) und zählen. | Ca. 60 % Schneemann, 30 % Eisblock, 10 % Geschenk. Wahrscheinlichkeiten ergeben zusammen 100. | ✅ Schneemann 6008 (60,1 %), Eisblock 2985 (29,9 %), Geschenk 1007 (10,1 %). Summe der Wahrscheinlichkeiten = 100. |
| T6 | Bewegung | Ziel beobachten; Ziel kurz vor den rechten Rand setzen, Richtung nach rechts. | Ziel bewegt sich sichtbar, prallt am Rand ab, bleibt im Spielbereich und ist während der Bewegung anklickbar. | ✅ Ziel bewegt sich, x bleibt ≤ 365, Richtung dreht am Rand um. Der Collider liegt an der aktuellen Position (Physik-Abfrage trifft das Ziel). |
| T7 | Countdown | Restzeit auf 1,5 s setzen und beobachten. | Zeit zählt herunter. Bei 0 stoppt der Spawn, die Ziele verschwinden, das Ergebnis wird angezeigt. | ✅ Anzeige „Zeit: 1“, danach „Zeit: 0“ und „Zeit abgelaufen …“. 1,5 s nach dem Ende ist kein Ziel mehr vorhanden. |
| T8 | Neustart | Runde mit 50 Punkten beenden, dann neu starten (Taste R → `StartRound()`). | Zeit wieder 60, Score wieder 0, Ergebnistext und Gewonnen-Bild weg, Ziele erscheinen wieder. | ✅ Score 0, Restzeit 60, Ergebnistext leer, Gewonnen-Bild aus, nach 1,3 s erscheinen wieder Ziele. |
| T9 | **Grenzfall:** Treffer beim Zeitablauf | Restzeit auf 0,05 s setzen, sofort ein Ziel treffen. Nach dem Ende ein noch vorhandenes Ziel treffen und Punkte vergeben. | Treffer vor 0 zählt, nach dem Ende ändert sich der Score nicht mehr. | ✅ Treffer kurz vor Ablauf zählt (Score 10). Nach dem Ende bleibt der Score bei 10, alle Ziele sind entfernt. |
| T10 | **Grenzfall:** Siegbedingung | Einmal genau 100 Punkte, einmal 90 Punkte erreichen und die Runde enden lassen. | Runde endet nicht vorzeitig. Ab 100: Gewonnen-Bild und „gewonnen“. Unter 100: nichts davon. | ✅ Mit 100 Punkten läuft die Runde weiter; am Ende Gewonnen-Bild und „gewonnen“. Mit 90 Punkten kein Gewonnen-Bild. |

## Grenzfall-Analyse: Treffer genau beim Zeitablauf

Unity verarbeitet Mausereignisse (`OnMouseDown`) in einem Frame **vor** `Update()`. Ein Klick im letzten Frame mit Restzeit zählt also noch. Danach setzt `Update()` die Zeit auf 0 und ruft `EndRound()` auf.

Ein Treffer nach dem Ende ist doppelt abgesichert:
1. `Target.OnMouseDown()` bricht ab, wenn `gameManager.IsRunning()` `false` liefert.
2. `GameManager.IncrementScore()` ignoriert Punkte, wenn `isRunning` `false` ist.

Zusätzlich entfernt `EndRound()` alle noch vorhandenen Ziele. Test T9 bestätigt dieses Verhalten.

## Ergebnis

Alle 10 Testfälle wurden bestanden. **Bei den Testfällen wurde kein Fehler gefunden.**

## Fehlerbehebung

Da kein Fehler aufgetreten ist, war keine Fehlerbehebung nötig. Für den Test der Spawn-Verteilung wurde der `GameManager` um Zähler pro Zieltyp ergänzt. Am Ende jeder Runde schreibt er sie in die Konsole (`Spawns this round - snowman: …, ice block: …, present: …`). So lässt sich die Verteilung auch beim normalen Spielen nachprüfen.
