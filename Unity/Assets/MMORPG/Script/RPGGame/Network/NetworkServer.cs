using System;
using ET;
using UnityEngine;
// 这是客户端本地对具有网络身分对象的管理类
namespace Mirror
{
    public static class NetworkServer
    {
        internal static bool GetNetworkIdentity(GameObject go, out NetworkIdentity identity)
        {
            identity = go.GetComponent<NetworkIdentity>();
            if (identity == null)
            {
                Debug.LogError("GameObject " + go.name + " doesn't have NetworkIdentity.");
                return false;
            }
            return true;
        }

        
        /// <summary>
        /// 生成需要注册网络身份的物体
        /// </summary>
        /// <param name="obj">如技能特效物体,玩家角色...</param>
        public static void Spawn(GameObject obj,uint id=0)
        {
            if (VerifyCanSpawn(obj))
            {
                SpawnObject(obj,id);
            }
        }

        internal static void SpawnObject(GameObject obj,uint id=0)
        {
            NetworkIdentity identity = obj.GetComponent<NetworkIdentity>();
            if (identity == null)
            {
                Debug.LogError("SpawnObject " + obj + " 没有网络身份 ");
                return;
            }

            if (identity.SpawnedFromInstantiate)
            {
                // 如果是设置为不需要注册网络身份对象的,跳过
                return;
            }

            // 
            identity.OnSpawned(id);
        }

        /// <summary>
        /// 删除注册有网络身份的物体,并删除gameObject
        /// </summary>
        public static void Destroy(GameObject obj)
        {
            if (obj == null)
            {
                Log.Info("NetworkServer DestroyObject is null");
                return;
            }

            if (GetNetworkIdentity(obj, out NetworkIdentity identity))
            {
                DestroyObject(identity, true);
            }
        }

        /// <summary>
        /// 删除注册有网络身份的物体,不删除gameObject
        /// </summary>
        public static void UnSpawn(GameObject obj)
        {
            if (obj == null)
            {
                Log.Info("NetworkServer UnspawnObject is null");
                return;
            }

            if (GetNetworkIdentity(obj, out NetworkIdentity identity))
            {
                DestroyObject(identity, false);
            }
        }

        static void DestroyObject(NetworkIdentity identity, bool destroyObject)
        {
            Log.Info("DestroyObject instance:" + identity.netId);
            NetworkIdentity.spawned.Remove(identity.netId);

            // 不删除gameObject的情况
            if (destroyObject)
            {
                UnityEngine.Object.Destroy(identity.gameObject);
            }
            identity.Reset();
        }

        static bool VerifyCanSpawn(GameObject obj)
        {
            if (CheckForPrefab(obj))
            {
                Debug.LogErrorFormat("GameObject {0} 是预制体，不能Spawn.", obj.name);
                return false;
            }

            return true;
        }
        
        static bool CheckForPrefab(GameObject obj)
        {
#if UNITY_EDITOR
#if UNITY_2018_3_OR_NEWER
            return UnityEditor.PrefabUtility.IsPartOfPrefabAsset(obj);
#elif UNITY_2018_2_OR_NEWER
            return (UnityEditor.PrefabUtility.GetCorrespondingObjectFromSource(obj) == null) && (UnityEditor.PrefabUtility.GetPrefabObject(obj) != null);
#else
            return (UnityEditor.PrefabUtility.GetPrefabParent(obj) == null) && (UnityEditor.PrefabUtility.GetPrefabObject(obj) != null);
#endif
#else
            return false;
#endif
        }

    }
}
