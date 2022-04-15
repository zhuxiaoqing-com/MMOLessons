using MMOGame;
namespace ET
{
    public class M2C_FrameCmdHandler: AMHandler<M2C_FrameCmd>
    {
        protected override async ETTask Run(Session session, M2C_FrameCmd message)
        {
            Room room = session.DomainScene().GetComponent<RoomManagerComponent>().mapRoom;
            
            if(room!=null){
                LSF_Component lsfComponent = room.GetComponent<LSF_Component>();
            

                lsfComponent.RefreshNetInfo(message.ServerTimeSnap, message.CmdContent.Frame);

                //将消息加入待处理列表
                lsfComponent.AddCmdToHandleQueue(message.CmdContent);
            }
            

            await ETTask.CompletedTask;
        }
    }
}