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
        void CreateCharaResponse(int error);
        void FindUnitPrefabs(GameObject[] prefabs);
        void LoadAllPreview(MMOGame.CharacterInfo[] characters);
    }
    public interface IMMOManager
    {
        void Login(string account, string password);
        void Logout();
        void Register(string account, string password);

        void LoadCharacters();
        void CreateCharacter(string name,string ClassName);

        long CharaId{get;set;}

        void EnterMap();

        void RpcQuitWorld();

        GameObject[] FindUnitPrefabs();
    }
}