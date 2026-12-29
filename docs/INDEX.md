# Documentazione — Ristretto

**Aggiornamento:** 29 dicembre 2026 · **Applicazione:** 3.9.0-alpha.20.32.

## Da dove iniziare

| Esigenza | Documento |
| --- | --- |
| Capire il progetto e usarlo | [README](../README.md) |
| Installare, aggiornare e recuperare i dati | [Installazione e aggiornamento](INSTALLATION_AND_UPDATE.md) |
| Sapere cosa funziona e cosa è aperto | [Stato corrente](CURRENT_STATE.md) |
| Vedere i prossimi passi | [Roadmap R1–R8](ROADMAP.md) |
| Sapere cosa è cambiato | [Changelog](../CHANGELOG.md) |
| Compilare e verificare | [Build e test](BUILD_AND_TEST.md) |
| Riprendere lo sviluppo | [Handoff](HANDOFF.md) |
| Consultare le prove | [Rapporti](../reports/README.md) |

## Interfaccia e uso

- [GUI](GUI.md) · [design system](DESIGN_SYSTEM.md) · [anteprime](../design/README.md)
- [Editor e gruppi](EDITOR_AND_GROUPS.md) · [catalogo emoji](EMOJI_CATALOG.md)
- [Verifiche visuali](GUI_VISUAL_ACCEPTANCE.md) · [matrice Windows](WINDOWS_QUALIFICATION_PLAN.md) · [accettazione del picker](R2_PICKER_WINDOWS_ACCEPTANCE.md)

## Dati

- [SQLite](SQLITE_STORAGE.md) e [test](SQLITE_TEST_PLAN.md) · [import e backup](DATA_IMPORT_BACKUP.md)
- [Formato JSON](JSON_PORTABILITY.md) · [Beeftext ed Espanso](IMPORT_BEEFTEXT_ESPANSO.md) · [revisione degli import](IMPORT_REVIEW.md)

## Architettura e dominio

- [Architettura](ARCHITECTURE.md) e [piano di test](ARCHITECTURE_TEST_PLAN.md) · [vertical slice](VERTICAL_SLICES.md) · [runtime desktop](DESKTOP_RUNTIME.md)
- [Modello di dominio](DOMAIN_MODEL.md) · [contratti](DOMAIN_CONTRACTS.md) · [glossario](DOMAIN_GLOSSARY.md) · [test](DOMAIN_TEST_PLAN.md)
- [Decisioni](DECISIONS.md) · [ADR 0001](adr/ADR-0001-VERTICAL-SLICE-BOUNDARIES.md)
- [Visione](PRODUCT_VISION.md) · [requisiti](PRODUCT_REQUIREMENTS.md) · [mappa funzionale F0–F6](FUNCTIONAL_ROADMAP.md)

## Riconoscimento e inserimento

Questi documenti definiscono requisiti e studi: non indicano che ogni adapter sia realizzato o verificato.

- [Motore dei trigger](TRIGGER_ENGINE.md) · [riconoscimento F1](F1_RECOGNITION_ENGINE.md) · [attivazione F1b](F1B_ACTIVATION_POLICY.md) · [test del matcher](MATCHER_TEST_PLAN.md) · [Unicode e IME](UNICODE_IME.md)
- [Ciclo di espansione](EXPANSION_LIFECYCLE.md) · [coordinamento dell'output](OUTPUT_COORDINATION.md) e [test](OUTPUT_TEST_PLAN.md) · [input/output nativo](NATIVE_INPUT_OUTPUT.md)
- [Laboratorio F2a](F2A_WINDOWS_CONTROLLED_LAB.md) · [sostituzione F2b](F2B_CONDITIONAL_REPLACEMENT.md) · [Edit posseduto](F2B_WINDOWS_OWNED_EDIT.md) · [gate F3](F3_ADMISSION_GATE.md) · [spike Windows](WINDOWS_OUTPUT_SPIKE.md)
- [Piattaforme](PLATFORMS.md) · [contratti degli adapter](PLATFORM_ADAPTER_CONTRACTS.md) · [capacità](PLATFORM_CAPABILITY_POLICY.md)

## Qualità e rilascio

- [Strategia di test](TEST_STRATEGY.md) · [pulizia della build](CLEAN_BUILD.md)
- [Benchmark Core](CORE_BENCHMARK.md) · [piano prestazioni](PERFORMANCE_TEST_PLAN.md) · [risorse e durata](PERFORMANCE_RESOURCE_LIFECYCLE.md)
- [Sicurezza e privacy](SECURITY_PRIVACY.md) · [distribuzione](RELEASE_DISTRIBUTION_POLICY.md) · [licenza](OPEN_SOURCE_LICENSE_DECISION.md)

## Storico e ricerca

- [Note delle singole Alpha e changelog precedente](storico/README.md)
- [Concorrenti](../research/COMPETITOR_INDEX.md) · [fonti](../research/SOURCES.md) · [dati di prova](../data/README.md)
