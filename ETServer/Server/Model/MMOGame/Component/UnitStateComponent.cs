using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using ET;
namespace MMOGame
{
    public enum StateType
    {
        InBattle,

        UnStoppable,//无法被打断的状态,比如霸体

        NotInControl,//玩家无法操作的状态

        Invincible, // 无敌

        CantDoAction, // 无法做任何行动

        Die // 死亡
        //后续什么沉默或者其他的状态,都可以在这里加. DEMO的话,这几个足够了
    }

    [ObjectSystem]
    public class UnitStateComponentAwakeSystem : AwakeSystem<UnitStateComponent>
    {
        public override void Awake(UnitStateComponent self)
        {
            self.Awake();
        }
    }
    public class UnitStateComponent: Component
    {
        public const int maxFrameCount_SaveStateDelta = 120;//服务器最多存储玩家120帧的增量更新数据,即每隔60帧清理一次
        public bool collectInput = false;// 是否接收到了玩家的新输入.
        public CommandSimulaterComponent simulaterComponent;

        public Unit unit;

        public bool haveInited; //是否已经初始化玩家的所有属性

        public int preSendMsgFrame;

        public int currGetInputFrame;//最新的接收输入的是哪一帧,发送的时候就发送这一帧的数据
        public int preClearInputFrame;//最近一次清理输入数据的是哪一帧

        public ResultMove_M2C result_Move = new ResultMove_M2C();
        public Result_UseSkill_M2C result_UseSkill = new Result_UseSkill_M2C();

        public void Awake()
        {
            unit = GetParent<Unit>();

            // 玩家刚开始的时候初始化属性
            haveInited = true;
            preSendMsgFrame = -3;
        }

        public override void Dispose()
        {
            if (this.IsDisposed)
            {
                return;
            }
            base.Dispose();
        }
    }
}
