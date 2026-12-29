# Verifiche Alpha 20.32

**Versione:** 3.9.0-alpha.20.32 · **Data:** 29 dicembre 2026.

Tre nuovi casi headless con SQLite sintetico: bozza nuova spostata nel gruppo scelto, conferma conservata per uno snippet esistente, ripristino di un backup con lingua, tema e hotkey del picker diversi. Quest'ultimo verifica valori e ordine delle chiamate; la registrazione Windows del picker nella vera Desktop.App non è provata.

[Ricevute native](alpha20-32-native-hotkeys.json)

- **GATE CI: PASS** nel progetto e da ZIP estratto in cartella nuova: 883 xUnit, 32 Node, regressioni C#, CLI e contratto .NET→Node.
- **21/21 casi nativi** di registrazione Windows passati.
- 525 hash del manifest verificati nell'estrazione, nessun `bin`/`obj` iniziale.
- Audit NuGet online: nessun pacchetto vulnerabile nella solution e nei cinque strumenti.
- Dopo la prova è cambiato solo questo rapporto; archivio rigenerato.

**NOT_RUN:** FULL, prova desktop dei nuovi flussi, tastiera fisica e DPI secondo matrice.
