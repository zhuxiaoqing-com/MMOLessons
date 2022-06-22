using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using ProtoBuf;

namespace ET
{
    [ProtoContract]
    [Config]
    public partial class SpriteConfigCategory : ProtoObject
    {
        public static SpriteConfigCategory Instance;
		
        [ProtoIgnore]
        [BsonIgnore]
        private Dictionary<int, SpriteConfig> dict = new Dictionary<int, SpriteConfig>();
		
        [BsonElement]
        [ProtoMember(1)]
        private List<SpriteConfig> list = new List<SpriteConfig>();
		
        public SpriteConfigCategory()
        {
            Instance = this;
        }
		
		public override void EndInit()
        {
            foreach (SpriteConfig config in list)
            {
                config.EndInit();
                this.dict.Add(config.Id, config);
            }            
            this.AfterEndInit();
        }
		
        public SpriteConfig Get(int id)
        {
            this.dict.TryGetValue(id, out SpriteConfig item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (SpriteConfig)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, SpriteConfig> GetAll()
        {
            return this.dict;
        }

        public SpriteConfig GetOne()
        {
            if (this.dict == null || this.dict.Count <= 0)
            {
                return null;
            }
            return this.dict.Values.GetEnumerator().Current;
        }
    }

    [ProtoContract]
	public partial class SpriteConfig: ProtoObject, IConfig
	{
        		[ProtoMember(1, IsRequired  = true)]
		public int Id { get; set; }
		[ProtoMember(2, IsRequired  = true)]
		public string Type { get; set; }
		[ProtoMember(3, IsRequired  = true)]
		public string Class { get; set; }
		[ProtoMember(4, IsRequired  = true)]
		public int MapId { get; set; }
		[ProtoMember(5, IsRequired  = true)]
		public string Name { get; set; }
		[ProtoMember(6, IsRequired  = true)]
		public string Desc { get; set; }
		[ProtoMember(7, IsRequired  = true)]
		public float Rotation { get; set; }
		[ProtoMember(8, IsRequired  = true)]
		public float X { get; set; }
		[ProtoMember(9, IsRequired  = true)]
		public float Y { get; set; }
		[ProtoMember(10, IsRequired  = true)]
		public float Z { get; set; }
		[ProtoMember(11, IsRequired  = true)]
		public int Height { get; set; }
		[ProtoMember(12, IsRequired  = true)]
		public int Weight { get; set; }

	}
}
