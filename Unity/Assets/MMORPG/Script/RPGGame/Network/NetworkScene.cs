using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.Events;
using MMOGame;
namespace Mirror
{
    /// <summary>
    /// 只进行玩家的初始化 
    /// </summary>
    public class NetworkScene : NetworkBehaviour
    {
        public static float syncFreq = 0.1f;

        WorldState _s = WorldState.Idle;

        Move nextMove;

        UseSkillInfo currentSkill;
        UseSkillInfo pendingSkill;

        public WorldState state
        {
            get { return _s; }
            set { if (_s != WorldState.Closed) _s = value; }
        }

        CharacterMovement _movement;
        public CharacterMovement movement { 
            get { return _movement; }
            set { _movement = value; }
        }

        public static NetworkScene singleton { get; private set; }

        void Awake()
        {
            if (singleton == null) singleton = this;
            state = WorldState.Connected;
            movement = GetComponent<CharacterMovement>();
        }

        public void NetworkMove(Move move)
        {
            nextMove = move;
            
            // 跳跃速度暂不考虑
        }

        // 过于过快速的连发同一技能并不能得到支持
        bool AcceptableSkill(UseSkillInfo useSkill){
            if(useSkill.skillId>0 && !useSkill.send) 
                return true;
            else return false;
        }

        public void NetworkAttack(UseSkillInfo useSkill)
        {
            // 挂起技能存在，并且没有发送
            if(AcceptableSkill(pendingSkill)) 
                return;

            // 当前技能存在，并且没有发送
            if(AcceptableSkill(currentSkill)){
                pendingSkill = useSkill;
                return;
            }

            currentSkill = useSkill;
        }

        public void NetworkTarget(uint netId){
            Mgr.MMO.RpcSendTargetToServer(netId);
        }

        // 状态改变按发送频率发送到服务器
        public IEnumerator SendMessageToServer()
        {
            Player player = Player.localPlayer;
            if (player != null){
                while (state == WorldState.Connected)
                {
                    if(AcceptableSkill(currentSkill)){
                        Mgr.MMO.RpcSendSkillToServer(currentSkill.skillId);
                        currentSkill.send = true;
                        currentSkill.skillId = 0;
                         Debug.Log($"----当前技能发送:{currentSkill.skillId}");
                    }else if(AcceptableSkill(pendingSkill)){
                        Mgr.MMO.RpcSendSkillToServer(pendingSkill.skillId);
                        pendingSkill.send = true;
                        pendingSkill.skillId = 0;
                        Debug.Log($"----挂起技能发送:{pendingSkill.skillId}");
                    }

                    if(nextMove.position!=null){
                        //Debug.Log("----move");
                        // 调用网络层RpcSendMoveToServer
                        Mgr.MMO.RpcSendMoveToServer(nextMove);
                        //Debug.Log("1>>>>>>>>>>>>>>"+nextMove.nSpeed);
                    }

                    // Mrg.MMO.RpcSyncStateFrame();

                    yield return new WaitForSeconds(syncFreq);
                }
            }
        }

        public void StartNetwork(){
            StartCoroutine(SendMessageToServer());
        }


    }
}
