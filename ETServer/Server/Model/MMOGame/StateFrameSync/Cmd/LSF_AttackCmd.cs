using System;
using ProtoBuf;

namespace ET
{
    [ProtoContract]
    public class LSF_AttackCmd: ALSF_Cmd
    {
        public const uint CmdType = LSF_CmdType.CommonAttack;

        [ProtoMember(1)] public long TargetUnitId;
        [ProtoMember(2)] public long TargetId;

        [ProtoMember(3)] public int SkillId;

        [ProtoMember(4)] public string State;

        public override ALSF_Cmd Init(long unitId)
        {
            this.LockStepStateFrameSyncDataType = CmdType;
            this.UnitId = unitId;

            return this;
        }

        public override void Clear()
        {
            base.Clear();
            TargetUnitId = 0;
        }
    }
}