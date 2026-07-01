# Архитектура 0.8 — сетевой каркас

## Цель

Версия 0.8 отделяет игровую логику смены от конкретного сетевого транспорта. Это нужно, чтобы не привязать проект к неподтверждённому backend до первого реального Unity Play Mode и Windows build.

## Добавлено

- `TransportKind` — выбор backend: loopback или placeholder под Unity Transport;
- `NetworkRuntimeConfig` — runtime-настройки сети с валидацией ограничений MVP 1–6 игроков;
- `TransportFactory` — единая точка создания транспорта;
- `UnityTransportAdapter` — fail-fast placeholder, который не имитирует готовую сеть;
- `NetworkSessionBootstrap` — Unity MonoBehaviour для старта host/client-сессии;
- `NetworkedDocumentSync` — серверная модель ownership документов с защитой от stale sequence.

## Ограничение

Реальный Unity Transport не подключён. Placeholder намеренно выбрасывает исключение, чтобы не создать ложное впечатление готового мультиплеера.

## Следующий технический рубеж

0.9 должен заменить placeholder на реальный backend, добавить spawn игроков и синхронизацию transform/ownership документов в Unity Play Mode.
