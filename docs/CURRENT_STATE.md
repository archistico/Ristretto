# Stato corrente — Ristretto 3.9.0-alpha.20.32

**Aggiornamento:** 29 dicembre 2026. Le modifiche per versione sono nel [changelog](../CHANGELOG.md).

## Cosa si può usare

| Funzione | Stato |
| --- | --- |
| Libreria, gruppi, ricerca | Disponibili; dati locali in SQLite. La bozza di un nuovo snippet resta quando crei o cambi gruppo |
| Hotkey per snippet, Windows | Inserimento diretto senza picker; conflitti segnalati già nella bozza |
| Registra hotkey | Mostra i tasti premuti; conferma, annullamento e rimozione |
| Picker | Ricerca, frecce, Invio/Inserisci e Copia testo |
| Import, export, backup e ripristino | Disponibili; il ripristino applica subito lingua, tema e hotkey del picker |
| Temi e lingue | Chiaro, scuro e di sistema; italiano, inglese, francese, tedesco e spagnolo |
| Profili separati | `--data-dir` |
| Espansione automatica nelle altre app | **Non disponibile** |
| Hotkey e inserimento su Linux e macOS | **Non disponibili** |
| Installer e aggiornamento automatico | **Non disponibili**; si distribuisce lo ZIP dei sorgenti |

L'inserimento usa gli appunti, che al termine contengono lo snippet. L'invio dell'incolla non prova da solo che l'editor abbia applicato il testo.

## Cosa è stato verificato

- **Automatiche, 20.32:** 883 xUnit, 32 Node, 23 regressioni degli strumenti, 10 controlli CLI e contratto .NET→Node, anche da ZIP estratto in una cartella nuova.
- **Registrazioni Windows reali, 20.32:** 21 casi su worker e coordinatore, compresi i conflitti fra processi. Non coprono l'intera applicazione.
- **Dipendenze:** audit NuGet online del 29 dicembre 2026 senza pacchetti vulnerabili nella solution e negli strumenti.
- **Interfaccia:** 32 render della 20.32 e 80 della form hotkey (20.29). Non sono prove di tastiera o DPI.
- **Conferme dell'utente:** richiamo in Blocco note (20.25); snippet creato e inserito in Notepad++ tramite hotkey (20.30); funzionamento generale della 20.32. Versioni degli editor, combinazioni e singoli passaggi non annotati.

[Rapporto 20.32](../reports/ALPHA20_32_CHECKS.md) · [tutti i rapporti](../reports/README.md).

## Problemi noti

- **Finestra principale alla dimensione minima (800×510):** nell'editor le etichette «Testo da espandere» e «Descrizione» si sovrappongono ai campi. Visibile nei [render minimi](../design/current/main-min-light-it.png); a 980×640 non accade. Il controllo automatico dei render verifica solo i pulsanti. Da correggere in R2.07.
- **Picker:** la nota in basso a sinistra è tagliata alla dimensione normale.

## Cosa resta da verificare

1. Tastiera fisica, focus e DPI sul desktop, con la [matrice Windows](WINDOWS_QUALIFICATION_PLAN.md).
2. Appunti e focus modificati durante l'inserimento, sessioni lunghe, altri editor.
3. Recupero dei dati dopo file corrotti, interruzioni o cartelle non disponibili.
4. Accessibilità, licenza e pacchetto eseguibile.

## Espansione automatica

Esistono il motore di riconoscimento Unicode e strumenti di sola osservazione. Un testo che corrisponde a un trigger non dimostra che sia stato digitato: può arrivare da incolla, IME o codice. R5 deve stabilire quali garanzie offre un'applicazione concreta; solo dopo un esito positivo R6 potrà sostituire il testo.

L'estensione VS Code è un esperimento manuale sospeso: i test Node passano, il vero host non è stato verificato.

Prossime attività nella [roadmap](ROADMAP.md).
