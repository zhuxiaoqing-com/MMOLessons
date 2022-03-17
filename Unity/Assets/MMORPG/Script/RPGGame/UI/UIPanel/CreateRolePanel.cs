using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Mirror;
/// <summary>
/// 新建角色面板
/// </summary>
public class CreateRolePanel : BasePanel
{
    public Text prompt;
    public Button btn_Submit;
    public Button btn_back;
    public Text info;
    public InputField inputName;

    // 玩家职业player类
    private Player[] classes;

    [HideInInspector]public RoleClassViewer classViewer;

    protected override void Awake()
    {
        base.Awake();
        thisPanel = PanelType.CreateRole;
        classViewer = RPGManager.Instance.classViewer;

        classes = RPGManager.Instance.playerClasses.ToArray();
    }

    void Start(){
        btn_back.onClick.SetListener(() => {
            // >>process role 返回选角界面
            base.BackToPanel();
        });
        btn_Submit.onClick.SetListener(() => {
            string nickName = Regex.Replace(inputName.text, @"\s", "");
            if(nickName =="") return;

            Player player = classViewer.current.GetComponent<Player>();

            // >>process role 请求网络层创建角色
            Mgr.MMO.CreateCharacter(nickName,player.ClassName);
        });
    }

    public void ResetCreate(){
        inputName.text = "";
    }

    public override void EnterPanel()
    {
        GetComponent<RectTransform>().offsetMin = new Vector2(0.0f, 0.0f);
        GetComponent<RectTransform>().offsetMax = new Vector2(0.0f, 0.0f);
        base.EnterPanel();

        // 显示职业角色预览
        classViewer.StartPreview();
        PreviewRole(classes[0].ClassName);
        
        // UITab组件创建职业列表
        UITab uiTab = GetComponent<UITab>();
        GameObject[] list = uiTab.CreateTabList(classes.Length,Vector2.down,55f,
                                                GetClassNames(),PreviewRole);
        // 自定义tab属性
        for(int i=0;i<list.Length;i++){
            UIRoleClassSlot slot = list[i].GetComponent<UIRoleClassSlot>();
            slot.nameText.text = classes[i].CNName;
            slot.image.sprite = classes[i].portraitIcon;
        }

        // 默认预览职业与预览相机位置
        RPGManager.Instance.CamLocation(RPGManager.Instance.create_camLoaction);
        PreviewRole(classes[0].ClassName);
    }

    public override void ExitPanel()
    {
        base.ExitPanel();
        ResetCreate();
        // 移除动态内容
        classViewer.ClearPreview();
    }

    void PreviewRole(string className){
        classViewer.PreviewRole(className);
        info.text = classViewer.current.gameObject.GetComponent<Player>().toolTip;
    }

    string[] GetClassNames(){
        List<string> list = new List<string>();
        foreach(Player player in classes){
            list.Add(player.ClassName);
        }
        return list.ToArray();
    }

}