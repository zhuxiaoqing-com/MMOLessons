using System;
using System.Linq.Expressions;
using UnityEngine;

// 用于实体对象的装备组件基础类,其它类似的还有:
// Skills - PlayerSkills
// Equipment - PlayerEquipment
// Inventory - PlayerInventory

[DisallowMultipleComponent]
public abstract class Equipment : ItemContainer,IAbility,ICombat
{
    /**************************************************************************
    * 获取装备提升生命，蓝，能量，怒气的自动回复属性                              *
    *=========================================================================*/
    public int GetHealthRecoveryBonus() 
    {
        int bonus = 0;
        return bonus+=GetEquipIntBonus("healthRecovery");
    }
    public int GetManaRecoveryBonus() 
    {
        int bonus = 0;
        return bonus+=GetEquipIntBonus("manaRecovery");
    }
    public int GetRageRecoveryBonus() 
    {
        int bonus = 0;
        return bonus+=GetEquipIntBonus("rageRecovery");
    }
    public int GetEnergyRecoveryBonus() 
    {
        int bonus = 0;
        return bonus+=GetEquipIntBonus("energyRecovery");
    }


    /***************************************************************************
    * 获取装备基本能力属性的接口方法                                                *
    *=========================================================================*/
    public int GetHealthBonus(int baseHealth)
    {
        int bonus = 0;
        return bonus += GetEquipIntBonus("healthBonus");;
    }
    public int GetManaBonus(int baseMana)
    {
        int bonus = 0;
        return bonus += GetEquipIntBonus("manaBonus");
    }
    public int GetEnduranceBonus(){
        int bonus = 0;
        return bonus += GetEquipIntBonus("endurance");
    }
    public int GetIntellectBonus(){
        int bonus = 0;
        return bonus+=GetEquipIntBonus("intellect");
    }
    public int GetRageBonus()
    {
        int bonus = 0;
        return bonus+=GetEquipIntBonus("rageBonus");
    }
    public int GetEnergyBonus()
    {
        int bonus = 0;
        return bonus+=GetEquipIntBonus("energyBonus");
    }

    /***************************************************************************
    * 获取装备攻防相关基础属性的接口方法                                             *
    *=========================================================================*/
    public int GetAgilityBonus(){
        int bonus = 0;
        return bonus+=GetEquipIntBonus("agility");
    }
    public int GetStrengthBonus(){
        int bonus = 0;
        return bonus+=GetEquipIntBonus("strength");
    }
    public int GetSpiritBonus(){
        int bonus = 0;
        return bonus+=GetEquipIntBonus("spirit");
    }

    /***************************************************************************
    * 获取装备伤害属性的接口方法                                                   *
    *=========================================================================*/
    /// <summary>秒伤,从武器装备获得的dps值</summary>
    public float GetDpsBonus()
    {
        float bonus = 0;
        return bonus+=GetEquipFloatBonus("dpsBonus");
    }
    /// <summary>从武器装备获得的攻速值</summary>
    public float GetAttackRateBonus()
    {
        float bonus = 0;
        return bonus+=GetEquipFloatBonus("attackRate");
    }
    /// <summary>武器伤害值,当有些技能可以产生武器伤害时可以调用</summary>
    public int GetDamageBonus()
    {
        int bonus = 0;
        return bonus+=GetEquipIntBonus("damageBonus");
    }
    public int GetMagicBonus()
    {
        int bonus = 0;
        return bonus+=GetEquipIntBonus("magic");
    }
    /// 除从秒伤得来的物理伤害外，额外产生的的物理伤害加成</summary>
    public int GetPhysicalBonus()
    {
        int bonus = 0;
        return bonus+=GetEquipIntBonus("physical");
    }

    /***************************************************************************
    * 获取装备防御属性的接口方法                                                   *
    *=========================================================================*/
    /// <summary> 获得装备防御护甲属性值 </summary>
    public int GetArmorBonus()
    {
        int bonus = 0;
        return bonus+=GetEquipIntBonus("armorBonus");
    }
    /// <summary> 获得装备的法术抗性值 </summary>
    public int GetMagicDefenseBonus()
    {
        int bonus = 0;
        return bonus+=GetEquipIntBonus("magicDefense");
    }
     /// <summary> 获得装备的物理抗性值 </summary>
    public int GetPhysicalDefenseBonus()
    {
        int bonus = 0;
        return bonus+=GetEquipIntBonus("physicalDefense");
    }
    /// <summary> 获得装备的闪避机率 </summary>
    public float GetDodgeBonus(){
        float bonus = 0;
        return bonus+=GetEquipFloatBonus("dodgeChanceBonus");
    }
    /// <summary> 获得装备的抵抗伤害比率 </summary>
    public float GetBlockBonus()
    {
        float bonus = 0;
        return bonus+=GetEquipFloatBonus("blockChanceBonus");
    }


    /***************************************************************************
    * 获取装备命中属性的接口方法                                                   *
    *=========================================================================*/
    /// <summary> 获得装备的法术命中 </summary>
    public float GetMagicHitrateBonus()
    {
        float bonus = 0;
        return bonus+=GetEquipFloatBonus("magicHitrate");
    }
    /// <summary> 获得装备的物理命中 </summary>
    public float GetPhysicHitrateBonus()
    {
        float bonus = 0;
        return bonus+=GetEquipFloatBonus("physicHitrate");
    }


    /***************************************************************************
    * 获取装备暴击属性的接口方法                                                   *
    *=========================================================================*/
    /// <summary> 获得装备的法术暴击 </summary>
    public float GetMagicCriticalBonus()
    {
        float bonus = 0;
        return bonus+=GetEquipFloatBonus("magicCritical");
    }
    /// <summary> 获得装备的物理暴击 </summary>
    public float GetPhysicCriticalBonus()
    {
        float bonus = 0;
        return bonus+=GetEquipFloatBonus("physicCritical");
    }


    ////////////////////////////////////////////////////////////////////////////
    // 帮助函数
    /// <summary>查找武器装备的索引,如果没有武器装备，返回-1。</summary>
    public int GetEquippedWeaponIndex()
    {
        // (avoid FindIndex to minimize allocations)
        for (int i = 0; i < slots.Count; ++i)
        {
            ItemSlot slot = slots[i];
            if (slot.amount > 0 && slot.item.data is WeaponItem)
                return i;
        }
        return -1;
    }

    /// <summary>获取当前装备的武器类别，检查技能是否可以用这个武器施放。
    /// 如果没有，则返回 "" </summary>
    public string GetEquippedWeaponCategory()
    {
        int index = GetEquippedWeaponIndex();
        return index != -1 ? ((WeaponItem)slots[index].item.data).category : "";
    }

    private int GetEquipIntBonus(string name){
        int bonus = 0;
        foreach (ItemSlot slot in slots)
            if (slot.amount > 0 && slot.item.CheckDurability())
                bonus += ItemHelper.GetEquipItemIntValue(name,(EquipmentItem)slot.item.data);
        return bonus;
    }
    private float GetEquipFloatBonus(string name){
        float bonus = 0;
        foreach (ItemSlot slot in slots)
            if (slot.amount > 0 && slot.item.CheckDurability())
                bonus += ItemHelper.GetEquipItemFloatValue(name,(EquipmentItem)slot.item.data);
        return bonus;
    }
    
}
