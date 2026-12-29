# Alpha 20.30 — Cattura hotkey durante i reload

## Operazioni in corso

Prima della 20.30 si poteva premere Registra… mentre un import, un'eliminazione o un ripristino era ancora in corso. Al termine l'operazione svuotava l'editor e la combinazione confermata veniva scritta su una bozza diversa.

Ora la finestra viene disabilitata e la cattura attende la fine delle operazioni già avviate (`MainViewModel.WhenLibraryIdleAsync`). Se lo snippet selezionato non è più lo stesso, la form non si apre e la bozza non cambia. Dopo un salvataggio dello stesso snippet la cattura prosegue normalmente.

## Ripristino delle registrazioni

`HotkeyCaptureCoordinator` ripete il ripristino finché l'ultimo catalogo è applicato. Il controllo finale e la riattivazione delle notifiche avvengono senza cedere il thread UI: un reload viene applicato dal ripristino oppure, se arriva dopo, si applica da solo.

## Conflitti nella bozza

La nota sotto il campo segnala subito una combinazione già usata dal picker o da un altro snippet, anche disabilitato, come fa la regola di salvataggio. È un avviso anticipato: il controllo definitivo resta nella transazione SQLite. Le combinazioni occupate da altre applicazioni sono note solo dopo la registrazione Windows.

## Import YAML

YamlDotNet 18.1.0 è interessato da [GHSA-r5w3-c3gf-w53h](https://github.com/advisories/GHSA-r5w3-c3gf-w53h): una chiave YAML che contiene un alias a sé stessa può esaurire lo stack e terminare il processo. L'import Espanso usa `YamlStream`, quindi era esposto ai file scelti dall'utente. La 18.1.2 corregge il problema; tre test verificano che questi file siano rifiutati.

## Limiti

Il flusso della vera Desktop.App non ha una prova automatica: i test usano il coordinatore, i controlli reali su backend headless e SQLite sintetico. Restano aperti tastiera fisica, focus e DPI nella [matrice Windows](../WINDOWS_QUALIFICATION_PLAN.md). [Verifiche](../../reports/ALPHA20_30_CHECKS.md).
