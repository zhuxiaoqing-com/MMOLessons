using UnityEngine;
using UnityEngine.UI;

// 背包UI组件
public partial class UIInventory : MonoBehaviour
{
    public static UIInventory singleton;
    public KeyCode hotKey = KeyCode.I;
    public GameObject panel;
    public UIInventorySlot slotPrefab;
    public Transform content;
    public Text goldText;

    [Header("Durability Colors")]
    public Color brokenDurabilityColor = Color.red;
    public Color lowDurabilityColor = Color.magenta;
    [Range(0.01f, 0.99f)] public float lowDurabilityThreshold = 0.1f;

    public UIInventory()
    {
        if (singleton == null) singleton = this;
    }

    void Update()
    {
        Player player = Player.localPlayer;
        if (player != null)
        {
            // 背包开关快捷按键
            if (Input.GetKeyDown(hotKey) && !UIUtils.AnyInputActive())
                panel.SetActive(!panel.activeSelf);

            // 背包界面显示时才更新背包中的道具
            if (panel.activeSelf)
            {
                // 维持背包界面Content下面足够的格子实例
                UIUtils.BalancePrefabs(slotPrefab.gameObject, player.inventory.slots.Count, content);

                // 刷新背包中的道具
                for (int i = 0; i < player.inventory.slots.Count; ++i)
                {
                    UIInventorySlot uislot = content.GetChild(i).GetComponent<UIInventorySlot>();
                    ItemSlot slot = player.inventory.slots[i];
                    if(slot.amount>0){
                        ScriptableItem itemData = slot.item.data as ScriptableItem;
                    }

                    /********************************************************************/
                    /* 刷新有道具格子                                                      *                        
                    /*==================================================================*/
                    if (slot.amount > 0)
                    {
                        // 在背包中使用道具的点击事件
                        int icopy = i; 
                        uislot.button.onClick.SetListener(() => {
                            if (slot.item.data is UsableItem usable && usable.CanUse(player, icopy,slot.item)){
                                print(slot.item.data.GetType());
                                // 调用使用道具的方法 
                                player.inventory.CmdUseItem(icopy);
                            }  
                        });
                        
                        // 道具鼠标经过提示
                        uislot.tooltip.enabled = true;
                        if (uislot.tooltip.IsVisible())
                            uislot.tooltip.text = slot.ToolTip();

                    }
                    /********************************************************************/
                    /* 刷新无道具格子                                                      *                        
                    /*==================================================================*/
                    else
                    {
                        // 刷新无效项
                        uislot.button.onClick.RemoveAllListeners();
                        uislot.tooltip.enabled = false;
                        uislot.image.color = Color.clear;
                        uislot.image.sprite = null;
                    }
                }

                // gold
                // goldText.text = player.gold.ToString();
            }
        }
        else panel.SetActive(false);
    }
}
