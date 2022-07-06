using System;
using System.Net;
using System.Reflection;
using MMOGame;
namespace ET
{
    /// <summary>
    /// 获取网络session等辅助方法
    /// </summary>
    public static class NetMgr
    {
        // zoneScene
        public static Scene zoneScene;

        // roomMgr
        public static RoomManagerComponent roomMgr;
        public static Room mapRoom;

        public static bool pingMap = false;

        // NetComponent
        public static NetKcpComponent NetKcp;

        /// 网关session
        public static string gateAddress;
        
        public static Session _gate;
        public static Session NewGate{
            get{
                if(_gate!=null&&_gate.GetComponent<PingComponent>()!=null) _gate.RemoveComponent<PingComponent>();
                _gate = NetKcp.Create(NetworkHelper.ToIPEndPoint(gateAddress));
                _gate.AddComponent<PingComponent>();
                return _gate;
            }
        }
        
        public static Session Gate{
            get{ 
                return  _gate;
            }
        }

        /// 创建Session
        public static Session CreateSession(string address){
            return  NetKcp.Create(NetworkHelper.ToIPEndPoint(address));;
        }

        /// realm请求可调用
        public static async ETTask<IResponse> CallRealm(IRequest request)
        {
            Session session = null;
            try {
                session = CreateSession(ConstValue.LoginAddress);
                return await session.Call(request);
            } finally {
                session?.Dispose();
            }
        }

        // 可以有多个Entry入口对象，这样就可以找到不同的程序集进入不同的入口对象
        public static Assembly GetEntry(string target){
            Assembly netAssembly = null;
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                string assemblyName = $"{assembly.GetName().Name}.dll";
                if (assemblyName != target) continue;
                netAssembly = assembly;
                break;
            }
            return netAssembly;
        }
    }
}