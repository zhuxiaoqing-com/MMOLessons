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
        void EnterMapScene(int mapId = 0);
        GameObject CreateNetPlayer(MMOGame.CharacterInfo chara,long unitId,uint netId);
        GameObject CreateNetSprite(string className,SpriteInfo spriteInfo);
        void LoadAllPreview(MMOGame.CharacterInfo[] characters);
        void LocalPlayerToScene(GameObject playerObj=null);
        void OtherPlayersToScene(GameObject playerObj=null);
        void RPGStartMove(GameObject go,Move move);

        void RPGStartSkill(GameObject go,string state,int skillId);
        void RPGFinishSkill(GameObject go,string state,int skillId,int damage);

        void RPGSynState(GameObject go,string state);

        void RPGSelTarget(GameObject go,int targetNetId);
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

        void SaveCharacterEquipment(ItemInfo[] equipments,long charaId);

        void SaveCharatcerInventory(ItemInfo[] items,long charaId);

        void RpcSendTargetToServer(uint netId);

        void RpcSendMoveToServer(Move move);

        void RpcSendSkillToServer(int skillId);

        GameObject[] FindUnitPrefabs();
    }
}