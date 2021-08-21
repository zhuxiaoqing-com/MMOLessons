using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ETModel;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace ETHotfix
{
	[ObjectSystem]
	public class DBComponentAwakeSystem : AwakeSystem<DBComponent>
	{
		public override void Awake(DBComponent self)
		{
			self.Awake();
		}
	}
	
	public static class DBComponentSystem
	{
		public static async Task Save<T>(this DBComponent self, T entity) where T : Entity
	    {
		    if (entity == null) return;

			await self.GetCollection(entity.GetType().Name).ReplaceOneAsync(d => d.Id == entity.Id,
						entity, new UpdateOptions { IsUpsert = true });
	    }

		public static async Task Save<T>(this DBComponent self,List<T> entities) where T : Entity
		{
			foreach (T entity in entities)
			{
				if (entity == null) continue;

				await self.GetCollection<T>(entity.GetType().Name)
				.ReplaceOneAsync(d => d.Id == entity.Id, entity, new UpdateOptions { IsUpsert = true });
			}
		}

	    public static async Task Delete<T>(this DBComponent self,long id) where T: Entity
	    {
	        await self.GetCollection<T>(typeof(T).Name).DeleteOneAsync(i => i.Id == id);
	    }
 
        public static async Task DeleteAll<T>(this DBComponent self)
	    {
	        var filter = Builders<T>.Filter.Empty;
	        await self.GetCollection<T>(typeof(T).Name).DeleteManyAsync(filter);
	    }
 
	    public static async Task DeleteMany<T>(this DBComponent self, Expression<Func<T, bool>> filter)
	    {
	        await self.GetCollection<T>(typeof(T).Name).DeleteManyAsync(filter);
	    }

        // id查询
		public static async Task Query<T>(this DBComponent self,long id) where T: Entity
        {
			IAsyncCursor<T> cursor = await self.GetCollection<T>(typeof(T).Name).FindAsync(d => d.Id == id);
			await cursor.FirstOrDefaultAsync();
        }

        // id多集合查询
        public static async Task Query(this DBComponent self, long id, List<string> collectionNames, List<Entity> result)
	    {
		    if (collectionNames.Count == 0) return;
		    
            foreach (string collectionName in collectionNames)
            {
                IAsyncCursor<Entity> cursor = await self.GetCollection(collectionName).FindAsync(d => d.Id == id) as IAsyncCursor<Entity>;
                Entity e = await cursor.FirstOrDefaultAsync();

                if (e == null)continue;
                result.Add(e);
            }
	    }

        // 表达式查询
        public static async Task<List<T>> Query<T>(this DBComponent self, Expression<Func<T, bool>> filter)
			    where T : Entity
	    {
			IAsyncCursor<T> cursor = await self.GetCollection<T>(typeof(T).Name).FindAsync(filter);
			return await cursor.ToListAsync();
	    }

        // json查询
        public static async ETTask<List<T>> QueryJson<T>(this DBComponent self, string json) where T : Entity
	    {
            var filter = new JsonFilterDefinition<T>(json);
            IAsyncCursor<T> cursor = await self.GetCollection<T>(typeof(T).Name).FindAsync(filter);
            return await cursor.ToListAsync();
	    }
    }
}