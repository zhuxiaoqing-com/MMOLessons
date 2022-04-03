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
            // SelectableCharacter就能获得选中的角色的CharaId
            player.CharaId                                = row.Id;
            player.nickName                               = row.Name;
            Vector3 position                              = new Vector3(row.X, row.Y, row.Z);
            player.level.current                          = Mathf.Min(row.Level, player.level.max); // limit to max level in case we changed it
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