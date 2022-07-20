using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public partial class UITab : MonoBehaviour
{
    [HideInInspector]public string tabName;
    public Transform content; 
    public GameObject tabPrefab;
    
    public Sprite downSprite;
    public Sprite normalSprite;
    public Color downColor;
    public Color normalColor;
    public Action<string> action;
    // 我们熟悉定义一个delegate来写委托
    // 其实也可以用Action,Func来写。无返回就用Action，有返回就用Func

    // CreateTabList
    public GameObject[] CreateTabList(int count,Vector2 dir,float offset,
                                    string[] names=null,Action<string> action=null)
    {
        List<GameObject> list = new List<GameObject>();
        this.action = action;
        for(int i=0;i<count;i++){
            string name;
            if(names!=null) name = names[i];
            else name = tabName+i;

            //GameObject go = RPGManager.Instance.CreateItem(tabPrefab.gameObject,content,false);
            GameObject go = RPGManager.Instance.GetItem(FactoryType.UI,name,tabPrefab.gameObject);
            go.transform.SetParent(content);
            go.name = name;
            // pos位置
            go.GetComponent<RectTransform>().anchoredPosition = i*dir*offset;
            list.Add(go);
        }
        RefreshTab();
        return list.ToArray();
    }

    // 刷新tab按钮事件状态
    // 是因为有的tab按钮是动态生成的，存在用完清除的情况，这样当再次创建时需要调用。
    public void RefreshTab(){
        // 第一个tab为默认状态
        if(content.childCount>0) {
            if(downSprite!=null) content.GetChild(0).GetComponent<Image>().sprite = downSprite;
            else  content.GetChild(0).GetComponent<Image>().color = downColor;
        }
        // 按钮按下时状态
        foreach(Transform go in content){
            Button btn = go.gameObject.GetComponent<Button>();
            btn.onClick.SetListener(() => {
                NoneTabDown();

                if(downSprite!=null) go.GetComponent<Image>().sprite = downSprite;
                else go.GetComponent<Image>().color = downColor;

                btn.Select();
                if(action!=null) action(btn.name);
            });
        }
    }

    public void ClearTablist(){
        for (int i = content.childCount - 1; i >= 0; i--) {
            //Destroy(content.GetChild(i).gameObject);
            GameObject go = content.GetChild(i).gameObject;
            RPGManager.Instance.PushItem(FactoryType.UI,go.name,go);
        }
    }

    void NoneTabDown(){
        foreach(Transform go in content){
            if(downSprite!=null) go.GetComponent<Image>().sprite = normalSprite;
            else go.GetComponent<Image>().color = normalColor;
        }
    }
}