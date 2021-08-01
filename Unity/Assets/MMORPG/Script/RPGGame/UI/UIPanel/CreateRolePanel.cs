using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.Text.RegularExpressions;
/// <summary>
/// 新建角色面板
/// </summary>
public class CreateRolePanel : BasePanel
{
    public Button btn_Submit;
    public Button btn_back;
    public Text info;
    public InputField inputName;


    // 玩家职业player类
    private Player[] classes;

    public RoleClassViewer classViewer;

    // uitab
    public Transform content;
    public UIRoleClassSlot slotPrefab;
    private UIRoleClassSlot defaultSlot;

    protected override void Awake()
    {
        base.Awake();
        thisPanel = PanelType.CreateRole;

        classes = RPGManager.Instance.playerClasses.ToArray();
    }

    void Start(){
        btn_back.onClick.SetListener(() => {
            base.BackToPanel();
        });
        btn_Submit.onClick.SetListener(() => {
            string nickName = Regex.Replace(inputName.text, @"\s", "");
            if(nickName =="") return;
            Player player = classViewer.current.GetComponent<Player>();
            RPGManager.Instance.playerList.Add(new RPlayer{nickName = nickName,player = player});

            RPGManager.Instance.selectName = inputName.text;
            RPGManager.Instance.selectClass = player.ClassName;

            inputName.text = "";
            base.BackToPanel();
        });
    }

    

    public override void EnterPanel()
    {
        GetComponent<RectTransform>().offsetMin = new Vector2(0.0f, 0.0f);
        GetComponent<RectTransform>().offsetMax = new Vector2(0.0f, 0.0f);
        base.EnterPanel();

        // 显示职业角色预览
        classViewer.StartPreview();
        PreviewRole(classes[0].ClassName);
        
        // tab list
        CreateTablist();
        UITab uiTab = GetComponent<UITab>();
        uiTab.action = PreviewRole;
        uiTab.RefreshTab();
        
        // 默认预览职业与预览相机位置
        RPGManager.Instance.CamLocation(RPGManager.Instance.create_camLoaction);
    }

    public override void ExitPanel()
    {
        base.ExitPanel();
        // 移除动态内容
        classViewer.ClearPreview();
        ClearTablist();
    }

    private void CreateTablist(){
        // 生成可选职业列表
        float copy = 0;
        foreach(Player player in classes){
            string slotName = player.ClassName+"Slot";
            GameObject go = RPGManager.Instance.GetItem(FactoryType.UI,slotName,slotPrefab.gameObject);
            go.name = slotName;
            go.transform.SetParent(content.transform);
            UIRoleClassSlot slot = go.GetComponent<UIRoleClassSlot>();
            slot.nameText.text = player.CNName;
            slot.image.sprite = player.portraitIcon;

            if(copy==0) defaultSlot = slot;
            // posY位置
            go.GetComponent<RectTransform>().anchoredPosition = new Vector2(0.0f, -copy);
            copy += 55;
        }
    }
    private void ClearTablist(){
        for (int i = content.transform.childCount - 1; i >= 0; i--) {
            GameObject go = content.transform.GetChild(i).gameObject;
            RPGManager.Instance.PushItem(FactoryType.UI,go.name,go);
        }
    }

    private void PreviewRole(string btName){
        string className = btName.Replace("Slot","");
        classViewer.PreviewRole(className);
        info.text = classViewer.current.gameObject.GetComponent<Player>().toolTip;
    }

}