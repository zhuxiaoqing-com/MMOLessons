using MMOGame;
public static class ItemHelper
{
    public static void UseItem(Player player,ItemValue itemValue)
    {
        // 一次性增加 health/mana/etc.
        foreach(BaseAbility ability in player.abilitys){
            switch(ability){
                case Health health:
                    health.current += itemValue.Health;
                break;
                case Mana mana:
                    mana.current += itemValue.Mana;
                break;
                case Rage rage:
                    rage.current += itemValue.Rage;
                break;
                case Energy energy:
                    energy.current += itemValue.Energy;
                break;
            }
        }

        // 一次性经验值增加
        player.experience.current += itemValue.Experience;
        
        // 创建一个时效buff技能来实现药剂使用效果
        // ...
    }
    
    public static EquipSlotInfo[] InitEquipSlotInfo(){
        EquipSlotInfo[] datas = new EquipSlotInfo[]{
            new EquipSlotInfo(){
                CatType = "Head",catName = "头部"
            },
            new EquipSlotInfo(){
                CatType = "Amulet",catName = "颈部"
            },
            new EquipSlotInfo(){
                CatType = "Shoulder",catName = "肩部"
            },
            new EquipSlotInfo(){
                CatType = "Chest",catName = "胸部"
            },
            new EquipSlotInfo(){
                CatType = "Cloak",catName = "披风"
            },
            new EquipSlotInfo(){
                CatType = "Belt",catName = "腰带"
            },
            new EquipSlotInfo(){
                CatType = "Wrist",catName = "护腕"
            },
            new EquipSlotInfo(){
                CatType = "Glove",catName = "护手"
            },
            new EquipSlotInfo(){
                CatType = "Leg",catName = "腿部"
            },
            new EquipSlotInfo(){
                CatType = "Foot",catName = "脚部"
            },
            new EquipSlotInfo(){
                CatType = "Ring0",catName = "戒指"
            },
            new EquipSlotInfo(){
                CatType = "Ring1",catName = "戒指"
            },
            new EquipSlotInfo(){
                CatType = "Weapon",catName = "主手"
            },
            new EquipSlotInfo(){
                CatType = "Offhand",catName = "副手"
            },
            new EquipSlotInfo(){
                CatType = "Ammo",catName = "弹药"
            },
        };
        return datas;
    }

}