using System.Collections.Generic;
#if NOT_UNITY
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Options;
#endif

namespace ET
{
	public class UnitComponent: ET.Entity,IAwake,IDestroy
	{
		public Unit MyUnit;
		
#if NOT_UNITY
		[BsonElement]
		[BsonDictionaryOptions(DictionaryRepresentation.ArrayOfArrays)]
#endif
		public readonly Dictionary<long, Unit> idUnits = new Dictionary<long, Unit>();
		public int Count
		{
			get
			{
				return this.idUnits.Count;
			}
		}

		// 用于Model中的对象获取
		public Unit GetUnit(long id)
        {
            idUnits.TryGetValue(id, out Unit unit);
            return unit;
        }
		
	}
}