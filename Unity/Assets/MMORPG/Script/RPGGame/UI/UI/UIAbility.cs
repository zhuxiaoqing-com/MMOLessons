using UnityEngine;
using System.Collections.Generic;
//角色主，扩展能力条UI组件
public partial class UIAbility : MonoBehaviour
{
    public GameObject panel;
    public GameObject content;
    public int offset = 20;

    UIAbilitySlot[] uiAbilitys;

    void Start(){
        RefreshAbility();
    }
    public void RefreshAbility(){
        ClearChild(content.transform);

        Player player = Player.localPlayer;
        if (player !=null)
        {
            List<UIAbilitySlot> uiSlots = new List<UIAbilitySlot>();
            int copy = 0;
            // 根据角色挂有的能力组件来创建能力条
            foreach(BaseAbility ability in player.abilitys){
                GameObject go = Instantiate(ability.abilitySlot.gameObject, content.transform, false);
                UIAbilitySlot uiAbility = go.GetComponent<UIAbilitySlot>();
                go.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(0,-copy,0);
                copy += offset;
                uiAbility.ability = ability;
                uiSlots.Add(uiAbility);
            }
            uiAbilitys = uiSlots.ToArray();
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
            if(uiAbilitys.Length <= 0) return;

            // 显示角色能力条数值变化
            foreach(UIAbilitySlot uiAbility in uiAbilitys){
                uiAbility.slider.fillAmount = uiAbility.ability.Percent();
                if(uiAbility.text!=null) uiAbility.text.text = uiAbility.ability.current + " / " + uiAbility.ability.max;
            }
            
        }
        else panel.SetActive(false);
    }
}
