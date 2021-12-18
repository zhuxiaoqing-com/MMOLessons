using System.Collections.Generic;
using System.Linq;
#if SERVER
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Options;
#endif
using ET;

namespace MMOGame
{
	public class UnitComponent: Component
	{
#if SERVER	
	
		[BsonElement]
		[BsonDictionaryOptions(DictionaryRepresentation.ArrayOfArrays)]
		public readonly Dictionary<long, Unit> idUnits = new Dictionary<long, Unit>();
		public int Count
		{
			get
			{
				return this.idUnits.Count;
			}
		}
		public Unit Get(long id)
		{
			this.idUnits.TryGetValue(id, out Unit unit);
			return unit;
		}
#else 
		[ObjectSystem]
		public class UnitComponentSystem : AwakeSystem<UnitComponent>
		{
			public override void Awake(UnitComponent self)
			{
				self.Awake();
			}
		}
		public static UnitComponent Instance { get; private set; }
		//public Unit MyUnit;
		public void Awake()
		{
			Instance = this;
		}
#endif
	}
}