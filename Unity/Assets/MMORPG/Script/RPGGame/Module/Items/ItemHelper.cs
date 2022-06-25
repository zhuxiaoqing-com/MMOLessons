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
    public static int GetItemIntValue(ItemValueType type,Item item)
    {
        int bonus=0;
        switch(type){
            
            case ItemValueType.Health: 
                bonus = item.itemValue.Health;
                break;
            case ItemValueType.Mana: 
                bonus = item.itemValue.Mana;
                break;
            case ItemValueType.Rage: 
                bonus = item.itemValue.Rage;
                break;
            case ItemValueType.Energy: 
                bonus = item.itemValue.Energy;
                break;
            case ItemValueType.Experience: 
                bonus = item.itemValue.Experience;
                break;
            case ItemValueType.Endurance: 
                bonus = item.itemValue.Endurance;
                break;
            case ItemValueType.Intellect: 
                bonus = item.itemValue.Intellect;
                break;
            case ItemValueType.Strength: 
                bonus = item.itemValue.Strength;
                break;
            case ItemValueType.Agility: 
                bonus = item.itemValue.Agility;
                break;
            case ItemValueType.Spirit: 
                bonus = item.itemValue.Spirit;
                break;
            case ItemValueType.physical: 
                bonus = item.itemValue.physical;
                break;
            case ItemValueType.magic: 
                bonus = item.itemValue.magic;
                break;
            case ItemValueType.armor: 
                bonus = item.itemValue.armor;
                break;
            case ItemValueType.damage: 
                bonus = item.itemValue.damage;
                break;
            case ItemValueType.magicDefense: 
                bonus = item.itemValue.magicDefense;
                break;
            case ItemValueType.physicalDefense: 
                bonus = item.itemValue.physicalDefense;
                break;
            case ItemValueType.healthRecovery: 
                bonus = item.itemValue.healthRecovery;
                break;
            case ItemValueType.manaRecovery: 
                bonus = item.itemValue.manaRecovery;
                break;
            case ItemValueType.rageRecovery: 
                bonus = item.itemValue.rageRecovery;
                break;
            case ItemValueType.energyRecovery: 
                bonus = item.itemValue.energyRecovery;
                break;
        }

        return bonus;
    }

    public static float GetItemFloatValue(ItemValueType type,Item item)
    {
        float bonus=0;
        switch(type){
            
            case ItemValueType.magicCritical: 
                bonus = item.itemValue.magicCritical;
                break;
            case ItemValueType.magicHitrate: 
                bonus = item.itemValue.magicHitrate;
                break;
            case ItemValueType.physicCritical: 
                bonus = item.itemValue.physicCritical;
                break;
            case ItemValueType.physicHitrate: 
                bonus = item.itemValue.physicHitrate;
                break;
            case ItemValueType.dodgeChance: 
                bonus = item.itemValue.dodgeChance;
                break;
            case ItemValueType.blockChance: 
                bonus = item.itemValue.blockChance;
                break;
            case ItemValueType.dps: 
                bonus = item.itemValue.dps;
                break;
            case ItemValueType.attackRate: 
                bonus = item.itemValue.attackRate;;
                break;
        }
        return bonus;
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