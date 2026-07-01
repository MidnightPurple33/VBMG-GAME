# ВБ МГ: В комплекте — Prototype 0.9

Prototype 0.9 — Unity-ready архитектурный пакет с сетевым каркасом. Версия развивает 0.7: единый цикл смены, роли, правила, кризисы, аудит и host-authoritative модель дополнены transport layer, runtime-конфигом сети и моделью синхронизации ownership документов.

## Запуск

1. Открыть `UnityScaffold` в Unity LTS.
2. Дождаться импорта пакетов.
3. Выполнить `VBMG → Build Prototype 0.7 Scene` для текущей кодогенерируемой сцены 0.7.
4. Открыть `Assets/Scenes/VBMG_Prototype_07.unity`.
5. Запустить Play Mode.

## Новое в 0.9

- `TransportKind.cs` — выбор transport backend;
- `NetworkRuntimeConfig.cs` — настройки сети и ограничения MVP;
- `TransportFactory.cs` — единая точка создания транспорта;
- `UnityTransportAdapter.cs` — fail-fast placeholder под Unity Transport / Netcode;
- `NetworkSessionBootstrap.cs` — старт host/client в Unity;
- `NetworkedDocumentSync.cs` — ownership документов с защитой от stale sequence;
- `Prototype08NetworkTests.cs` — EditMode-тесты сетевого каркаса.

## Основные файлы 0.7, сохранённые в базе

- `ShiftDirector.cs` — жизненный цикл смены;
- `RuleDeck.cs` — активные правила;
- `VisitorCaseFactory.cs` — воспроизводимые дела;
- `IncidentDirector.cs` — кризисы;
- `AuthoritativeShiftServer.cs` — серверная проверка команд;
- `DocumentLockService.cs` — ownership документов;
- `Prototype07Bootstrap.cs` — кодогенерируемая сцена;
- `BALANCE_REPORT_07.json` — результаты 4000 симуляций.

## Честный статус

Проект статически проверен, но не скомпилирован в Unity в текущей среде. ZIP является исходным Unity-ready пакетом, а не готовой Windows-игрой. Реальный сетевой backend, Windows build, Play Mode и Steam-интеграция не подтверждены.


## Дополнительно в 0.9

- `RoleAssignmentService` — назначение ролей и освобождение роли при disconnect;
- `NetworkPlayerState` и `PlayerSpawnPoint` — подготовка player spawn;
- `NetworkedDocumentTransformState` и `DocumentPhysicsAuthorityBridge` — host snapshots для будущей физической репликации документов;
- `SessionAnalyticsRecorder` — локальный журнал событий смены;
- `AccessibilitySettingsState` — state базовых настроек доступности;
- `Prototype09SystemsTests` — проверки новых сервисов.
