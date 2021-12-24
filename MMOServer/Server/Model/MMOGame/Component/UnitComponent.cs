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
		[ObjectSystem]
		public class UnitComponentSystem : AwakeSystem<UnitComponent>
		{
			public override void Awake(UnitComponent self)
			{
				self.Awake();
			}
		}
		
#if SERVER	
		[BsonElement]
		[BsonDictionaryOptions(DictionaryRepresentation.ArrayOfArrays)]
#endif
		public readonly Dictionary<long, Unit> idUnits = new Dictionary<long, Unit>();
		public static UnitComponent Instance { get; private set; }
		public Unit MyUnit;
		public int Count
		{
			get
			{
				return this.idUnits.Count;
			}
		}

		public void Awake()
		{
			Instance = this;
		}
		
		public Unit Get(long id)
		{
			this.idUnits.TryGetValue(id, out Unit unit);
			return unit;
		}
		public Unit[] GetAll()
		{
			return this.idUnits.Values.ToArray();
		}
	}
}