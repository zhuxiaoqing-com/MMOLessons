using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.Events;
using MMOGame;
namespace Mirror
{
    /// <summary>
    /// 客户端场景中向网络同步调度组件
    /// </summary>
    public class NetworkScene : NetworkBehaviour
    {
        public static float syncFreq = 0.1f;

        WorldState _s = WorldState.Idle;

        Move nextMove;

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

        public void NetworkAttack(UseSkillInfo useSkill)
        {
            
        }

        public void NetworkTarget(uint netId){
            Mgr.MMO.RpcSendTargetToServer(netId);
        }

        public void StartNetwork(){
            
        }


    }
}
