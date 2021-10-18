using System.Collections.Generic;
namespace Mirror
{
	public static class Manager
	{
        public static RPGManager RPG;
        public static IMMOManager MMO;

        public static void Init(){
            RPG = Manager.Get(typeof(RPGManager).ToString()) as RPGManager;
            MMO = Manager.Get(typeof(IMMOManager).ToString()) as IMMOManager;
        }

        private static Dictionary<string, IManager> mgrs = new Dictionary<string, IManager>();
        public static void RegisterManager(string key,IManager mgr){
            mgrs.Add(key,mgr);
        }

        public static IManager Get(string key){
            mgrs.TryGetValue(key, out IManager mgr);
            return mgr;
        }
    }
}