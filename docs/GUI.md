# Interfaccia — Ristretto

Tema chiaro caldo e scuro grafite, gerarchia centrata sul contenuto e dimensioni compatte. Restano aperte le [verifiche manuali](GUI_VISUAL_ACCEPTANCE.md) e la sovrapposizione alla dimensione minima descritta nei [problemi noti](CURRENT_STATE.md#problemi-noti).

## Superfici e comportamento

- **Editor e hotkey:** campo facoltativo con stato della registrazione e conflitti già nella bozza. **Registra…** apre la form che mostra i tasti premuti, con conferma dopo il rilascio, annullamento e rimozione; Tab e Shift+Tab conservano la combinazione. Dettagli: [hotkey](storico/ALPHA20_25_SNIPPET_HOTKEYS.md), [form](storico/ALPHA20_26_HOTKEY_CAPTURE.md), [stile](storico/ALPHA20_29_HOTKEY_STYLE.md).
- **Gruppi e bozze:** un nuovo snippet non salvato segue il gruppo creato o scelto. Per uno snippet esistente modificato viene chiesta conferma.
- **Finestra principale:** gruppi, ricerca/elenco snippet ed editor. Titolo dello snippet in primo piano, trigger su chip sotto il nome, stato contenuto nella larghezza disponibile. Gestisce bozze non salvate, import/export, backup/ripristino, lingua e tema.
- **Picker:** ricerca locale con [indice riutilizzabile e confini Unicode](storico/ALPHA20_3_PICKER_SEARCH.md), selezione da tastiera, [Invio per inserire il risultato selezionato](storico/ALPHA20_22_PICKER_EDITOR_AND_CARET.md) ed Esc per chiudere. Copia è sul relativo pulsante; Inserisci usa la selezione. Hotkey Windows configurabile; inserimento confermato in Blocco note e Notepad++, altri editor ancora da qualificare.
- **Caricamento picker:** messaggio localizzato durante l'attesa; Copia e Inserisci disabilitati fino ai risultati correnti. Indice costruito su worker e letture superate annullate; [verifiche del ViewModel](storico/ALPHA20_3_PICKER_LOADING.md) senza avvio grafico.
- **Comandi appunti picker:** una sola operazione Copia/Inserisci alla volta, con entrambi i pulsanti disabilitati durante l'attesa. Testo fissato al clic e messaggi associati alla sessione/selezione corretta; [verifiche](storico/ALPHA20_3_PICKER_CLIPBOARD.md) senza appunti reali.
- **Import review e dialoghi:** selezione dei singoli elementi, avvisi, conferme e gestione delle bozze. Mantengono metriche proprie e condividono i token cromatici.
- **Tray:** accesso a finestra, picker e uscita; il prodotto resta privo di cattura globale dell'input.

Dimensioni in DIP: principale **980×640**, minimo **800×510**; picker **600×390**, minimo **500×365**. La sidebar principale parte da 226 DIP; l'editor mantiene lo spazio flessibile. [Token e metriche](DESIGN_SYSTEM.md).

## Anteprime

Riferimento grafico: [design/current](../design/current/), rigenerato con la Alpha 20.32. [Provenienza e limiti](../design/README.md).

| Vista | Chiaro | Scuro |
|---|---|---|
| Libreria | [Main](../design/current/main-light-it.png) | [Main](../design/current/main-dark-it.png) |
| Picker | [Picker](../design/current/picker-light-it.png) | [Picker](../design/current/picker-dark-it.png) |
| Minimo, tedesco | [Main](../design/current/main-min-light-de.png) | [Main](../design/current/main-min-dark-de.png) |
| Stati controlli | [Controlli](../design/current/controls-light.png) | [Controlli](../design/current/controls-dark.png) |

`Ristretto.UiReview` carica gli XAML reali con Avalonia/Skia e backend desktop. Usa esclusivamente fixture sintetiche in memoria; non apre la libreria personale, il tray o la clipboard. Produce **32 PNG**: main/picker IT/EN/FR/DE/ES in due temi, minimi IT/DE, picker vuoto e tavole controlli. Controlla i limiti dei pulsanti applicativi visibili. [Registro dei render](../design/current/review.json).

Sono render dei client a **96 DPI**, senza cornice nativa. Le pseudo-classi nelle tavole illustrano hover/pressed/focus; non dimostrano input reale. I contrasti dei token hanno **72 coppie passate**, minimo testuale **4,664:1** nel [CSV](../data/UI_PREVIEW9_CONTRAST.csv); compositing e accessibilità completa richiedono prove ulteriori.

## Riprodurre una revisione

Da una sessione desktop, nella radice del progetto:

```powershell
dotnet run -c Release --project tools/Ristretto.UiReview/Ristretto.UiReview.csproj -- --output .local-cache/ui-review-nuova
```

Usare una cartella nuova. Il tool apre brevemente finestre proprie e termina. I render di lavoro restano nella cache esclusa dai pacchetti; sostituire il riferimento corrente dopo la revisione. Lo script di validazione compila il tool senza eseguirlo.

## Evoluzione

La cronologia è nel [changelog](../CHANGELOG.md) e nello [storico](storico/README.md).
