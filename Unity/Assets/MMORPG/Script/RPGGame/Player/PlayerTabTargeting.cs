using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Mirror;
[RequireComponent(typeof(Player))]
[RequireComponent(typeof(PlayerIndicator))]
[DisallowMultipleComponent]
public class PlayerTabTargeting : NetworkBehaviourNonAlloc
{
    [HideInInspector]public Player player;
    [HideInInspector]public PlayerIndicator indicator;

    [Header("Targeting")]
    public KeyCode key_tab = KeyCode.Tab;
    public KeyCode key_esc = KeyCode.Escape;

    public Transform po;
    [HideInInspector]public List<GameObject> detectObjs = new List<GameObject>();

    int tabIndex = 0;
    bool doTab = true;
    public float radius = 18f;
    public float selectDistance = 15f;

    void Awake(){
        player = GetComponent<Player>();
        indicator = GetComponent<PlayerIndicator>();
        if(po == null) po = transform;
    }

    void Update()
    {
        if (player != Player.localPlayer) return;
        
        // in a state where tab targeting is allowed?
        if (player.state == "IDLE" ||
            player.state == "MOVING" ||
            player.state == "CASTING" ||
            player.state == "STUNNED")
        {
            // 按下tab键
            if (Input.GetKeyDown(key_tab) && doTab){
                doTab = false;
                TargetNearest(); 
            }
            // 按下esc键
            if (Input.GetKeyDown(key_esc)){
                OnCancelAction(); 
            }   
        }
    }

    // 技能选中目标附近2-10个目标
    // shift tab选中附近2-5个目标


    //tab选中和切换最近的目标
    public void TargetNearest(int skillId = 0)
    {
        doTab = true;
        //检测半径，如果没有tab或点选目标，直接施放了技能，也可以用一个短距离自动选择附近一个目标
        if (skillId > 0)
            radius = 5f;

        Collider[] outputCols = Physics.OverlapSphere(po.position, selectDistance,LayerMask.GetMask("Target"));
        detectObjs.Clear();

        //检测到敌人在主角attackRange半径的圆里面
        if (outputCols != null && outputCols.Length > 0)
        {
            foreach (var target in outputCols)
            {
                if (target.transform.parent.gameObject.CompareTag("Monster") ||
                    target.transform.parent.gameObject.CompareTag("Npc"))
                {
                    detectObjs.Add(target.transform.parent.gameObject);
                }
            }
        }
        if(detectObjs.Count <=0)
            return;

        //未死亡目标按距离排序
        List<Entity> targets = detectObjs.Select(go => go.GetComponent<Entity>()).Where(m => m.health.current > 0).ToList();
        List<Entity> sorted = targets.OrderBy(m => Vector3.Distance(transform.position, m.transform.position)).ToList();

        //如果是技能调用自动寻找最近的一个目标
        if(skillId > 0 && sorted.Count > 0){
            //如果当前已有目标
            // return;

            //如果当前无目标，自动选择最近目标
            indicator.SetViaParent(sorted[0].transform);
            if(RPGManager.Instance.gateState == GateState.World) 
                player.CmdSetTarget(sorted[0].netIdentity);

            //如果是远程技能，与目标距离大于远程技能需要距离提示距离太远了
            //...


            //如果是近战技能，与目标距离大于近战技能需要距离提示距离太远了
            //...
            return;
        }
        
        // 设置一个目标或者切换目标
        if (sorted.Count > 0 && sorted.Count < 2)
        {
            indicator.SetViaParent(sorted[0].transform);
            player.CmdSetTarget(sorted[0].netIdentity);
        // 如果有多个目标可以tab切换
        }else if(sorted.Count > 1){
            if(tabIndex >= sorted.Count)
                tabIndex = 0;

            indicator.SetViaParent(sorted[tabIndex].transform);
            player.CmdSetTarget(sorted[tabIndex].netIdentity);
            tabIndex++;
        }
    }

    public void OnCancelAction(){
        // 重置tab循环序号
        tabIndex = 0;
        indicator.Clear();
        player.CmdSetTarget(null);
    }

}
