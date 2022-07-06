using UnityEngine;
using System.Collections.Generic;
namespace MMOGame
{
	public static class NetData
	{
        
        public static void LoadNetPlayer(CharacterInfo row, GameObject go,bool more = false)
        {
            WrapPlayer(go,row,more);
        }
        
        public static GameObject LoadNetPlayer(CharacterInfo row, bool more = false)
        {
            List<Player> prefabs = RPGManager.Instance.playerClasses;
            Player prefab = prefabs.Find(p => p.ClassName == row.Class);

            if (prefab != null)
            {
                GameObject go =  RPGManager.Instance.GetItem(FactoryType.GameObject,row.Name,prefab.gameObject);
                go.name = row.Name;
                WrapPlayer(go,row,more);
                return go;
            }else Debug.LogError("no prefab found for class: " + row.Class);
            return null;
        }

        static void WrapPlayer(GameObject go,CharacterInfo row,bool more = false)
        {
            Player player = go.GetComponent<Player>();
            player.CharaId                                = row.Id;
            player.nickName                               = row.Name;
            Vector3 position                              = new Vector3(row.X, row.Y, row.Z);
            player.gold                                   = row.Money;

        }
    }
}