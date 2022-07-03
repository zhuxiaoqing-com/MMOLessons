namespace ET
{
    public class LSF_CmdType
    {
        //----------通用模块，1~100
        public const uint Move = 1;
        //public const uint PathFind = 2;
        public const uint CreateSpiling = 3;
        public const uint SyncFSMState = 4;
        public const uint SyncAttribute = 5;
        public const uint CreateCollider = 6;
        public const uint SyncBuff = 7;

        public const uint Attack = 8;
        public const uint Damage = 9;

        public const uint SyncState = 10;

        //----------行为树模块，101 - 10000
        public const uint ChangeBlackBoardValue = 101;
        
        //----------Slate模块，10001 - 20000
        public const uint ChangeMainKey = 10001;
        
        
        //----------其他模块，20000~30000
        public const uint PlayerSkillInput = 20001;
    }
}