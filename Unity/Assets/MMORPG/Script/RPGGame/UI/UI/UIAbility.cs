using UnityEngine;
using UnityEngine.UI;

//角色主，扩展能力条UI组件
public partial class UIAbility : MonoBehaviour
{
    public GameObject panel;
    public GameObject abilityContent;
    public GameObject exAbilityContent;

    UIAbilitySlot uiAbility;
    UIAbilitySlot uiExAbility;
    void Start(){
        RefreshAbility();
    }
    public void RefreshAbility(){
        ClearChild(abilityContent.transform);
        ClearChild(exAbilityContent.transform);

        Player player = Player.localPlayer;
        if (player !=null)
        {
            // 创建主能力血条
            GameObject go = Instantiate(player.ability.abilitySlot.gameObject, abilityContent.transform, false);
            uiAbility = go.GetComponent<UIAbilitySlot>();

            // 创建扩展能力条
            if(player.exAbility!=null){
                GameObject goex = Instantiate(player.exAbility.abilitySlot.gameObject, exAbilityContent.transform, false);
                uiExAbility = goex.GetComponent<UIAbilitySlot>();
            }
        }
    }
    void ClearChild(Transform content){
        foreach(Transform item in content)
            Destroy(item.gameObject);
    }
    void Update()
    {
        Player player = Player.localPlayer;
        if (player !=null)
        {
            panel.SetActive(true);
            if(uiAbility ==null) return;

            // 调用角色生命属性,当前生命与最大生命比值
            uiAbility.slider.fillAmount = player.ability.Percent();
            if(uiAbility.text!=null) uiAbility.text.text = player.ability.current + " / " + player.ability.max;

            // 调用角色扩展能力属性（蓝，能量，怒气）
            if(player.exAbility!=null){
                uiExAbility.slider.fillAmount = player.exAbility.Percent();
                if(uiExAbility.text!=null) uiExAbility.text.text = player.exAbility.current + " / " + player.exAbility.max;
            }
            
        }
        else panel.SetActive(false);
    }
}
