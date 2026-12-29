# Handoff — Ristretto Alpha 20.32

**29 dicembre 2026.** Punto di ripresa per lo sviluppo. [Stato corrente](CURRENT_STATE.md) · [roadmap](ROADMAP.md) · [changelog](../CHANGELOG.md).

## Punto di ripresa

La 20.32 è completa e provata dall'utente («funziona perfetto»). Prossimi passi, in ordine:

1. **Sovrapposizione nell'editor alla dimensione minima**, descritta nei [problemi noti](CURRENT_STATE.md#problemi-noti). Aggiungere al controllo dei render anche etichette e campi, non solo i pulsanti.
2. **Recupero dei dati, R4.03:** backup corrotto, interruzione durante il ripristino, cartella non disponibile o in sola lettura, aggiornamento dallo schema 1.
3. **Prove desktop, R2.01 → R2.08 → R2.09:** tastiera fisica, focus e DPI con la [matrice Windows](WINDOWS_QUALIFICATION_PLAN.md). Servono versione dell'editor, combinazione e testo usato per chiudere le singole righe.

## Vincoli da conservare

- Schema SQLite 2 con migrazione da 1; un backup con schema precedente viene migrato solo nella copia di staging. Nel JSON v1 `hotkey` è facoltativo.
- YamlDotNet almeno 18.1.2 (GHSA-r5w3-c3gf-w53h).
- FULL non risulta eseguito nelle versioni 20.28–20.32: è attestato soltanto il laboratorio delle registrazioni hotkey.
- R5: nessun collegamento dall'anteprima dei trigger all'espansione di prodotto.
- R3: vero host VS Code non verificato. Il crash `Code.exe / 0x80000003` non ha una causa confermata; nessun riavvio automatico.

## Come funziona il codice delle hotkey

- `MainViewModel.WhenLibraryIdleAsync` attende le operazioni di libreria avviate prima della cattura. Se lo snippet selezionato è cambiato, la cattura si annulla.
- `MainWindow.ConfirmGroupChangeAsync`: una bozza nuova segue il gruppo creato o scelto; la conferma resta per snippet esistenti e rinomine in sospeso.
- `ApplyStoredSettingsAsync` è condiviso fra avvio e ripristino. Dopo il reload `ApplyPickerHotkeyAsync` registra la hotkey del picker contenuta nel backup; se Windows la rifiuta resta la precedente, con avviso.
- `HotkeyCaptureCoordinator` ripete il ripristino finché l'ultimo catalogo è applicato, poi riattiva le notifiche senza cedere il thread UI.
- `SnippetHotkeyRegistrationLab` è nel solo laboratorio: avvia un figlio dedicato come proprietario di una combinazione sintetica. Usa gli stessi worker del prodotto e timeout; nessun input, appunti o profilo personale. `validate-snippet-hotkeys.cmd` produce un rapporto nuovo e non sovrascrive evidenze precedenti.
- La prova è inclusa in FULL e validate-native; CORE/CI mantengono le registrazioni native escluse. Non promuovere `native_windows` del CI a PASS sulla base di un solo comando eseguito separatamente.
- `HotkeyCaptureState` gestisce display, ripetizioni, tasti non supportati, rilascio e correzione del gesto.
- `Navigate()` conserva solo un gesto completo già rilasciato, per Tab/Shift+Tab; nuovo tasto principale e reset invalidano la memoria. Due regressioni di stato coprono il confine.
- `HotkeyCaptureWindow` offre Usa combinazione, Annulla e Rimuovi hotkey; Esc/chiusura annullano.
- Le azioni usano un WrapPanel. I test verificano che i pulsanti restino nell'area client a 440/540 DIP; non sono screenshot o prove DPI.
- `HeadlessTestApp` carica stili/risorse del prodotto senza lifetime desktop. `MainWindow.ShowSnippetHotkeyCaptureAsync` è il punto di sostituzione del dialogo nei test; la produzione mantiene il percorso App/coordinatore esistente.
- `Avalonia.Headless.XUnit` è solo nei test e deve restare alla stessa patch di Avalonia (11.3.22).
- `App.HotkeyCapture` ferma/ricrea i worker senza impostazioni temporanee nel database; usa il picker effettivamente attivo e lo snapshot più recente.
- Le notifiche obsolete del picker e le richieste di inserimento pendenti sono invalidate. Il worker picker gestisce anche la disposizione prima del completamento dell'avvio.
- Schema, JSON e contenuti degli snippet restano quelli della baseline; non ridisegnare il picker durante una correzione del dialogo.

## Lavoro indipendente dalla prova desktop

Se l'ambiente non permette la qualificazione, avanzare su R1 residui, recupero dati/distribuzione R4 e studio R5 in sola lettura. Registrare ciò che manca, senza dichiarare completa R2.

R5 deve confrontare digitazione, paste, IME, programmatiche e contesto con evidenze; WinEvent o un hook da soli non sono un'autorizzazione. R6 dipende da una decisione positiva per un target concreto.

## Regole della documentazione

**Preferenza dell'utente da mantenere:** README con titolo, screenshot, descrizione del progetto, funzionamento, installazione, aggiornamento e riferimenti. Linguaggio chiaro e diretto; storico delle versioni nel changelog, procedure tecniche nei documenti dedicati.

Le immagini di libreria e picker sono render della 20.32, quelle della form hotkey della 20.29. Rigenerarle quando cambia l'interfaccia e indicarne la versione; un render non è una prova manuale.

Ogni informazione ha un solo posto:

| Cosa | Dove |
| --- | --- |
| Modifiche di una versione | `CHANGELOG.md` |
| Cosa funziona, prove e problemi noti | `docs/CURRENT_STATE.md` |
| Attività future | `docs/ROADMAP.md` |
| Esiti e ricevute | `reports/` |
| Nota tecnica di una singola Alpha, se serve | `docs/storico/`, aggiunta al suo indice |

README e indice cambiano quando cambia ciò che l'utente può fare o la struttura dei documenti; il numero di versione va comunque aggiornato. Le note storiche non si riscrivono. I documenti di studio non dimostrano implementazione o qualificazione attuale.

## Verifica e consegna

Per modifiche funzionali: nuova versione coerente, gate pertinenti, rapporto e archivio verificato da cartella nuova. Per soli documenti: mantenere la versione del codice, eseguire gate SOURCE/audit documentali e registrare che i test applicativi non sono stati rieseguiti.

La pipeline di progetto è C#/.NET 10. Python non è richiesto; Node serve a CI/FULL per il ramo VS Code. Non disabilitare TLS o verifiche delle firme per risolvere problemi di restore.

Conservare dati e backup fuori dalle cartelle delle versioni. Un `--data-dir` relativo cambia significato se cambia la directory di lavoro; per riutilizzare un profilo usare un percorso assoluto.

[Installazione e aggiornamento](INSTALLATION_AND_UPDATE.md) · [comandi e perimetri dei gate](BUILD_AND_TEST.md).
