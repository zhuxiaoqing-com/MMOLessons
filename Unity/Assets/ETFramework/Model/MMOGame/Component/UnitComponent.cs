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
#endif
		public readonly Dictionary<long, Unit> idUnits = new Dictionary<long, Unit>();
		public int Count
		{
			get
			{
				return this.idUnits.Count;
			}
		}
#if !SERVER
		[ObjectSystem]
		public class UnitComponentSystem : AwakeSystem<UnitComponent>
		{
			public override void Awake(UnitComponent self)
			{
				self.Awake();
			}
		}
		public static UnitComponent Instance { get; private set; }
		public Unit MyUnit;
		public void Awake()
		{
			Instance = this;
		}
#endif
		public override void Dispose()
		{
			if (this.IsDisposed)
			{
				return;
			}
			base.Dispose();

			foreach (Unit unit in this.idUnits.Values)
			{
				unit.Dispose();
			}
			this.idUnits.Clear();
			#if !SERVER
			Instance = null;
			#endif
		}

		public void Add(Unit unit)
		{
			this.idUnits.Add(unit.Id, unit);
			#if !SERVER
			unit.Parent = this;
			#endif
		}

		public Unit Get(long id)
		{
			this.idUnits.TryGetValue(id, out Unit unit);
			return unit;
		}

		public void Remove(long id)
		{
			Unit unit;
			this.idUnits.TryGetValue(id, out unit);
			this.idUnits.Remove(id);
			unit?.Dispose();
		}

		public void RemoveNoDispose(long id)
		{
			this.idUnits.Remove(id);
		}

		public Unit[] GetAll()
		{
			return this.idUnits.Values.ToArray();
		}
	}
}