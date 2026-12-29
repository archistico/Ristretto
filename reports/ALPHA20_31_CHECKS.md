# Verifiche Alpha 20.31

**Versione:** 3.9.0-alpha.20.31 · **Data:** 29 dicembre 2026.

Creazione di un gruppo con una bozza aperta: tre nuovi casi con la finestra reale su backend headless e SQLite sintetico. Coperti libreria senza gruppi, libreria con un altro gruppo, nome rifiutato, salvataggio nel gruppo creato e conferma per uno snippet esistente.

[Ricevute native](alpha20-31-native-hotkeys.json)

- **GATE CI: PASS** nel progetto e da ZIP estratto in cartella nuova: 880 xUnit, 32 Node, regressioni C#, CLI e contratto .NET→Node. Nel primo tentativo locale i controlli statici hanno segnalato le ricevute native non ancora generate; gate ripetuto dopo averle prodotte.
- **21/21 casi nativi** di registrazione Windows passati.
- Audit NuGet online: nessun pacchetto vulnerabile nella solution e nei cinque strumenti.
- Nell'archivio di prova le ricevute native erano un segnaposto. Dopo la prova sono cambiati solo rapporto e ricevute; sorgenti identici e archivio rigenerato.

**Conferma dell'utente sulla 20.30:** snippet creato e inserito in Notepad++ tramite hotkey. **NOT_RUN:** FULL, prova desktop della nuova creazione gruppo, tastiera fisica e DPI secondo matrice.
