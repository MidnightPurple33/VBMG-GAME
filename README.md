# ВБ МГ: В комплекте — Prototype 0.10

Prototype 0.10 переводит проект от сетевого/service scaffold к первому Unity-oriented playable scene scaffold. Это всё ещё исходный пакет, а не готовая сборка.

## Новое в 0.10

- `Prototype10ReceptionDeskBootstrap` — входная точка сцены приёмного пункта;
- `Prototype10SceneBuilder` — Unity Editor builder для создания `Prototype10_ReceptionDesk.unity`;
- `ReceptionDeskHudModel` — модель HUD без жёсткой зависимости от Canvas/TMP;
- `PhysicalDocumentPrefabSpec` — спецификация физического документа;
- `Prototype10SmokeTestDriver` — сервисный smoke-test core loop;
- `Prototype10SmokeTests` — EditMode-тесты 0.10.

## Как проверить в Unity

1. Открыть папку `UnityScaffold` в Unity LTS.
2. Дождаться импорта.
3. Выполнить меню `VBMG → Build Prototype 10 Reception Desk Scene`.
4. Открыть `Assets/Scenes/Prototype10_ReceptionDesk.unity`.
5. Запустить Play Mode и проверить console log `Prototype10_ReceptionDesk smoke core loop: PASS`.

## Честный статус

Статическая структура проверена. Unity-компиляция, Play Mode, Windows build, реальный Canvas/TMP HUD и сетевой backend в этой среде не подтверждены.
