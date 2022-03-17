using UnityEngine;
using UnityEngine.UI;
public partial class UIBuffs : MonoBehaviour
{
    public GameObject panel;
    public UIBuffSlot slotPrefab;

    void Update()
    {
        Player player = Player.localPlayer;
        if (player)
        {
            panel.SetActive(true);

            // 实例化或销毁buff容器格子
            UIUtils.BalancePrefabs(slotPrefab.gameObject, player.skillComponent.buffs.Count, panel.transform);

            // refresh all
            for (int i = 0; i < player.skillComponent.buffs.Count; ++i)
            {
                Buff buff = player.skillComponent.buffs[i];
                UIBuffSlot slot = panel.transform.GetChild(i).GetComponent<UIBuffSlot>();

                // refresh
                slot.image.color = Color.white;
                slot.image.sprite = buff.image;
                
                //只在显示工具提示时构建它。这避免大量的StringBuilder分配。
                if (slot.tooltip.IsVisible())
                    slot.tooltip.text = buff.ToolTip();

                //背动与非背动技能计时条处理
                if(buff.isPassive){
                    slot.slider.gameObject.SetActive(false);
                }else{
                    slot.slider.gameObject.SetActive(true);
                    slot.slider.maxValue = buff.buffTime;
                    slot.slider.value = buff.BuffTimeRemaining();
                }
                
            }
        }
        else panel.SetActive(false);
    }
}