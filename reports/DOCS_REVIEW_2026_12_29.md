# Revisione documentale — 29 dicembre 2026

Baseline del codice: 3.9.0-alpha.20.32, invariata. Nessuna modifica in `src` o `tests`; in DevTools è cambiato solo il percorso di un documento controllato.

- README, indice, stato, handoff e guida GUI riscritti; roadmap, accettazione visuale, build e matrice aggiornate.
- 55 note di singole Alpha e il changelog precedente spostati in `docs/storico`; collegamenti aggiornati, contenuto conservato. I rapporti JSON storici citano ancora i percorsi originali.
- Immagini di libreria e picker rigenerate con `Ristretto.UiReview`: 32 render, dati sintetici, 96 DPI.
- **Difetto trovato:** a 800×510 le etichette dell'editor si sovrappongono ai campi, in italiano e tedesco. Il controllo geometrico riguarda solo i pulsanti e aveva dato PASS. Non corretto in questa revisione: [problemi noti](../docs/CURRENT_STATE.md#problemi-noti).

## Verifiche

- **GATE CI: PASS** nel progetto e da ZIP estratto in cartella nuova: 883 xUnit, 32 Node e controllo di tutti i collegamenti Markdown.
- Laboratorio delle registrazioni native e FULL: **NOT_RUN** in questa revisione; vale l'esito della [20.32](ALPHA20_32_CHECKS.md).
