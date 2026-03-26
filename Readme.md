# Documentație Proiect și Recomandări Tehnice

## Reguli de Implementare

### 1. Gestionarea Semnalelor (Signals)
Atunci când creezi un **Signal** pentru o clasă, acesta trebuie definit și inițializat respectând următoarea structură:
* **Definire:** `public readonly Signal SignalName;`
* **Inițializare (la începutul constructorului):** `SignalName = new(this);`

### 2. Ierarhia Claselor și Moștenire
* **Baza:** În general, moștenește `Node2D` pentru majoritatea claselor personalizate (sau derivate din clasele tale, ex: `Player -> Node2D` sau `RangedEnemy -> Enemy -> Node2D`).
* **Metode Override:**
    * Pentru procesare logică: suprascrie `Update`.
    * Pentru desenare: suprascrie `Draw`.
    * **Notă:** Nu uita să apelezi `base.Update()` sau `base.Draw()` în interiorul funcțiilor suprascrise.
* **Inițializare:** Suprascrie `Ready()` pentru codul de configurare care trebuie să ruleze o singură dată la intrarea nodului în scenă. În general se folosește constructorul pentru inițializare, Ready() este pentru ce nu poate fi inițializat în constructor dintr-un motiv anume.

### 3. Gestionarea Nodurilor și Memoriei
* **Ștergere:** Folosește întotdeauna `QueueFree` în loc de `Free` pentru obiectele care moștenesc `Node`.
* **Validare:** Înainte de a folosi o referință către un alt nod, verifică validitatea acesteia cu `Node.IsValid(ref _otherNode)` pentru a evita crash-urile. (Asta doar dacă referința este un field a clasei, spre exemplu `private Player? _player;`, când se accesează se folosește `if (Node.IsValid(ref _player)) _player.attack()`, dacă nu este valid, _player este setat automat ca null, de aceea trebuie definit cu '?' `Player?`)
* **Ierarhie:** `AddChild(node)` face părintele responsabil de copil; dacă părintele este șters, și copilul este eliberat automat.

### 4. Transformări (Poziție și Scală)
* **Relative:** `Position` și `Scale` sunt relative la părinte în SceneTree, nu reprezintă coordonatele finale de pe ecran.
* **Globale:** `GlobalPosition` și `GlobalScale` sunt valorile vizibile pe ecran.
* **Modificare:** Modifică doar `Position` și `Scale`. Valorile globale se actualizează automat în funcție de ierarhie.
* **Atașarea obiectelor:** Nu atașa gloanțe sau clase independente direct de jucător/inamic (se vor mișca odată cu ei).
    * *Soluție:* Folosește `Game.GetRoot().AddChild(Bullet)` pentru ca poziția glonțului să fie relativă la lume.

---

## Recomandări și Constrângeri

* **Accesibilitate:** Dacă o metodă/variabilă este `internal`, `private` sau `protected`, nu o apela/modifica fără să citești descrierea; ar putea fi destinată unui singur loc specific.
* **Sisteme în Lucru:** * Clasele `Camera2D` și `Input` nu sunt finalizate.
    * Se pot folosi încă funcții din **Raylib** pentru input (vezi comentariile din `Input.cs` în folderul `systems`).
    * Documentarea fișierelor prin comentarii este un proces în desfășurare.
    * Clasele legate de UI o să le fac tot eu
    * Dacă nu s-a instalat automat Raylib-cs când ai descărcat codul, Click dreapta pe proiect -> Manage Nuget Packages -> cauta raylib-cs, instaleaza versiunea 7.0.2
* **Colaborare GitHub:** 
    * Nu modifica fișierele scrise de alți colegi.
    * Dacă lipsește o funcționalitate, lucrează într-un fișier local și nu trimite modificări pe GitHub până când autorul inițial nu termină munca la acel fișier.

---