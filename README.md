# ⚔ Dungeon Projekt

Ein kleines Dungeon-Spiel in C#, das ich im Informatik-Unterricht programmiert habe.
Man geht Raum für Raum durch einen Dungeon, kämpft gegen Gegner, sammelt Gold
und muss am Ende in Raum 10 den Drachen besiegen.

> 📓 Teil meiner [Lern-Periode 2](https://github.com/Kirk37492920203/Lernperiode-2). Dort ist auch mein Arbeitsjournal.

## 📁 Was ist wo?

| Ordner | Inhalt |
|---|---|
| [`Forms-Version`](Forms-Version) | **Die fertige Version** mit Fenster, Buttons und Farben (Windows Forms) |
| [`Konsolen-Version`](Konsolen-Version) | Die erste Version, die in der Konsole läuft |

Der wichtigste Code steht in [`Forms-Version/Form1.cs`](Forms-Version/Form1.cs).

## ▶ Starten

1. Ordner `Forms-Version` herunterladen
2. `Dungeon game projekt.slnx` mit Visual Studio öffnen
3. **F5** drücken

Benötigt: .NET 10 und Windows.

## 🎮 So wird gespielt

| Button | Was passiert |
|---|---|
| **Weitergehen** | Man betritt den nächsten Raum |
| **Angreifen** | Man greift den Gegner an, danach schlägt er zurück |
| **Trank** | Heilt 15 Leben |
| **Kaufen** | Beim Händler einen Trank für 10 Gold kaufen |
| **Leicht / Normal / Schwer** | Startet ein neues Spiel im gewählten Modus |

In jedem Raum passiert zufällig etwas: ein Gegner (Ratte, Goblin, Ork),
eine Schatztruhe, ein Händler oder ein Heilbrunnen.
In **Raum 10** wartet der **Drache** als Boss. Wer ihn besiegt, gewinnt.

### Schwierigkeitsgrade

| Modus | Leben | Tränke | Gegner-Schaden |
|---|---|---|---|
| Leicht | 40 | 3 | 1–4 |
| Normal | 30 | 2 | 2–5 |
| Schwer | 20 | 1 | 3–6 |

## ✅ Arbeitspakete

- [x] Schwierigkeitsmodus programmieren
- [x] Spiel mit Farben verbessern
- [x] Neue Gegner und Ereignisse einbauen
- [x] Händler zum Gold ausgeben programmieren
- [x] Bosskampf und Spielziel hinzufügen
- [x] Dungeon-Spiel mit Forms-Oberfläche gestalten

## 🛠 Verwendet

- C# mit .NET 10
- Windows Forms (Designer für Buttons und Labels)
- Variablen, `if` / `else`, `Random` und Klick-Methoden
