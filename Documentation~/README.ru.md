<p align="center">
  <a href="../README.md"><img src="./assets/language-en.svg" width="112" height="28" alt="English"></a>
  <a href="./README.ru.md"><img src="./assets/language-ru-active.svg" width="112" height="28" alt="Русский (текущий язык)"></a>
</p>

# Nexus

**Расширяемое окно инструментов для редактора Unity.**

Nexus собирает редакторские инструменты проекта в одном окне. Установите пакет, выберите нужные страницы-плагины и примените изменения разом. Окно редактора и командная строка используют один механизм развёртывания.

## Быстрый старт

1. В **Unity 6.4 или новее** откройте **Window → Package Manager**. Выберите **Install package from git URL** и введите `https://github.com/exerussus/nexus.git`.
2. Откройте **Exerussus → Nexus → Manage**, включите **Logs** и нажмите **Apply**. Nexus развернёт выбранный плагин, а Unity скомпилирует его.
3. Откройте **Exerussus → Nexus → Open**, чтобы перейти к развёрнутой странице. Включать и выключать плагины можно через **Manage**.

## Плагины и файлы проекта

- **Встроенные страницы.** В пакет входят Logs, Workspace, Database, ECS Worlds, Signal Timeline и редактор Salamander. Некоторым страницам нужны дополнительные пакеты Unity.
- **Плагины проекта.** Каждый плагин лежит в папке `<id>/` с `manifest.json` и файлами наподобие `Page.cs.txt`. В манифесте указаны пути развёртывания и при необходимости зависимости от других пакетов.
- **Поиск плагинов.** Nexus проверяет встроенный каталог, пути, добавленные вручную, и папки с маркером `nexus-plugins.json` в ассетах или установленных пакетах. Для поиска по маркеру нажмите **Найти корни плагинов** в Manage.
- **Развёртывание.** Развёрнутые файлы лежат в `Assets/Plugins/NexusStates/`, настройки проекта — в `ProjectSettings/Nexus.json`, а личные настройки и сохранённое состояние плагинов — в `UserSettings/Exerussus.Nexus/`.

## Командная строка

В Windows команды проходят через Nexus Daemon. Включите **CLI** в Manage, убедитесь, что доступен **.NET 10 или новее**, и добавьте `%LOCALAPPDATA%\Exerussus\Nexus\cli` в `PATH`.

```sh
nexus list
nexus --project MyGame status
nexus --project MyGame plugin.list
nexus --project MyGame logs --errors
```

Замените `MyGame` на имя из вывода `nexus list`. Команда `nexus --project MyGame help` покажет доступные команды проекта. Через CLI можно работать со сценами и ассетами, управлять Play Mode, запускать тесты и развёртывать плагины. В справке также описаны файловый канал и Git-команды демона.

## Документация

| Ресурс | Что внутри |
| --- | --- |
| [Справка по Nexus](./reference.ru.md) | Манифесты плагинов, CLI, демон, файловый канал и Git-команды |
| [Встроенные плагины](../Editor/Plugins) | Манифесты и справка по отдельным страницам |
| [История изменений](../CHANGELOG.md) | Описание выпусков |
