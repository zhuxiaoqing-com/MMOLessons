using UnityEngine;
using UnityEngine.UI;

public partial class UIChat : MonoBehaviour
{
    public static UIChat singleton;
    public GameObject panel;
    public InputField messageInput;
    public Button sendButton;
    public Transform content;
    public ScrollRect scrollRect;
    public GameObject defTextPrefab;

    [Header("Channels")]
    public ChannelInfo worldChannel = new ChannelInfo("/g", "", "[世界]");
    public ChannelInfo miChannel = new ChannelInfo("/m", "", "[私聊]");
    public ChannelInfo teamChannel = new ChannelInfo("/t", "", "[队伍]");
    public ChannelInfo partyChannel = new ChannelInfo("/p", "", "[公会]");

    [HideInInspector]public ChannelInfo currentChannel;

    public KeyCode[] activationKeys = {KeyCode.Return, KeyCode.KeypadEnter};
    public int keepHistory = 100; 

    bool eatActivation;

    // 额外练习任务：请实现，当用户输入空格，即分析之前输入的内容可有合法的聊天指令，然后执行，如切换频道，或执行某种动作。

    // 知识点：Canvas.ForceUpdateCanvases
    // ScrollRect.verticalNormalizedPosition
    // LayoutRebuilder.ForceRebuildLayoutImmediate
    // InputField.MoveTextEnd
    // InputField.textComponent
    // InputField.characterLimit
    // InputField.Select()

    public UIChat()
    {
        if (singleton == null) singleton = this;
    }

    void Start(){
        currentChannel = worldChannel;
        SwitchChannel("W");
        messageInput.textComponent.color = currentChannel.textColor;

        // 切换频道的UITab
        UITab uiTab = GetComponent<UITab>();
        uiTab.action = SwitchChannel;
        uiTab.RefreshTab();

        // 系统欢迎消息
        string wel = "欢迎来到MMORPG游戏的黎明镇！\n愿你有一个美好的游戏体验，快乐游戏，文明游戏。";
        AddMessage(new ChatMessage("系统", currentChannel.identifierOut, wel,  currentChannel.textPrefab));
    }

    // 发送消息到聊天界面的方法
    public void AddMessage(ChatMessage message)
    {
        if (content.childCount >= keepHistory) {
            for (int i = 0; i < content.childCount / 2; ++i)
                Destroy(content.GetChild(i).gameObject);
        }

        // 创建text prefab
        // 没有指定特别textPrefab预制体时，使用默认defTextPrefab
        GameObject go = Instantiate(message.textPrefab==null?defTextPrefab:message.textPrefab, content.transform, false);
        if(message.textPrefab==null) go.GetComponent<Text>().color = currentChannel.textColor;

        go.GetComponent<Text>().text = message.Construct();
        go.GetComponent<UIMessageSlot>().message = message;
        LayoutRebuilder.ForceRebuildLayoutImmediate((content)as RectTransform);

        AutoScroll();
    }
    
    // 切换聊天频道的方法
    public void SwitchChannel(string chl){
        switch(chl){
            case "W" :
                currentChannel = worldChannel;
            break;
            case "M" :
                currentChannel = miChannel;
            break;
            case "T" :
                currentChannel = teamChannel;
            break;
            case "P" :
                currentChannel = partyChannel;
            break;
        }
        // 刷新输入区文字颜色
        messageInput.textComponent.color = currentChannel.textColor;
    }

    void Update()
    {
        Player player = Player.localPlayer;
        if (player)
        {
            panel.SetActive(true);

            // character limit
            messageInput.characterLimit = 40;

            if (Utils.AnyKeyDown(activationKeys) && !eatActivation)
                messageInput.Select();
            eatActivation = false;

            messageInput.onEndEdit.SetListener((value) => {
                if (Utils.AnyKeyDown(activationKeys)) {
                    //发送聊天消息
                    AddMessage(new ChatMessage(player.nickName, currentChannel.identifierOut, value,  currentChannel.textPrefab));
                    messageInput.text = "";
                    messageInput.MoveTextEnd(false);
                    eatActivation = true;
                }

                UIUtils.DeselectCarefully();
            });
        }
        else panel.SetActive(false);
    }

    void AutoScroll()
    {
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0;
    }

    void MoveTextEnd()
    {
        messageInput.MoveTextEnd(false);
    }
}
