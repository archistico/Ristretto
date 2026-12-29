# Stato corrente — Ristretto 3.9.0-alpha.20.32

**Aggiornamento:** 29 dicembre 2026. Alpha 20.32 conserva la bozza del nuovo snippet quando si crea o si sceglie un gruppo e applica le impostazioni dopo il ripristino di un backup. La 20.30 corregge la cattura hotkey durante save/import/reload, mostra i conflitti nella bozza e aggiorna YamlDotNet a 18.1.2 (GHSA-r5w3-c3gf-w53h). [Dettagli](ALPHA20_30_CAPTURE_RELOAD.md). La 20.29 armonizza la form hotkey con libreria e picker: font, campi, pulsanti e spaziature compatti condivisi.

## Cosa si può usare

| Funzione | Stato |
| --- | --- |
| Libreria, gruppi, ricerca, SQLite | Disponibili; dati locali |
| Import/export e backup/ripristino | Disponibili; migrazione schema 1→2 e recupero coperti da test sintetici |
| Picker | Ricerca, selezione con frecce, Invio/Inserisci e Copia; flusso base in Blocco note confermato dall'utente |
| Hotkey per snippet Windows | Inserimento diretto senza picker; richiamo confermato nuovamente dall'utente dopo la 20.27; 21 casi nativi sulle registrazioni passati |
| Registra hotkey | Stile compact condiviso dalla 20.29; display dei tasti, conferma, annullamento e rimozione; flusso UI/SQLite coperto dai test esistenti |
| Temi e lingue | Due temi e cinque lingue; nuove superfici ancora da controllare su DPI e layout reali |
| Profili separati | `--data-dir` e controllo senza GUI disponibili |
| Espansione automatica nelle altre app | **Da sviluppare e qualificare** |
| Hotkey/inserimento nativi Linux e macOS | **Da sviluppare e qualificare** |
| Installer e aggiornamento automatico | **Non disponibili**; la consegna attuale è lo ZIP sorgenti |

L'inserimento manuale usa gli appunti, che rimangono contenenti lo snippet. Il destinatario deve essere identificabile e compatibile; un tentativo inviato non prova da solo che l'editor abbia applicato il testo.

## Evidenze della baseline Alpha 20.32

- Gate CI e 80 render ripetuti anche da ZIP nuovo: 518 hash verificati, assenza iniziale di `bin`/`obj`, sorgenti compilati identici e due anteprime incluse identiche a quelle rigenerate. Nessuna nuova prova nativa per la modifica visuale.
- **883 xUnit**, **32 Node**, **23 regressioni degli strumenti C#**, **10 controlli CLI** e contratto export .NET→Node passati.
- Restore da cache/feed locale già disponibile. Audit vulnerabilità online non eseguito.
- Conferma dell'utente sulla 20.30 (29 dicembre 2026): snippet creato e testo inserito in **Notepad++** tramite hotkey; versioni e combinazione non annotate.
- Conferma dell'utente dopo la 20.27: «tramite hotkey funziona», senza editor/versione/combinazione specificati. Conservata anche la precedente conferma relativa a Blocco note.
- **Baseline 20.28: 21 casi nativi PASS** su Windows 10 build 19045: worker e coordinatore del prodotto, catalogo sintetico e collisioni fra processi. Nessuna callback osservata. Rieseguiti con PASS dalla 20.30 alla 20.32; FULL non eseguito.
- **80 render offscreen** della form 20.29 con font e risorse del prodotto: cinque lingue, due temi, larghezza 500/440 DIP, quattro stati; azioni contenute nel client. Due anteprime aggiornate incluse; non sono screenshot del desktop.
- Registra…: ai 26 casi di stato/coordinamento della 20.26 si aggiungono **24 casi** nella 20.27: 22 UI headless e due di stato. Verificati dialogo, navigazione, azioni, libreria, SQLite e disposizione in cinque lingue/due temi; nessuna registrazione nativa.
- Corretti la perdita della combinazione con Shift+Tab e lo spazio insufficiente per le azioni in francese/tedesco.

[Risultati Alpha 20.32](../reports/ALPHA20_32_CHECKS.md) · [risultati Alpha 20.31](../reports/ALPHA20_31_CHECKS.md) · [risultati Alpha 20.30](../reports/ALPHA20_30_CHECKS.md) · [risultati Alpha 20.29](../reports/ALPHA20_29_CHECKS.md) · [rapporto strutturato](../reports/ALPHA20_29_VALIDATION.json) · [anteprime e stile](ALPHA20_29_HOTKEY_STYLE.md) · [registrazioni native 20.28](ALPHA20_28_NATIVE_HOTKEY_REGISTRATIONS.md).

## Verifiche ancora aperte

1. Form sul desktop: tastiera fisica, focus del sistema operativo, resa/DPI e orchestrazione di Desktop.App; le prove headless e dei worker non chiudono questi casi.
2. Flussi completi di conflitto e modifica tramite UI/save/import, notifiche pendenti, profili, sessioni prolungate e appunti/focus concorrenti. Le ricevute native dei worker sono già coperte.
3. Novità UI della 20.22: area testo ridimensionabile e scelta del risultato tramite frecce+Invio su una matrice desktop ripetibile.
4. Aggiornamento completo, recupero dopo interruzioni, accessibilità e nuove immagini del prodotto.
5. Audit delle dipendenze, licenza, pacchetto binario e pubblicazione qualificata.

Le anteprime di main/picker in `design/current` sono della **GUI Preview 9, Alpha 7**. La form hotkey ha invece due render aggiornati in `design/hotkey-capture-20-29`.

## R5 e obiettivo automatico

Sono implementati confronti Unicode, lettura di un controllo Edit esterno, osservazione WinEvent e anteprima di trigger sintetici. La suite compila e i test passano. Le prove live dei nuovi osservatori restano separate e non eseguite in questa baseline.

Un `PotentialTrigger` non dimostra digitazione: lo stesso testo può provenire da paste, IME o codice. L'anteprima non autorizza scritture. R5 deve decidere quali garanzie offre un target; R6 potrà introdurre una sostituzione automatica soltanto dopo un esito positivo.

L'adapter VS Code resta un esperimento manuale da export JSON. I test Node e del contratto sono passati; il vero host rimane non qualificato e il ramo R3 è sospeso.

## Prossimo lavoro

**Prima priorità: R2.01, R2.08 e R2.09**, con correzioni R2.07 se emergono difetti: qualificare la form e le hotkey attuali. In parallelo possono avanzare dati/distribuzione R4 e gli esperimenti di provenienza R5.

[Roadmap dettagliata](ROADMAP.md) · [Installazione e aggiornamento](INSTALLATION_AND_UPDATE.md) · [Build e test](BUILD_AND_TEST.md) · [Handoff](HANDOFF.md).
