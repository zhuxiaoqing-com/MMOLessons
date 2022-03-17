using MMOGame;
public static class ItemHelper
{
    public static int GetEquipItemIntValue(string name,EquipmentItem item)
    {
        int bonus=0;
        switch(name){
            
            case "healthBonus": 
                bonus = item.healthBonus;
                break;
            case "manaBonus": 
                bonus = item.manaBonus;
                break;
            case "rageBonus": 
                bonus = item.rageBonus;
                break;
            case "energyBonus": 
                bonus = item.energyBonus;
                break;
            case "endurance": 
                bonus = item.endurance;
                break;
            case "intellect": 
                bonus = item.intellect;
                break;
            case "strength": 
                bonus = item.strength;
                break;
            case "agility": 
                bonus = item.agility;
                break;
            case "spirit": 
                bonus = item.spirit;
                break;
            case "physical": 
                bonus = item.physical;
                break;
            case "magic": 
                bonus = item.magic;
                break;
            case "armorBonu": 
                bonus = item.armorBonus;
                break;
            case "damageBonus": 
                bonus = item.damageBonus;
                break;
            case "magicDefense": 
                bonus = item.magicDefense;
                break;
            case "physicalDefense": 
                bonus = item.physicalDefense;
                break;
            case "healthRecovery": 
                bonus = item.healthRecovery;
                break;
            case "manaRecovery": 
                bonus = item.manaRecovery;
                break;
            case "rageRecovery": 
                bonus = item.rageRecovery;
                break;
            case "energyRecovery": 
                bonus = item.energyRecovery;
                break;
        }

        return bonus;
    }

    public static float GetEquipItemFloatValue(string name,EquipmentItem item)
    {
        float bonus=0;
        switch(name){
            
            case "magicCritical": 
                bonus = item.magicCritical;
                break;
            case "magicHitrate": 
                bonus = item.magicHitrate;
                break;
            case "physicCritical": 
                bonus = item.physicCritical;
                break;
            case "physicHitrate": 
                bonus = item.physicHitrate;
                break;
            case "dodgeChanceBonus": 
                bonus = item.dodgeChanceBonus;
                break;
            case "blockChanceBonus": 
                bonus = item.blockChanceBonus;
                break;
            case "dpsBonus": 
                bonus = item.dpsBonus;
                break;
            case "attackRate;": 
                bonus = item.attackRate;;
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

    // 设置指定部位装备属性
    public static void SetEquipAttribute(ItemSC itemSC,EquipInfo data){
        EquipmentItem item = itemSC.item as EquipmentItem;
        if (data.Endurance>0) item.endurance = data.Endurance;
        if (data.Intellect>0) item.intellect = data.Intellect;
        if (data.Agility>0) item.agility = data.Agility;
        if (data.Strength>0) item.strength = data.Strength;
        if (data.Spirit>0) item.spirit  = data.Spirit;
        // ...
    }
}