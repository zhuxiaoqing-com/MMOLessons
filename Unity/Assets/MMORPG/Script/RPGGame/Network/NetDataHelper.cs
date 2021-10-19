using UnityEngine;
using System.Collections.Generic;
namespace Mirror
{
	public static class NetData
	{
        public static void LoadEquipment(Player player,CharacterInfo chara){
        
            // PlayerEquipment playerEquipment = player.equipment;
            // EquipInfo[] equipDatas = chara.Equipments;

            //playerEquipment.LoadPlayerEquipDatas(equipDatas);
        }
        
        // 第三个参数preview 为true，用于预览这样不用加载背包与技能
        public static GameObject LoadNetPlayer(CharacterInfo row, List<Player> prefabs,bool preview = false)
        {
            // 用表达示根据Class名找出预制体对象
            Debug.Log(row.Class);
            Player prefab = prefabs.Find(p => p.ClassName == row.Class);
            if (prefab != null)
            {
                GameObject go =  RPGManager.Instance.GetItem(FactoryType.GameObject,row.Name,prefab.gameObject);
                Player player = go.GetComponent<Player>();
                go.name = row.Name;
                // SelectableCharacter就能获得选中的角色的CharaId
                player.CharaId                                = row.Id;
                player.nickName                               = row.Name;
                Vector3 position                              = new Vector3(row.X, row.Y, row.Z);
                player.level.current                          = Mathf.Min(row.Level, player.level.max); // limit to max level in case we changed it
                player.experience.current                     = row.Experience;
                //player.skillComponent.skillExperience         = row.SkillExperience;
                player.gold                                   = row.Money;

                // 加载装备数据到角色装备组件中
                LoadEquipment(player,row);

                // 如果是非预览，加载更多组件数据
                if(!preview){
                    //LoadInventory(player,row);
                    //LoadSkills(player,row);
                    //LoadBusf(player,row);
                    // ...
                }
            
                player.health.current = row.Health;
                player.sAbility.current = row.Mana;

                return go;
            }
            else Debug.LogError("no prefab found for class: " + row.Class);
            return null;
        }
    }
}