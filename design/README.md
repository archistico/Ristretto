# Anteprime dell'interfaccia

| Cartella | Contenuto | Versione |
| --- | --- | --- |
| [current](current/) | 32 PNG di libreria, picker e controlli, con [registro](current/review.json) | Alpha 20.32 |
| [hotkey-capture-20-29](hotkey-capture-20-29/) | Form Registra hotkey: [chiaro](hotkey-capture-20-29/light-it.png) e [scuro](hotkey-capture-20-29/dark-it.png) | Alpha 20.29; form invariata nella 20.32 |

Sono render Avalonia/Skia dei controlli reali a 96 DPI, con dati sintetici in memoria: cinque lingue, due temi, dimensioni minime in italiano e tedesco, picker vuoto e stati dei controlli. Non sono screenshot del desktop né prove di tastiera o DPI.

Nel picker **Inserisci** è disabilitato perché durante il render non c'è un'applicazione di destinazione. I render minimi della libreria mostrano una [sovrapposizione nota](../docs/CURRENT_STATE.md#problemi-noti).

[Come rigenerarle](../docs/GUI.md#riprodurre-una-revisione). Per la sola form aggiungere `--hotkey-only`: produce 80 PNG senza aprire finestre. Usare sempre una cartella nuova in `.local-cache`. Le immagini della Preview 9, Alpha 7, restano nella cronologia Git.
