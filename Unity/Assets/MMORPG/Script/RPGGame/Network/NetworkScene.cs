using System.Collections.Generic;
using MMOGame;
namespace Mirror
{
    /// <summary>
    /// 同步场景中的网络调度组件
    /// </summary>
    public class NetworkScene : NetworkBehaviourNonAlloc
    {

        public static NetworkScene singleton { get; private set; }

        void Awake()
        {
            if (singleton == null) singleton = this;
        }

        public void NetworkMove(Move move)
        {
            Mgr.MMO.RpcSendMoveToServer(move);
        }

        public void NetworkAttack(UseSkillInfo useSkill)
        {
            Mgr.MMO.RpcSendSkillToServer(useSkill.skillId);
        }

        public void NetworkTarget(uint netId){
            Mgr.MMO.RpcSendTargetToServer(netId);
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
                        ItemId = slot.item.itemId,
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
                        ItemId = slot.item.itemId,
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

        public void CharacterSave(Player player,bool more = false)
        {
            if(!player.isLocalPlayer) return;

            if(!more) return;
            SaveInventory(player.inventory);
            SaveEquipment(player.equipment);
            
        }

    }
}
