# Backlog 0.10

## P0

- создать Unity сцену `Prototype10_ReceptionDesk`;
- добавить минимальный prefab игрока с `FirstPersonMotor`, `PlayerInteractor`, камерой и spawn point;
- связать `RoleAssignmentService` с `NetworkSessionBootstrap`;
- добавить Canvas/TMP HUD: таймер, Постук, ошибки, текущая роль, активное правило;
- добавить физический документ prefab и bridge на `DocumentPhysicsAuthorityBridge`;
- подготовить Play Mode smoke-test: старт смены → spawn host → взять документ → принять решение.

## P1

- добавить локальный replay JSON writer на базе `SessionAnalyticsRecorder`;
- добавить visitor spawn queue без NavMesh;
- добавить экран аудита смены;
- добавить настройки доступности в runtime bootstrap.

## P2

- заменить loopback на выбранный сетевой backend;
- добавить reconnect snapshot;
- добавить proximity voice stub;
- добавить Steam lobby abstraction.
