using System.Collections.Generic;
using System.Linq;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Options;
using ET;

namespace MMOGame
{
	public class UnitComponent: Component,IAwake,IDestroy
	{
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
		
	}
}