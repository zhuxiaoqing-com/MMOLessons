using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Mirror
{
    // 网络身份组件
    // 暂时只定义少量属性和方法，可验证网络身份是否当前角色
    [DisallowMultipleComponent]
    public sealed class NetworkIdentity : MonoBehaviour
    {
        // 判断此netIdentity 是否是MMOManager.localIdentity
        public bool isLocalPlayer => RPGManager.localIdentity == this;

        // 关于FormerlySerializedAs 可查看了解 https://www.xuanyusong.com/archives/3823
        // 如果还没遇到同样问题先放过，遇到时记得用
        [FormerlySerializedAs("m_SceneId"), HideInInspector]
        public ulong sceneId;

        [HideInInspector]public Entity entity;
        [SerializeField] public uint netId ;
        public bool hasAuthority ;
        public static readonly Dictionary<uint, NetworkIdentity> spawned = new Dictionary<uint, NetworkIdentity>();

        public void Start()
        {
            entity = this.gameObject.GetComponent<Entity>();
        }

        public static NetworkIdentity Get(uint netid){
            if (spawned.TryGetValue(netid, out NetworkIdentity identity))
            {
                return identity;
            }
            else
            {
                return null;
            }
        }


        [SerializeField] bool hasSpawned;
        public bool SpawnedFromInstantiate { get; private set; }

        void Awake()
        {
            // if (hasSpawned)
            // {
            //     SpawnedFromInstantiate = true;
            //     Destroy(gameObject);
            // }

            hasSpawned = true;
        }

        public void OnSpawned(uint id)
        {
            netId = id;

            // add to spawned
            spawned[netId] = this;
        }

        void OnValidate()
        {
            // 使用 Instantiate 时不调用OnValidate，因此我们可以利用这一点
            // 确保创建前hasSpawned是false
            hasSpawned = false;
        }

        internal void Reset()
        {
            hasSpawned = false;
            netId = 0;
        }

        void OnDestroy()
        {
            if (SpawnedFromInstantiate)
                return;

            // ===> 移除网络Identity对象
            spawned.Remove(this.netId);
        }
        
    }
}