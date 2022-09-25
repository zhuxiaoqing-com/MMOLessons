using System;
using System.Collections.Generic;
using UnityEngine;
using MMOGame;
namespace Mirror
{ 
    public interface IRPGManager
    {
        void Back2LobbyScene();
        void RegisterResponse(int error);
        void LoginResponse(int error);
        void CreateCharaResponse(int error);
        void FindUnitPrefabs(GameObject[] prefabs);
        void EnterMapScene(int mapId = 0);
        GameObject CreateNetPlayer(MMOGame.CharacterInfo chara,bool isLocal = false);
        GameObject CreateNetSprite(string className,SpriteInfo spriteInfo);
        void LoadAllPreview(MMOGame.CharacterInfo[] characters);
        void LocalPlayerToScene(GameObject playerObj);
        void OtherPlayerToScene(GameObject playerObj,Vector3 pos);

        void RpcStartSkill(GameObject go,string state,int skillId);
        void RpcFinishSkill(GameObject go,string state,int skillId,int damage);

        void RpcSyncUnitState(GameObject go,UnitState UnitState);

        void RpcSyncPlayerState(GameObject go,string state);

        void RpcSelectTarget(GameObject go,int targetNetId);

        void PushUnit(GameObject go);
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

        void QuitWorld();

        void SaveCharacterEquipment(ItemInfo[] equipments,long charaId);

        void SaveCharatcerInventory(ItemInfo[] items,long charaId);

        void SendTargetToServer(uint netId);

        void SendSkillToServer(int skillId);

        GameObject[] FindUnitPrefabs();
    }
}