using System.Collections.Generic;
using UnityEngine;
using MMOGame;
using ET;
// MMOManager单例，对网络层的管理与调用
// 地图场景中相关接口实现
namespace Mirror
{
    public partial class MMOManager : MonoBehaviour
    {
        public void EnterMap(){
            MapHelper.EnterMapAsync().Coroutine();
        }

        public void QuitWorld(){
            MapHelper.Back2LobbyAsync().Coroutine();
        }

    }
}