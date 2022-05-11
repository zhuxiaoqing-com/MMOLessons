using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.Events;
using MMOGame;
namespace Mirror
{
    /// <summary>
    /// 同步场景中的网络调度组件
    /// </summary>
    public class NetworkScene : NetworkBehaviour
    {
        public static float syncFreq = 0.1f;
        WorldState _s = WorldState.Idle;
        public WorldState state
        {
            get { return _s; }
            set { if (_s != WorldState.Closed) _s = value; }
        }

        CharacterMovement _movement;
        public CharacterMovement movement { 
            get { return _movement; }
            set { _movement = value; }
        }

        UseSkillInfo currentSkill;
        UseSkillInfo pendingSkill;

        public static NetworkScene singleton { get; private set; }

        void Awake()
        {
            if (singleton == null) singleton = this;
            state = WorldState.Connected;
            movement = GetComponent<CharacterMovement>();
        }

        Move targetMove;
        public void NetworkMove(Move move)
        {
            targetMove = move;
            
            Mgr.MMO.RpcSendMoveToServer(move);
        }

        public void NetworkAttack(UseSkillInfo useSkill)
        {
            // 挂起技能存在，并且没有发送
            if(AcceptableSkill(pendingSkill)) 
                return;

            // 当前技能存在，并且没有发送
            if(AcceptableSkill(currentSkill)){
                pendingSkill = useSkill;
                return;
            }

            currentSkill = useSkill;

            Mgr.MMO.RpcSendSkillToServer(useSkill.skillId);
        }

        public void NetworkTarget(uint netId){
            Mgr.MMO.RpcSendTargetToServer(netId);
        }

        // 前端数据发送二档频率（可更低的客户端发送频率），此档频率可以不用，这样就用LSF的频率同步
        public void StartNetwork(){
            // StartCoroutine(SendMessageToServer());
        }
        public IEnumerator SendMessageToServer()
        {
            while (state == WorldState.Connected)
            {
                if(targetMove.position!=null){
                    // 调用网络层RpcSendMoveToServer
                    Mgr.MMO.RpcSendMoveToServer(targetMove);
                    //Debug.Log("1>>>>>>>>>>>>>>"+targetMove.nSpeed);
                }

                if(AcceptableSkill(currentSkill)){
                    Mgr.MMO.RpcSendSkillToServer(currentSkill.skillId);
                    currentSkill.send = true;
                    currentSkill.skillId = 0;
                }else if(AcceptableSkill(pendingSkill)){
                    Mgr.MMO.RpcSendSkillToServer(pendingSkill.skillId);
                    pendingSkill.send = true;
                    pendingSkill.skillId = 0;
                }

                yield return new WaitForSeconds(syncFreq);
            }
        }

        // 过于过快速的连发同一技能并不能得到支持
        bool AcceptableSkill(UseSkillInfo useSkill){
            if(useSkill.skillId>0 && !useSkill.send) 
                return true;
            else return false;
        }

        public void CharacterSave(Player player,bool more = false)
        {
            if(!player.isLocalPlayer) return;

            if(!more) return;
            SaveInventory(player.inventory);
            SaveEquipment(player.equipment);
            
        }

        public void SaveEquipment(PlayerEquipment equipment)
        {
            List<ItemInfo> list = new List<ItemInfo>();
            for (int i = 0; i < equipment.slots.Count; ++i)
            {
                ItemSlot slot = equipment.slots[i];
                EquipSlotInfo slotInfo = equipment.slotInfos[i];
                if (slot.amount > 0) 
                {
                    ItemInfo itemInfo = new ItemInfo{
                        ItemId = slot.item.id,
                        Name = slot.item.data.itemName,
                        CatType = slotInfo.CatType,
                        Amount = slot.amount,
                        Durability = slot.item.durability
                    };
                    list.Add(itemInfo);
                }
            }

            // server send save equipment
            Mgr.MMO.SaveCharacterEquipment(list.ToArray(),equipment.player.CharaId);
        }

        public void SaveInventory(PlayerInventory inventory)
        {
            List<ItemInfo> list = new List<ItemInfo>();
            for (int i = 0; i < inventory.slots.Count; ++i)
            {
                ItemSlot slot = inventory.slots[i];
                
                if (slot.amount > 0) 
                {
                    ItemInfo itemInfo = new ItemInfo{
                        ItemId = slot.item.id,
                        Name = slot.item.data.itemName,
                        Amount = slot.amount,
                        Durability = slot.item.durability,
                        Index = i+1
                    };
                    list.Add(itemInfo);
                }
            }

            // server send save inventory
            Mgr.MMO.SaveCharatcerInventory(list.ToArray(),inventory.player.CharaId);
        }

    }
}
