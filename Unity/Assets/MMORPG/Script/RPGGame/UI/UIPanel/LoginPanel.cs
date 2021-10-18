using UnityEngine;
using UnityEngine.UI;
using Mirror;
/// <summary>
/// 登录面板
/// </summary>
public class LoginPanel : BasePanel
{
    public InputField account;
    public InputField password;
    public Text prompt;
    public Button btn_submit;
    public Button btn_register;

    [HideInInspector]public bool isLogining;

    protected override void Awake()
    {
        base.Awake();
        thisPanel = PanelType.Login;
    }

    void Start(){
        btn_submit.onClick.SetListener(() => {
            // 前端验证
            if(account.text==""||password.text==""){
                prompt.text = CDesc.AccNull;
                return;
            }
            // 网络层判断登录
            Manager.MMO.Login(account.text,password.text);
        });

        btn_register.onClick.SetListener(() => {
            ExitPanel();
            mUIFacade.GetUIPanel(StringManager.RegisterPanel).EnterPanel();     
        });
    }

    public override void EnterPanel()
    {
        base.EnterPanel();
    }

    public override void ExitPanel()
    {
        ResetLogin();
        base.ExitPanel();
    }

    public void ToRoleScene(){
        ExitPanel();
        mUIFacade.ChangeScene(new RoleScene(mUIFacade));
    }

    public void ResetLogin(){
        // 重围输入区内容
        account.text = "";
        password.text = "";
        prompt.text = "";
        isLogining = false;
    }

}