using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;
#if SERVER
using MongoDB.Bson.Serialization.Attributes;
#endif

namespace ET
{
#if SERVER
	[ObjectSystem]
	public class UnitAwakeSystem : AwakeSystem<Unit,int>
	{
		public override void Awake(Unit self, int configId)
		{
			self.ConfigId = configId;
		}
	}
	
	[BsonIgnoreExtraElements]
	public sealed class Unit: Entity
	{
		public int ConfigId; //配置表id

		[BsonIgnore]
        public UnitConfig Config => UnitConfigCategory.Instance.Get(this.ConfigId);
		public long UserId { get; set;}
        public long CharaId { get; set; }

		// public Player player {get;set;}
		// public Room room {get;set;}

		public override void Dispose()
		{
			if (this.IsDisposed)
			{
				return;
			}

			base.Dispose();
		}
	}
#else
	[ObjectSystem]
	public class UnitAwakeSystem : AwakeSystem<Unit, GameObject,int>
	{
		public override void Awake(Unit self, GameObject gameObject, int configId)
		{
			self.Awake(gameObject);
			self.ConfigId = configId;
		}
	}
	
	[HideInHierarchy]
	public sealed class Unit: Entity
	{
		public GameObject GameObject;
		public long UserId { get; set;}
        public long CharaId { get; set; }

		public int ConfigId{get; set;}
		public void Awake(GameObject gameObject)
		{
			this.GameObject = gameObject;
			this.GameObject.AddComponent<ComponentView>().Component = this;
		}
		
		public Vector3 Position
		{
			get
			{
				return GameObject.transform.position;
			}
			set
			{
				GameObject.transform.position = value;
			}
		}

		public Quaternion Rotation
		{
			get
			{
				return GameObject.transform.rotation;
			}
			set
			{
				GameObject.transform.rotation = value;
			}
		}

		public override void Dispose()
		{
			if (this.IsDisposed)
			{
				return;
			}

			base.Dispose();
		}
	}
#endif
}
