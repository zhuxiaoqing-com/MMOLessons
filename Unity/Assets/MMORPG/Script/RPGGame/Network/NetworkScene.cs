using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.Events;
using MMOGame;
namespace Mirror
{
    /// <summary>
    /// 只进行玩家的初始化 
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

        public static NetworkScene singleton { get; private set; }

        void Awake()
        {
            if (singleton == null) singleton = this;
            state = WorldState.Connected;
            movement = GetComponent<CharacterMovement>();
        }

        public void NetworkMove(Move move)
        {
            Debug.Log("1>>>>>>>>>>>>>>"+move.nSpeed);
            Mgr.MMO.RpcSendMoveToServer(move);
        }

        public void NetworkAttack(UseSkillInfo useSkill)
        {
            // ...
        }

        public void NetworkTarget(uint netId){
            Mgr.MMO.RpcSendTargetToServer(netId);
        }

        // // 状态改变按发送频率发送到服务器
        // public IEnumerator SendMessageToServer()
        // {
        //     Player player = Player.localPlayer;
        //     if (player != null){
        //         while (state == WorldState.Connected)
        //         {
        //             if(nextMove.position!=null){
        //                 //Debug.Log("----move");
        //                 // 调用网络层RpcSendMoveToServer
        //                 Mgr.MMO.RpcSendMoveToServer(nextMove);
        //                 //Debug.Log("1>>>>>>>>>>>>>>"+nextMove.nSpeed);
        //             }

        //             yield return new WaitForSeconds(syncFreq);
        //         }
        //     }
        // }

        // public void StartNetwork(){
        //     StartCoroutine(SendMessageToServer());
        // }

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
