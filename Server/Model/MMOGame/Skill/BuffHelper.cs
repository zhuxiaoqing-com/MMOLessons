using MMOGame;
public static class BuffHelper
{
    public static int GetBuffIntValue(ItemValueType type,Buff buff)
    {
        int bonus=0;
        switch(type){
            
            case ItemValueType.Health: 
                bonus = buff.Health;
                break;
            case ItemValueType.Mana: 
                bonus = buff.Mana;
                break;
            case ItemValueType.Rage: 
                bonus = buff.Rage;
                break;
            case ItemValueType.Energy: 
                bonus = buff.Energy;
                break;
            case ItemValueType.Endurance: 
                bonus = buff.Endurance;
                break;
            case ItemValueType.Intellect: 
                bonus = buff.Intellect;
                break;
            case ItemValueType.Strength: 
                bonus = buff.Strength;
                break;
            case ItemValueType.Agility: 
                bonus = buff.Agility;
                break;
            case ItemValueType.Spirit: 
                bonus = buff.Spirit;
                break;
            case ItemValueType.physical: 
                bonus = buff.physical;
                break;
            case ItemValueType.magic: 
                bonus = buff.magic;
                break;
            case ItemValueType.armor: 
                bonus = buff.armor;
                break;
            case ItemValueType.damage: 
                bonus = buff.damage;
                break;
            case ItemValueType.magicDefense: 
                bonus = buff.magicDefense;
                break;
            case ItemValueType.physicalDefense: 
                bonus = buff.physicalDefense;
                break;
            case ItemValueType.healthRecovery: 
                bonus = buff.healthRecovery;
                break;
            case ItemValueType.manaRecovery: 
                bonus = buff.manaRecovery;
                break;
            case ItemValueType.rageRecovery: 
                bonus = buff.rageRecovery;
                break;
            case ItemValueType.energyRecovery: 
                bonus = buff.energyRecovery;
                break;
        }

        return bonus;
    }

    public static float GetBuffFloatValue(ItemValueType type,Buff buff)
    {
        float bonus=0;
        switch(type){
            
            case ItemValueType.magicCritical: 
                bonus = buff.magicCritical;
                break;
            case ItemValueType.magicHitrate: 
                bonus = buff.magicHitrate;
                break;
            case ItemValueType.physicCritical: 
                bonus = buff.physicCritical;
                break;
            case ItemValueType.physicHitrate: 
                bonus = buff.physicHitrate;
                break;
            case ItemValueType.dodgeChance: 
                bonus = buff.dodgeChance;
                break;
            case ItemValueType.blockChance: 
                bonus = buff.blockChance;
                break;
            case ItemValueType.dps: 
                bonus = buff.dps;
                break;
            case ItemValueType.attackRate: 
                bonus = buff.attackRate;;
                break;
        }
        return bonus;
    }
}