using System;
using System.Collections.Generic;
using UnityEngine;
using MMOGame;
namespace Mirror
{ 
    public interface IRPGManager
    {
        void RegisterResponse(int error);
        void LoginResponse(int error);
        
        void FindUnitPrefabs(GameObject[] prefabs);

    }
    public interface IMMOManager
    {
        void Login(string account, string password);
        
        void Register(string account, string password);

        long CharaId{get;set;}

        GameObject[] FindUnitPrefabs();
    }
}