using UnityEngine;
using UnityEngine.UI;
using Mirror;
/// <summary>
/// 注册面板
/// </summary>
public class RegisterPanel : BasePanel
{
    public InputField account;
    public InputField password;
    public InputField rePass;
    public Text prompt;
    public Button btn_submit;
    public Button btn_back;
    
    protected override void Awake()
    {
        base.Awake();
        thisPanel = PanelType.Register;
    }

    void Start(){
        btn_submit.onClick.SetListener(() => {
            // 前端验证
            if(account.text==""||password.text==""){
                prompt.text = CDesc.AccNull;
                return;
            }
            if(rePass.text==""){
                prompt.text = CDesc.RePassNull;
                return;
            }

            // 网络层判断登录
            Manager.MMO.Register(account.text,password.text);
        });

        btn_back.onClick.SetListener(() => {
            base.BackToPanel();
        });
    }

    public override void EnterPanel()
    {
        base.EnterPanel();
    }

    public override void ExitPanel()
    {
        ResetRegister();
        base.ExitPanel();
    }

    public void BackToLogin(){
        base.BackToPanel();
    }

    public void ResetRegister(){
        // 重围输入区内容
        account.text = "";
        password.text = "";
        prompt.text = "";
    }

}