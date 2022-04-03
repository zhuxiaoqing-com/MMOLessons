using System.Collections.Generic;
using UnityEngine;
using MMOGame;
using Mirror;
using ET;
// MMOManager单例，对网络层的管理与调用
namespace Mirror
{
    
    public partial class MMOManager : MonoBehaviour,IMMOManager
    {
        public static MMOManager Instance { get; private set; }
        long _CharaId = 0;
        
        public void Awake()
        {
            if (Instance == null) Instance = this;
            Mgr.MMO = Instance as IMMOManager;
        }

        public long CharaId
        {
            get{
                return _CharaId;
            }
            set{
                _CharaId = value;
            }
        }

        public void Login(string account, string password){
            RealmHelper.Login(account,password).Coroutine();
        }

        public void Register(string account, string password){
            RealmHelper.Register(account,password).Coroutine();
        }

        public void LoadCharacters(){
            GateHelper.GetCharacters().Coroutine();
        }

        public void CreateCharacter(string name,string className){
            GateHelper.CreateCharacter(name,className).Coroutine();
        }

        public void EnterMap(){
            MapHelper.EnterMapAsync().Coroutine();
        }

        public void Logout()
        {
            GateHelper.Logout().Coroutine();
        }

        public void RpcQuitWorld(){
            MapHelper.Back2LobbyAsync().Coroutine();
        }

        public void SaveCharacterEquipment(MMOGame.ItemInfo[] equipments,long charaId)
        {
            MapHelper.SaveCharacterEquipment(equipments,charaId).Coroutine();
        }

        public void SaveCharatcerInventory(MMOGame.ItemInfo[] items,long charaId)
        {
            MapHelper.SaveCharatcerInventory(items,charaId).Coroutine();;
        }

        public void RpcSendTargetToServer(uint netId){
            MapHelper.SendTargetMessage(netId).Coroutine();
        }

        public void RpcSendMoveToServer(Move move)
        {
            //MapHelper.SendMoveMessage(move);
        }

        public void RpcSendSkillToServer(int skillId)
        {
            //MapHelper.SendSkillMessage(skillId).Coroutine();
        }

        /// 从资源中取得玩家,怪物等角色预制对象
        public GameObject[] FindUnitPrefabs()
        {
			GameObject[] prefabs = UnitResources.GetAll("Unit");
            return prefabs;
        }

    }
}