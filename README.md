<p align="center">
  <a href="./README.md"><img src="./Documentation~/assets/language-en-active.svg" width="112" height="28" alt="English (current language)"></a>
  <a href="./Documentation~/README.ru.md"><img src="./Documentation~/assets/language-ru.svg" width="112" height="28" alt="Русский"></a>
</p>

# Nexus

**An extensible tool hub for the Unity Editor.**

Nexus gives a Unity project one place to manage editor tools. Install the package, choose which plugin pages your project needs, and apply them together. The editor window and command line share the same deployment workflow.

## Quick start

1. Open **Window → Package Manager** in **Unity 6.4 or later**. Choose **Install package from git URL** and enter `https://github.com/exerussus/nexus.git`.
2. Open **Exerussus → Nexus → Manage**, enable **Logs**, and click **Apply**. Nexus deploys the selected plugin and Unity compiles it.
3. Open **Exerussus → Nexus → Open** to use the deployed page. Use **Manage** whenever you want to enable or disable more plugins.

## Plugins and project files

- **Built-in pages.** Available tools include Logs, Workspace, Database, ECS Worlds, Signal Timeline, and the Salamander editor. Some pages require additional Unity packages.
- **Project plugins.** Each plugin lives in an `<id>/` directory with `manifest.json` and files such as `Page.cs.txt`. The manifest maps those files to their deployed paths and can declare required packages.
- **Plugin discovery.** Nexus checks its built-in catalog, manually added roots, and roots marked with `nexus-plugins.json` in assets or installed packages. Run **Найти корни плагинов** in Manage to discover marked roots.
- **Deployment.** Deployed files live under `Assets/Plugins/NexusStates/`. Project settings live in `ProjectSettings/Nexus.json`, and personal preferences and preserved plugin state live under `UserSettings/Exerussus.Nexus/`.

## Command line

The Windows CLI sends commands through Nexus Daemon. Enable **CLI** in Manage, make sure **.NET 10 or later** is available, and add `%LOCALAPPDATA%\Exerussus\Nexus\cli` to your `PATH`.

```sh
nexus list
nexus --project MyGame status
nexus --project MyGame plugin.list
nexus --project MyGame logs --errors
```

Use the project name from `nexus list` in place of `MyGame`. Run `nexus --project MyGame help` for commands available in that project. The command catalog includes scene and asset operations, Play mode, tests, and plugin deployment. The reference also covers the file channel and the daemon’s Git commands.

## Documentation

| Resource | What it covers |
| --- | --- |
| [Nexus reference](./Documentation~/reference.ru.md) | Plugin manifests, CLI, daemon, file channel, and Git commands (in Russian) |
| [Built-in plugins](./Editor/Plugins) | Plugin manifests and individual page guides |
| [Changelog](./CHANGELOG.md) | Release notes (in Russian) |
