// 点击目标ui可以显示交易，邀请，组件等交互按钮
// 目前没有这些功能，所以只是显示目标的名字与血量，之后还有buff界面
using UnityEngine;
using UnityEngine.UI;
using Mirror;

public partial class UITarget : MonoBehaviour
{
    public GameObject panel;
    public Slider healthSlider;
    public Text nameText;
    // public Transform buffsPanel;
    // public UIBuffSlot buffSlotPrefab;

    void Update()
    {
        Player player = Player.localPlayer;
        if (!(player is null))
        {
            Entity target = player.nextTarget ?? player.target;
            
            if (target != null && target != player)
            {
                float distance = Utils.ClosestDistance(player, target);

                // name and health
                panel.SetActive(true);
                healthSlider.value = target.health.Percent();
                nameText.text = target.name;

                // target buffs
                // UIUtils.BalancePrefabs(buffSlotPrefab.gameObject, target.skills.buffs.Count, buffsPanel);
                // for (int i = 0; i < target.skills.buffs.Count; ++i)
                // {
                //     Buff buff = target.skills.buffs[i];
                //     UIBuffSlot slot = buffsPanel.GetChild(i).GetComponent<UIBuffSlot>();

                //     // refresh
                //     slot.image.color = Color.white;
                //     slot.image.sprite = buff.image;
                //     // only build tooltip while it's actually shown. this
                //     // avoids MASSIVE amounts of StringBuilder allocations.
                //     if (slot.tooltip.IsVisible())
                //         slot.tooltip.text = buff.ToolTip();
                //     slot.slider.maxValue = buff.buffTime;
                //     slot.slider.value = buff.BuffTimeRemaining();
                // }
            }
            else panel.SetActive(false);
        }
        else panel.SetActive(false);
    }
}
