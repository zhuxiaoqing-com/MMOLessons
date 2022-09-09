using UnityEngine;
using System.Collections.Generic;
namespace MMOGame
{
	public static class NetData
	{
        public static void LoadEquipment(Player player,CharacterInfo chara)
        {
            PlayerEquipment playerEquipment = player.equipment;
            playerEquipment.LoadPlayerEquipDatas(chara.Equipments);
        }

        public static void LoadInventory(Player player,CharacterInfo chara)
        {
            PlayerInventory playerInventory = player.inventory;
            playerInventory.LoadPlayerInventory(chara.Inventory.Items);
        }
        
        public static void LoadNetPlayer(CharacterInfo row, GameObject go)
        {
            WrapPlayer(go,row,false);
        }
        
        public static GameObject LoadNetPlayer(CharacterInfo row, bool isLocal = false)
        {
            // !>>> 在创建go实例之前赋值Player静态属性localName
            // 这样当角色go被创建时，Awake中就可以通过localName来判断是否是本地玩家
            if(isLocal) Player.localName = row.Name;

            List<Player> prefabs = RPGManager.Instance.playerClasses;
            Player prefab = prefabs.Find(p => p.ClassName == row.Class);

            if (prefab != null)
            {
                GameObject go =  RPGManager.Instance.GetItem(FactoryType.GameObject,row.Name,prefab.gameObject);
                WrapPlayer(go,row,true);
                return go;
            }else Debug.LogError("no prefab found for class: " + row.Class);
            return null;
        }

        static void WrapPlayer(GameObject go,CharacterInfo row,bool more = false)
        {
            Player player = go.GetComponent<Player>();
            player.CharaId                                = row.Id;
            player.nickName                               = row.Name;
            player.level.current                          = Mathf.Min(row.Level, player.level.max); 
            player.experience.current                     = row.Experience;
            player.skillComponent.skillExperience         = row.SkillExperience;
            player.gold                                   = row.Money;

            // 加载装备数据到角色装备组件中
            LoadEquipment(player,row);

            // 如果是非预览，加载更多组件数据
            if(more){
                LoadInventory(player,row);
                //LoadSkills(player,row);
                //LoadBusf(player,row);
                // ...
            }
        }
    }
}