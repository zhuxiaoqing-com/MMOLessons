using MMOGame;
public static class BuffHelper
{
    public static int GetBuffIntValue(string name,Buff buff)
    {
        int bonus=0;
        switch(name){
            
            case "healthBonus": 
                bonus = buff.healthBonus;
                break;
            case "manaBonus": 
                bonus = buff.manaBonus;
                break;
            case "rageBonus": 
                bonus = buff.rageBonus;
                break;
            case "energyBonus": 
                bonus = buff.energyBonus;
                break;
            case "endurance": 
                bonus = buff.endurance;
                break;
            case "intellect": 
                bonus = buff.intellect;
                break;
            case "strength": 
                bonus = buff.strength;
                break;
            case "agility": 
                bonus = buff.agility;
                break;
            case "spirit": 
                bonus = buff.spirit;
                break;
            case "physical": 
                bonus = buff.physical;
                break;
            case "magic": 
                bonus = buff.magic;
                break;
            case "armorBonu": 
                bonus = buff.armorBonus;
                break;
            case "damageBonus": 
                bonus = buff.damageBonus;
                break;
            case "magicDefense": 
                bonus = buff.magicDefense;
                break;
            case "physicalDefense": 
                bonus = buff.physicalDefense;
                break;
            case "healthRecovery": 
                bonus = buff.healthRecovery;
                break;
            case "manaRecovery": 
                bonus = buff.manaRecovery;
                break;
            case "rageRecovery": 
                bonus = buff.rageRecovery;
                break;
            case "energyRecovery": 
                bonus = buff.energyRecovery;
                break;
        }

        return bonus;
    }

    public static float GetBuffFloatValue(string name,Buff buff)
    {
        float bonus=0;
        switch(name){
            
            case "magicCritical": 
                bonus = buff.magicCritical;
                break;
            case "magicHitrate": 
                bonus = buff.magicHitrate;
                break;
            case "physicCritical": 
                bonus = buff.physicCritical;
                break;
            case "physicHitrate": 
                bonus = buff.physicHitrate;
                break;
            case "dodgeChanceBonus": 
                bonus = buff.dodgeChanceBonus;
                break;
            case "blockChanceBonus": 
                bonus = buff.blockChanceBonus;
                break;
            case "dpsBonus": 
                bonus = buff.dpsBonus;
                break;
            case "attackRate;": 
                bonus = buff.attackRate;;
                break;
        }
        return bonus;
    }
}