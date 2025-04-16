using System;
#if NOT_UNITY
using MongoDB.Bson.Serialization.Attributes;
#endif
using UnityEngine;
using MMOGame;
namespace ET
{
    public sealed class Unit: Entity, IAwake<int>
#if !NOT_UNITY
        ,IAwake<int,GameObject>
#endif
    {
        public long UserId { get; set;}
        public long CharaId { get; set; }

		// 玩家GateActorId,是网关User的实例id
        public long GActorId { get; set; }

        // 玩家ClientActorId,是网关session的实例id
        public long CActorId { get; set; }

#if NOT_UNITY
		public MMOGame.Player player {get;set;}
#else
        public Vector3 LastPosition;
        public GameObject GameObject;

#pragma warning disable ET0006
        public void Awake(GameObject gameObject)
		{
			this.GameObject = gameObject;
			this.GameObject.AddComponent<ComponentView>().Component = this;
		}
#pragma warning restore ET0006
#endif
		public Room room {get;set;}

        public int ConfigId; //配置表id

#if NOT_UNITY
        [BsonIgnore]
#endif
        public UnitType Type => (UnitType)this.Config.Type;
#if NOT_UNITY
        [BsonIgnore]
#endif
        public UnitConfig Config => UnitConfigCategory.Instance.Get(this.ConfigId);

        public float MoveSpeed;

        public MMOGame.MoveState MoveState;

        private Vector3 position; //坐标

        public Vector3 Position
        {
            get => this.position;
            set
            {
                this.position = value;
                Game.EventSystem.Publish(new EventType.ChangePosition() { Unit = this });
            }
        }
#if NOT_UNITY
        [BsonIgnore]
#endif
        public Vector3 Forward
        {
            get => this.Rotation * Vector3.forward;
            set => this.Rotation = Quaternion.LookRotation(value, Vector3.up);
        }

        private Quaternion rotation;
        public Quaternion Rotation
        {
            get => this.rotation;
            set
            {
                this.rotation = value;
                Game.EventSystem.Publish(new EventType.ChangeRotation() {Unit = this});
            }
        }
    }
}