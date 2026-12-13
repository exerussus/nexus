using System;
using Exerussus.Nexus.Abstractions;
using UnityEditor;
using UnityEditor.PackageManager;

namespace Exerussus.Nexus.Core
{
    /// <summary>
    /// Повторный поиск корней плагинов, когда меняется набор пакетов (добавлен, обновлён, удалён):
    /// плагин, который приехал внутри пакета (например страница App в AppCore), находится сам,
    /// без кнопки «Найти корни плагинов».
    /// </summary>
    /// <remarks>
    /// Фоновых проходов нет: поиск идёт только по событию Package Manager, то есть при реальной смене
    /// пакетов, и это тот же <see cref="PluginRootScanner.Scan"/>, что у кнопки. Конфиг пишется, только
    /// если список корней изменился. Без состояния.
    /// </remarks>
    [InitializeOnLoad]
    internal static class PluginRootAutoScan
    {
        static PluginRootAutoScan()
        {
            Events.registeredPackages -= OnRegistered;
            Events.registeredPackages += OnRegistered;
        }

        private static void OnRegistered(PackageRegistrationEventArgs args)
        {
            if (args == null || args.added.Count + args.changedTo.Count + args.removed.Count == 0) return;

            // После регистрации AssetDatabase ещё может доимпортировать пакет — ищем на следующем тике.
            EditorApplication.delayCall += Scan;
        }

        private static void Scan()
        {
            try
            {
                var result = PluginRootScanner.Scan();
                if (result.ConfigChanged)
                    UnityEngine.Debug.Log("[Nexus] Пакеты изменились, корни плагинов обновлены. " + result.Summary());
            }
            catch (Exception ex)
            {
                NexusDiagnostics.Error("Корни плагинов: поиск после смены пакетов", ex);
            }
        }
    }
}
