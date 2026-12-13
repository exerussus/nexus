using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

namespace Exerussus.Nexus.Core
{
    /// <summary>
    /// Реестр живых хостов. Выключение плагина инициируется в окне управления и
    /// доходит до файловых операций, а живой инстанс страницы держит рабочее окно —
    /// этот реестр их соединяет, чтобы при выключении честно отработали CanClose
    /// (вето) и OnPrePack (сброс данных перед упаковкой). Явный владелец — модуль
    /// Core; хосты регистрируются в конструкторе и снимаются в Dispose.
    /// </summary>
    [NoAutoStaticsCleanup]
    public static class PageHostRegistry
    {
        private static readonly List<PageHost> Hosts = new List<PageHost>();

        internal static void Register(PageHost host)
        {
            if (!Hosts.Contains(host)) Hosts.Add(host);
        }

        internal static void Unregister(PageHost host) => Hosts.Remove(host);

        /// <summary>Можно ли выключать id: false, если хоть один хост держит не готовую страницу.</summary>
        public static bool CanClose(string id)
        {
            foreach (var h in Hosts.ToArray())
                if (!h.CanClose(id)) return false;
            return true;
        }

        /// <summary>Упала ли страница id хоть в одном открытом окне (сбой в песочнице хоста).</summary>
        public static bool IsFaulted(string id)
        {
            foreach (var h in Hosts)
                if (h.IsFaulted(id)) return true;
            return false;
        }

        /// <summary>Текст сбоя страницы id (первый найденный) или null.</summary>
        public static string ErrorOf(string id)
        {
            foreach (var h in Hosts)
                if (h.IsFaulted(id)) return h.ErrorOf(id);
            return null;
        }

        /// <summary>Дать всем хостам id свернуть страницу и сбросить данные перед упаковкой.</summary>
        public static void PrePack(string id)
        {
            foreach (var h in Hosts.ToArray())
                h.PrePack(id);
        }
    }
}
