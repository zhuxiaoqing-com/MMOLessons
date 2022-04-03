using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.Events;
using MMOGame;
namespace Mirror
{
    /// <summary>
    /// 客户端场景中向网络同步调度组件
    /// </summary>
    public class NetworkScene : NetworkBehaviour
    {
        public static float syncFreq = 0.1f;

        WorldState _s = WorldState.Idle;

        Move nextMove;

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
            nextMove = move;
            // 跳跃速度暂不考虑
        }

        public void NetworkAttack(UseSkillInfo useSkill)
        {
            
        }

        /// <summary>
        /// Send the target to the server
        /// </summary>
        /// <param name="netId">The network ID of the target.</param>
        public void NetworkTarget(uint netId){
            Mgr.MMO.RpcSendTargetToServer(netId);
        }

        public void StartNetwork(){
            
        }


        public void CharacterSave(Player player,bool more = false)
        {
            if(!player.isLocalPlayer) return;

            if(!more) return;
            SaveInventory(player.inventory);
            SaveEquipment(player.equipment);
            // SaveSkills(player.skills);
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

        public void SaveSkills(PlayerSkills skills)
        {

        }

    }
}
