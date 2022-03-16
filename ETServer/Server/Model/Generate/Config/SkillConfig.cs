using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using ProtoBuf;

namespace ET
{
    [ProtoContract]
    [Config]
    public partial class SkillConfigCategory : ProtoObject
    {
        public static SkillConfigCategory Instance;
		
        [ProtoIgnore]
        [BsonIgnore]
        private Dictionary<int, SkillConfig> dict = new Dictionary<int, SkillConfig>();
		
        [BsonElement]
        [ProtoMember(1)]
        private List<SkillConfig> list = new List<SkillConfig>();
		
        public SkillConfigCategory()
        {
            Instance = this;
        }
		
		public override void EndInit()
        {
            foreach (SkillConfig config in list)
            {
                config.EndInit();
                this.dict.Add(config.Id, config);
            }            
            this.AfterEndInit();
        }
		
        public SkillConfig Get(int id)
        {
            this.dict.TryGetValue(id, out SkillConfig item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (SkillConfig)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, SkillConfig> GetAll()
        {
            return this.dict;
        }

        public SkillConfig GetOne()
        {
            if (this.dict == null || this.dict.Count <= 0)
            {
                return null;
            }
            return this.dict.Values.GetEnumerator().Current;
        }
    }

    [ProtoContract]
	public partial class SkillConfig: ProtoObject, IConfig
	{
        		[ProtoMember(1, IsRequired  = true)]
		public int Id { get; set; }
		[ProtoMember(2, IsRequired  = true)]
		public string Type { get; set; }
		[ProtoMember(3, IsRequired  = true)]
		public string Class { get; set; }
		[ProtoMember(4, IsRequired  = true)]
		public int IsPassive { get; set; }
		[ProtoMember(5, IsRequired  = true)]
		public string Name { get; set; }
		[ProtoMember(6, IsRequired  = true)]
		public string Desc { get; set; }
		[ProtoMember(7, IsRequired  = true)]
		public int LearnDefault { get; set; }
		[ProtoMember(8, IsRequired  = true)]
		public int LearnPoint { get; set; }
		[ProtoMember(9, IsRequired  = true)]
		public int requiredLevel { get; set; }
		[ProtoMember(10, IsRequired  = true)]
		public string requiredWeapon { get; set; }
		[ProtoMember(11, IsRequired  = true)]
		public int maxLevel { get; set; }
		[ProtoMember(12, IsRequired  = true)]
		public int costs { get; set; }
		[ProtoMember(13, IsRequired  = true)]
		public int skillValue { get; set; }
		[ProtoMember(14, IsRequired  = true)]
		public int bonusPerLevel { get; set; }
		[ProtoMember(15, IsRequired  = true)]
		public float castTime { get; set; }
		[ProtoMember(16, IsRequired  = true)]
		public float cooldown { get; set; }

	}
}
