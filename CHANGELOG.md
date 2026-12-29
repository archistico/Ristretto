## Revisione documentale — 29 dicembre 2026

- README, stato, handoff, indice e guida GUI ripuliti da ripetizioni e informazioni superate; ogni informazione ha un solo documento di riferimento.
- 55 note di singole Alpha e il changelog precedente spostati in [docs/storico](docs/storico/README.md), con indice e collegamenti aggiornati.
- Immagini di libreria e picker rigenerate dalla 20.32. Registrato un difetto emerso dai render: etichette sovrapposte nell'editor alla dimensione minima.
- Codice dell'applicazione e versione invariati; aggiornato solo un percorso nei controlli di DevTools. [Rapporto](reports/DOCS_REVIEW_2026_12_29.md).

## 3.9.0-alpha.20.32 — Bozza e gruppo, ripristino delle impostazioni

- Scegliere un altro gruppo mentre si scrive un nuovo snippet conserva la bozza e la sposta nel gruppo scelto, senza conferma. Resta la conferma per modifiche a uno snippet esistente o rinomine in sospeso.
- Il ripristino di un backup applica subito lingua, tema e hotkey del picker salvati nel backup. Prima l'app usava i valori precedenti fino al riavvio e uno snippet con la vecchia combinazione del picker restava inattivo.
- Se Windows rifiuta la hotkey del picker ripristinata, resta attiva la precedente e viene mostrato l'avviso.
- Tre nuovi casi UI headless, **883 xUnit**. [Verifiche](reports/ALPHA20_32_CHECKS.md).

## 3.9.0-alpha.20.31 — La bozza resta quando si crea un gruppo

- Creare un gruppo con **+** mentre si scrive un nuovo snippet conserva titolo, trigger, testo, descrizione, hotkey e stato. La bozza passa al gruppo appena creato, senza richiesta di scartare le modifiche; anche un nome di gruppo rifiutato non la cancella.
- Per modifiche a uno snippet già salvato o a una rinomina del gruppo in sospeso resta la richiesta di conferma.
- Registrata la conferma dell'utente: snippet creato e inserito in Notepad++ tramite hotkey con la 20.30.
- Tre nuovi casi UI headless, **880 xUnit**. [Verifiche](reports/ALPHA20_31_CHECKS.md).

## 3.9.0-alpha.20.30 — Cattura hotkey durante i reload e sicurezza YAML

- Registra… attende salvataggi, import, eliminazioni e ripristini già avviati. Se nel frattempo la bozza è stata sostituita, la form non si apre: la combinazione non può finire su un altro snippet.
- Un reload completato mentre le hotkey vengono ripristinate è sempre applicato prima di riattivare le notifiche; prima poteva lasciare le hotkey inattive fino al reload successivo.
- Combinazione già assegnata al picker o a un altro snippet segnalata subito sotto il campo, senza attendere Salva. SQLite resta il controllo definitivo.
- **Sicurezza:** YamlDotNet aggiornato da 18.1.0 a 18.1.2 (GHSA-r5w3-c3gf-w53h): un file YAML con chiavi ricorsive poteva terminare l'app durante l'import.
- Sette nuovi casi, **877 xUnit**; gate CI e 21 casi nativi passati. Desktop.App, tastiera fisica e DPI ancora da qualificare. [Dettagli](docs/storico/ALPHA20_30_CAPTURE_RELOAD.md) · [verifiche](reports/ALPHA20_30_CHECKS.md).

## 3.9.0-alpha.20.29 — Stile uniforme della form hotkey

- Registra hotkey usa la densità compatta di libreria e picker: testo/combinazione 13 DIP, titolo 16, indicazioni 11, pulsanti 32 e campo 34. Padding, raggi, colori e focus definiti negli stili condivisi.
- Istruzioni più brevi in cinque lingue, nessuna ripetizione iniziale e spazio riservato al feedback. Azioni adattabili anche alla larghezza minima.
- Nuova modalità UiReview `--hotkey-only`: 80 render offscreen di temi, lingue, larghezze e stati, senza finestre native o registrazioni. [Anteprime](docs/storico/ALPHA20_29_HOTKEY_STYLE.md) · [verifiche](reports/ALPHA20_29_CHECKS.md).
- 870 xUnit, 32 Node e gate CI passati anche da ZIP nuovo; 80 render ripetuti nell'estrazione e anteprime incluse identiche a quelle rigenerate.

## 3.9.0-alpha.20.28 — Verifica delle registrazioni Windows

- Nuovo laboratorio e comando `validate-snippet-hotkeys.cmd`: 21 casi con i worker del prodotto e registrazioni Windows reali, senza inviare input o usare appunti/profili personali.
- Verificati conflitti fra processi, rilascio dopo uscita/terminazione del figlio, disabilitazione/rimozione/cambio delle assegnazioni, preparazione/annullamento del picker e coordinatore di cattura con ripristino.
- Rapporto JSON per caso, timeout e rifiuto di sovrascrivere evidenze precedenti. Nuova prova inclusa in FULL e `validate-native.cmd`; CORE/CI mantengono il perimetro senza registrazioni.
- Registrata la nuova conferma utente del richiamo tramite hotkey dopo la 20.27. GUI, picker, inserimento e dati invariati. [Dettagli](docs/storico/ALPHA20_28_NATIVE_HOTKEY_REGISTRATIONS.md) · [verifiche](reports/ALPHA20_28_CHECKS.md).
- 870 xUnit, 32 Node, gate CI e 21/21 casi nativi passati anche da ZIP nuovo; FULL non eseguito, orchestrazione Desktop.App ancora da qualificare.

## 3.9.0-alpha.20.27 — Integrazione UI della cattura hotkey

- Corretta la perdita della combinazione acquisita durante Shift+Tab. Tab e Shift+Tab conservano l'ultima combinazione completa; un nuovo tentativo non valido o il reset del focus la invalidano.
- Azioni del dialogo su più righe quando manca spazio: eliminato il superamento del bordo osservato nelle traduzioni francese e tedesca.
- 24 nuovi casi: 22 con i controlli Avalonia reali su backend headless e due di stato. Provati navigazione, conferma/annullamento/rimozione, libreria e salvataggio SQLite; disposizione in cinque lingue, due temi e due larghezze.
- **870 xUnit, 32 Node e GATE CI passati.** Dipendenza headless solo nei test, allineata ad Avalonia 11.3.22. Tastiera fisica, DPI e registrazioni native ancora da qualificare. [Dettagli](docs/storico/ALPHA20_27_CAPTURE_INTEGRATION.md) · [rapporto](reports/ALPHA20_27_CHECKS.md).

## 3.9.0-alpha.20.26 — Acquisizione visuale delle hotkey

- Pulsante Registra… nell'editor dello snippet e form con visualizzazione dei tasti premuti, per esempio `ALT + CTRL + SHIFT + B`. Conferma dopo il rilascio, annullamento senza modifica e rimozione della bozza della hotkey.
- Sospensione temporanea dei worker di Ristretto e ripristino delle registrazioni senza scrivere impostazioni temporanee. Notifiche obsolete invalidate; nessun inserimento o picker durante l'acquisizione.
- 26 nuove regressioni: **846 xUnit passati**, inclusi i casi di coerenza fra display e combinazione confermata. Testi in cinque lingue, schema/JSON invariati.
- Registrata la conferma utente del richiamo tramite hotkey in Blocco note della 20.25; nuova form ancora da qualificare sul desktop. [Dettagli](docs/storico/ALPHA20_26_HOTKEY_CAPTURE.md).

### Revisione documentale — 15 novembre 2026

- README riorganizzato nell'ordine richiesto: titolo, screenshot, descrizione, funzionamento, installazione e aggiornamento. Lo storico delle Alpha resta nel changelog.
- Immagini Preview 9 identificate come anteprime storiche; pianificate acquisizioni aggiornate dopo la qualificazione della GUI corrente.
- Nuova guida a installazione, profili assoluti, backup, migrazione schema 2 e ritorno con backup compatibile. Consolidati stato, build/test, indice e handoff.
- Roadmap R1–R8 dettagliata con task, priorità, dipendenze, decisioni e criteri di chiusura. Predisposta la matrice Windows per acquisizione hotkey, registrazioni e flussi manuali.
- Versione del codice invariata: 3.9.0-alpha.20.26. Le verifiche della revisione sono separate dalla baseline di 846 xUnit/32 Node. [Rapporto](reports/DOCS_ROADMAP_REVIEW.md).

## 3.9.0-alpha.20.25 — Hotkey per snippet e correzione CS0246

- Corretto l'import mancante nei test dell'anteprima R5: riprodotti e risolti i due errori CS0246 segnalati dall'utente. Baseline CORE poi superata con 779 xUnit.
- Hotkey facoltativa nell'editor di ogni snippet, registrata su Windows per l'inserimento diretto senza picker; conflitti locali rifiutati e disponibilità Windows mostrata nel campo.
- Registrazioni aggiornate con il catalogo; snippet/gruppi disabilitati esclusi, richieste obsolete annullate. Attesa limitata per il rilascio dei tasti, controllo di focus/appunti, nessuna riattivazione di finestre e nessun retry.
- Schema SQLite 2 con migrazione da 1, backup legacy migrati solo nello staging, campo JSON v1 facoltativo `hotkey`. Hash del gate esteso anche a XAML e traduzioni.
- 41 nuovi casi, **820 xUnit passati**; verifiche desktop delle nuove hotkey ancora aperte. [Dettagli](docs/storico/ALPHA20_25_SNIPPET_HOTKEYS.md).

## 3.9.0-alpha.20.24 — Anteprima dei trigger Unicode su WinEvent (R5)

- Nuovo percorso **solo diagnostico**: confronta delta Unicode verificati come modifiche plausibili con il matcher dei trigger sintetici.
- Modalità opt-in `observe-classic-edit-preview.cmd`, senza lettura del database personale e senza modifiche negli editor esterni.
- Reset su focus, errori di lettura e modifiche non contigue; nessuna attivazione retroattiva, nessuna prova di provenienza dell'input.
- Regressioni C# per Unicode, delimitatori, testo preesistente e permessi di scrittura sempre negati.
- App desktop, picker, hotkey, database e integrazione VS Code invariati. Build e xUnit della 20.24 da verificare su Windows.

## 3.9.0-alpha.20.23 — Esperimento WinEvent R5

- Osservazione temporanea e opt-in degli eventi di modifica e focus in un `Edit` Win32 esterno, senza hook tastiera o scritture.
- Sessione che azzera la baseline dopo cambi di destinatario, errori o modifiche Unicode non valide; gli esiti non autorizzano l'espansione.
- `CaptureForControl` impedisce di leggere un campo diverso da quello che ha generato la notifica. Nuovi test C#, script di prova e contratti DevTools.
- Documentazione e roadmap aggiornate in italiano. Applicazione principale e SQLite invariati. Build/xUnit della 20.23 **NOT_RUN**.

## 3.9.0-alpha.20.22 — Picker selezione e campo testo reattivo; regressione offset UTF-16

- Corretto il test xUnit sul delta Unicode: per `a☕b` l'indice corretto del caret dopo l'inserimento è 2; conservato il rifiuto del caret spostato (3). Aggiunti test con unità UTF-16 surrogate.
- L'area **Testo da espandere** si estende orizzontalmente e verticalmente al ridimensionamento della libreria; eliminati `Height=225` e `MaxWidth=830`.
- Nel picker, `Su/Giù` seleziona il risultato anche dalla ricerca e `Invio` inserisce **il selezionato** (fallback al primo se non esiste una selezione), usando il consueto percorso protetto.
- Nuovi test xUnit su frecce, selezione, copy concorrente e regressione Unicode. Contratti statici DevTools aggiornati, senza Python.
- Nessuna modifica al servizio Win32 Inserisci, al database o alla hotkey. Build e test .NET della nuova versione da confermare su Windows.

## 3.9.0-alpha.20.21 — Osservazione Unicode Win32 opt-in (R5)

- Baseline Alpha 20.20 compilata e testata con successo dall'utente.
- Nuovo `ExternalClassicEditTextDeltaPolicy` per confrontare due stati Unicode di un editor esterno: solo esiti classificati, nessun permesso di espansione.
- Nuovo lettore Win32 `WindowsExternalClassicEditTextReader` con timeout, controlli di focus e limite 4096 unità UTF-16.
- Nuovo comando manuale `observe-classic-edit-text.cmd` e regressioni xUnit `ExternalClassicEditTextDeltaTests`.
- Testo letto solo temporaneamente in RAM, nessun log del contenuto, nessun hook o scrittura.
- Picker, GUI, hotkey, SQLite e Inserisci invariati; build e nuovi test 20.21 ancora da eseguire su Windows.

## 3.9.0-alpha.20.20 — Collegamento del testo committato al motore trigger (R5)

- Confermata dall'utente la baseline **Alpha 20.19.5**, compilazione e test passati.
- Nuovo `OwnedCommittedInputBridge` in Application: integra delta Unicode verificato, provenienza associata alla revisione e attivazione dei trigger con reset su input non affidabili.
- Il laboratorio Win32 `OwnedEditRecognitionSession` usa il nuovo bridge; continua a eseguire sostituzioni soltanto nel proprio controllo qualificato.
- Nuova suite xUnit `OwnedCommittedInputBridgeTests`, senza dipendenze Python e senza accesso nativo globale.
- GUI, picker, hotkey, SQLite e adapter VS Code invariati. Compilazione/test della nuova versione da eseguire su Windows.

## 3.9.0-alpha.20.19.5 — Hotfix compilazione DevTools CS9174

- Corrette due collection expression in `NotepadQualification.cs` che su Windows impedivano la compilazione (`CS9174`, righe 173 e 198 della Alpha 20.19.4).
- Introdotto `WithoutUtf8Bom(ReadOnlySpan<byte>)`, controllo esplicito e condiviso dell'intestazione BOM UTF-8, senza buffer aggiuntivi.
- Aggiunti tre test C# per documento UTF-8 con BOM, BOM parziale e fixture BOM preparata e riaperta.
- Rafforzato `SourceAudit` per segnalare il ritorno della sintassi problematica, e allineato il test sulla versione corrente.
- Applicazione desktop, picker, hotkey e database non modificati. Compilazione .NET/xUnit della nuova versione da eseguire su Windows.


## 3.9.0-alpha.20.19.4 — Strumenti C# e warning xUnit2000

- Conferma utente: gate CORE della Alpha 20.19.3 superato.
- Eliminata la dipendenza dagli script Python per audit, gate, controlli statici, prove CLI, qualificazione Notepad e packaging; introdotto il progetto C# `Ristretto.DevTools`.
- Aggiornati script di avvio e workflow CI per utilizzare .NET 10.
- Corretto warning `xUnit2000` su `Assert.Equal` in `WindowsExternalAdapterCapabilityTests`.
- Aggiunti test C# degli strumenti e consolidata la documentazione in italiano.
- Build e test della nuova release **da validare** su .NET 10 Windows; il picker non è stato modificato.
