using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 选角面板
/// </summary>
public class SelectRolePanel : BasePanel
{
    public Button btn_enterMap;

    public Button btn_Create;
    public Button btn_back;

    public SelectRoleViewer roleViewer;


    protected override void Awake()
    {
        base.Awake();
        thisPanel = PanelType.SelectRole;
    }

    void Start(){
        btn_Create.onClick.SetListener(() => {
            ExitPanel();
            mUIFacade.GetUIPanel(StringManager.CreateRolePanel).EnterPanel();     
        });

        btn_enterMap.onClick.SetListener(() => {
            ExitPanel();
            mUIFacade.ChangeScene(new MapScene(mUIFacade));
        });

        btn_back.onClick.SetListener(() => {
            ExitPanel();
            mUIFacade.ChangeScene(new AccountScene(mUIFacade));

            RPGManager.Instance.ClearPlayerList();
        });
    }

    public override void EnterPanel()
    {
        GetComponent<RectTransform>().offsetMin = new Vector2(0.0f, 0.0f);
        GetComponent<RectTransform>().offsetMax = new Vector2(0.0f, 0.0f);
        base.EnterPanel();

        // 
        roleViewer.StartPreview();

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