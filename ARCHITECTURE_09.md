# Архитектура 0.9 — вертикальный сетевой слой без реального backend

## Цель

Версия 0.9 закрывает следующий незавершённый этап после transport scaffold 0.8: подготовка систем, которые нужны для реального сетевого прототипа, но без ложного заявления о готовом мультиплеере.

## Добавленные подсистемы

### 1. Player spawn и распределение ролей

Файлы:

- `NetworkPlayerState.cs`;
- `PlayerSpawnPoint.cs`;
- `RoleAssignmentService.cs`.

Сервис не зависит от Unity-сцены и проверяет:

- уникальность роли в рамках текущей смены;
- защиту от stale sequence;
- освобождение роли при отключении клиента.

### 2. Репликация физических документов

Файлы:

- `NetworkedDocumentTransformState.cs`;
- `DocumentPhysicsAuthorityBridge.cs`.

Это промежуточный слой между host-authoritative ownership из 0.8 и будущей Rigidbody/Transform-синхронизацией Unity. Он принимает только более новые host snapshots и отбрасывает устаревшие состояния.

### 3. Базовая аналитика сессии

Файлы:

- `SessionAnalyticsEvent.cs`;
- `SessionAnalyticsRecorder.cs`.

Система предназначена для локального JSON/replay журнала: решения, фазы смены, ошибки, кризисы, команды и время с начала смены.

### 4. Доступность

Файл:

- `AccessibilitySettingsState.cs`.

Добавлен минимальный state для будущего меню настроек: масштаб интерфейса, субтитры, тряска камеры, вспышки, голосовой ввод, упрощённая физика.

## Проверки

Добавлен `Prototype09SystemsTests.cs` с проверками:

- запрет дублирования ролей;
- освобождение роли после disconnect;
- отбрасывание stale transform snapshot;
- clamp accessibility-настроек;
- запись analytics events.

## Ограничения

- Unity-компиляция в среде не запускалась;
- реальный Unity Netcode/FishNet backend не подключён;
- сетевой spawn пока data/service-level, без prefab instantiation;
- физика документов не подтверждена Play Mode;
- Windows build не создан.
