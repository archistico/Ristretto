# Verifiche Alpha 20.30

**Versione:** 3.9.0-alpha.20.30 · **Data:** 29 dicembre 2026.

- **877 xUnit** passati, sette nuovi: uno sul coordinatore, tre sulla UI headless, tre sull'import YAML ricorsivo.
- **GATE CI: PASS**: 877 xUnit, 32 Node, regressioni C#, CLI e contratto .NET→Node; `native_windows` resta NOT_RUN nel gate, la prova nativa è separata.
- **21/21 casi nativi** di registrazione Windows passati: [ricevute](alpha20-30-native-hotkeys.json). Nessun input, uso di appunti o profilo personale.
- **ZIP estratto in cartella nuova:** gate CI ripetuto con PASS, 521 hash del manifest verificati, nessun `bin`/`obj` iniziale. Dopo la prova è stato aggiornato solo questo rapporto e rigenerato l'archivio.
- Audit vulnerabilità NuGet online: nessun pacchetto vulnerabile nei cinque progetti della solution e nei cinque strumenti, dipendenze transitive incluse. NU1903 su YamlDotNet risolto con la 18.1.2.

**NOT_RUN:** FULL, orchestrazione della vera Desktop.App, tastiera fisica, DPI, render offscreen.
