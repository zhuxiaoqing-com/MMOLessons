namespace ET
{
    [ComponentOf(typeof(Session))]
    public class PingComponent: Entity, IAwake, IDestroy
    {
        [NoMemoryCheck]
        public C2G_Ping C2G_Ping = new C2G_Ping();
        [NoMemoryCheck]
        public C2M_Ping C2M_Ping = new C2M_Ping();

        public long C2GPingValue; //Gate延迟值
        public long C2MPingValue; //Map延迟值
    }
}