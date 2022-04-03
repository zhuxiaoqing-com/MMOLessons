using ET;
namespace MMOGame
{
    /// <summary>
    /// 用户信息
    /// </summary>
    public class InventoryInfo : Data
    {
        public long CharaId {get; set;}

        public int Gold {get; set;}

        public int SlotNum {get; set;}

        // 装备
        public ItemInfo[] Items {get; set; }

    }
}