using System;
using ProtoBuf;

namespace ET
{
    [ProtoContract]
    public class LSF_SynStateCmd: ALSF_Cmd
    {
        public const uint CmdType = LSF_CmdType.SyncState;

        [ProtoMember(1)] public string State;

        public override ALSF_Cmd Init(long unitId)
        {
            this.LockStepStateFrameSyncDataType = CmdType;
            this.UnitId = unitId;

            return this;
        }

        public override void Clear()
        {
            base.Clear();
        }
    }
}