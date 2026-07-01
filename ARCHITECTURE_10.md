# Архитектура 0.10 — Playable Scene Scaffold

## Цель

Перевести проект от чисто сервисной сетевой архитектуры 0.9 к первому Unity-oriented слою вертикального среза: сцена приёмного пункта, HUD-модель, физический документ и smoke-test core loop.

## Добавленные узлы

- `Prototype10ReceptionDeskBootstrap` — MonoBehaviour-вход для сцены `Prototype10_ReceptionDesk`.
- `Prototype10SceneBuilder` — Editor-скрипт для генерации сцены `Assets/Scenes/Prototype10_ReceptionDesk.unity`.
- `ReceptionDeskHudModel` — UI-state модель без жёсткой зависимости от Canvas/TMP.
- `PhysicalDocumentPrefabSpec` — валидируемая спецификация физического документа.
- `Prototype10SmokeTestDriver` — локальная проверка цепочки: роли → документ → snapshot authority → HUD.
- `Prototype10SmokeTests` — EditMode smoke-тесты для 0.10.

## Почему Canvas/TMP пока не жёстко зашит

В текущей среде Unity не запускается, поэтому прямое создание `.prefab`/`.unity` без проверки может дать битые YAML-артефакты. Вместо этого добавлен Editor builder, который создаёт сцену внутри Unity через официальный API.

## Следующий технический шаг

Открыть `UnityScaffold` в Unity LTS и выполнить меню:

`VBMG → Build Prototype 10 Reception Desk Scene`

После этого проверить компиляцию, Play Mode и сохранить реальный `.unity` asset.
