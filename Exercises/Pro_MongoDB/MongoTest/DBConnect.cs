using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;

namespace App
{
	public class Con
	{
		private static MongoClient mongoClient = null;
		private static IMongoDatabase database = null;
		private static Con _instance = null;

		// 静态构造函数实现单例，在创建第一个实例或引用任何静态成员之前，由.NET自动调用
		// 参考阅读 https://www.cnblogs.com/zh7791/p/7930342.html
		static Con(){

			_instance = new Con();

			// 连接数据库
			mongoClient = new MongoClient("mongodb://127.0.0.1:27017/");
            database = mongoClient.GetDatabase("MMOGame01");
		}

		public static Con db{
			get{
				return _instance;
			}
		}

		public IMongoCollection<T> GetCollection<T>(string name)
		{
			return database.GetCollection<T>(name);
		}

        public async Task<List<T>> QueryJson<T>(string json)
	    {
            FilterDefinition<T> filterDefinition = new JsonFilterDefinition<T>(json);
            IAsyncCursor<T> cursor = await database.GetCollection<T>(typeof(T).Name).FindAsync(filterDefinition);
            return await cursor.ToListAsync();
	    }

		// 保存更新数据对象
		public async Task Save<T>(T entity) where T : Entity
	    {
			if (entity == null) return;
			await database.GetCollection<T>(entity.GetType().Name)
						.ReplaceOneAsync(d => d.Id == entity.Id, entity, new ReplaceOptions { IsUpsert = true });
	    }
		public async Task Save<T>(List<T> entities) where T : Entity
	    {
			foreach (T entity in entities)
			{
				if (entity == null) continue;

				await database.GetCollection<T>(entity.GetType().Name)
						.ReplaceOneAsync(d => d.Id == entity.Id, entity, new ReplaceOptions { IsUpsert = true });
			}
	    }
        
    }
}