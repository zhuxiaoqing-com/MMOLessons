using System.Collections.Generic;
using UnityEngine;
using MMOGame;
using ET;
// MMOManager单例，对网络层的管理与调用
// 登录注册，创建加载角色相关接口实现
namespace Mirror
{
    public partial class MMOManager : MonoBehaviour
    {
        public void Login(string account, string password){
            //RealmHelper.Login(account,password).Coroutine();
        }

        public void Register(string account, string password){
            //RealmHelper.Register(account,password).Coroutine();
        }

        public void LoadCharacters(){
            //GateHelper.GetCharacters().Coroutine();
        }

        public void CreateCharacter(string name,string className){
            //GateHelper.CreateCharacter(name,className).Coroutine();
        }
    }
}