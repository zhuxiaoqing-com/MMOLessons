using System;
using System.Collections.Generic;

namespace Mirror
{
    public interface IMMOManager : IManager
    {
        List<Player> FindPlayerClasses();
        List<Entity> FindEntityClasses();

        void Register(string account, string password);

        void Login(string account, string password);

        void LoadCharacters();

        void CreateCharacter(string name,string className);

        void EnterMap();

        void QuitWorld();

        // void SendMoveToServer(Move move);

        // void SendSkillToServer(UseSkillInfo useSkill);

        // void SendTargetToServer(uint netId);

        // ...
    }
    public interface IManager
    {

    }
}