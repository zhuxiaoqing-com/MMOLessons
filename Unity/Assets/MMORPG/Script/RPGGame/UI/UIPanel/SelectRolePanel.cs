using UnityEngine;
using UnityEngine.UI;
using Mirror;
/// <summary>
/// 选角面板
/// </summary>
public class SelectRolePanel : BasePanel
{
    public Button btn_enterMap;

    public Button btn_Create;
    public Button btn_back;

    [HideInInspector]public RoleViewer roleViewer;


    protected override void Awake()
    {
        base.Awake();
        thisPanel = PanelType.SelectRole;
        roleViewer = RPGManager.Instance.roleViewer;
    }

    void Start(){
        btn_Create.onClick.SetListener(() => {
            ExitPanel();

            // >>process role  创建角色界面
            mUIFacade.GetUIPanel(StringManager.CreateRolePanel).EnterPanel();     
        });

        btn_enterMap.onClick.SetListener(() => {
            // >>process map  进入地图
            Mgr.MMO.EnterMap();
        });

        btn_back.onClick.SetListener(() => {
            ExitPanel();

            // >>process account 大厅返回登录界面
            mUIFacade.ChangeScene(new AccountScene(mUIFacade));
        });
    }

    public override void EnterPanel()
    {
        GetComponent<RectTransform>().offsetMin = new Vector2(0.0f, 0.0f);
        GetComponent<RectTransform>().offsetMax = new Vector2(0.0f, 0.0f);
        base.EnterPanel();

        // 显示可选角色预览
        roleViewer.StartPreview();

        // >>process role 请求网络层加载账号下创建的角色
        Mgr.MMO.LoadCharacters();

        // 默认选角相机位置
        RPGManager.Instance.CamLocation(RPGManager.Instance.select_camLocation);
    }

    public override void ExitPanel()
    {
        base.ExitPanel();
        // 更新局部lastPanel，此界面回退定回到登录界面
        lastPanel = PanelType.Login;
        // 移除动态内容
        roleViewer.ClearPreview();
    }

}