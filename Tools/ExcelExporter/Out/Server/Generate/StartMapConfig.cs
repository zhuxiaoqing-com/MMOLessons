using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using ProtoBuf;

namespace ET
{
    [ProtoContract]
    [Config]
    public partial class StartMapConfigCategory : ProtoObject
    {
        public static StartMapConfigCategory Instance;
		
        [ProtoIgnore]
        [BsonIgnore]
        private Dictionary<int, StartMapConfig> dict = new Dictionary<int, StartMapConfig>();
		
        [BsonElement]
        [ProtoMember(1)]
        private List<StartMapConfig> list = new List<StartMapConfig>();
		
        public StartMapConfigCategory()
        {
            Instance = this;
        }
		
		[ProtoAfterDeserialization]
        public void AfterDeserialization()
        {
            foreach (StartMapConfig config in list)
            {
                this.dict.Add(config.Id, config);
            }
            list.Clear();
            this.EndInit();
        }
		
        public StartMapConfig Get(int id)
        {
            this.dict.TryGetValue(id, out StartMapConfig item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (StartMapConfig)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, StartMapConfig> GetAll()
        {
            return this.dict;
        }

        public StartMapConfig GetOne()
        {
            if (this.dict == null || this.dict.Count <= 0)
            {
                return null;
            }
            return this.dict.Values.GetEnumerator().Current;
        }
    }

    [ProtoContract]
	public partial class StartMapConfig: ProtoObject, IConfig
	{
        		[ProtoMember(1, IsRequired  = true)]
		public int Id { get; set; }
		[ProtoMember(2, IsRequired  = true)]
		public int Process { get; set; }
		[ProtoMember(3, IsRequired  = true)]
		public int MapIndex { get; set; }
		[ProtoMember(4, IsRequired  = true)]
		public string MapName { get; set; }


		[ProtoAfterDeserialization]
        public void AfterDeserialization()
        {
            this.EndInit();
        }
	}
}
