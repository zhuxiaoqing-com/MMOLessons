using MMOGame;
namespace ET
{
    public interface ILockStepStateFrameSyncMessageHandler
    {
        void Handle(Room room, ALSF_Cmd cmd);
    }
}