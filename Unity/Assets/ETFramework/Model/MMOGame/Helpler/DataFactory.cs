#if SERVER
using System;
using MongoDB.Bson.Serialization.Attributes;
using ET;
namespace MMOGame
{
    [BsonIgnoreExtraElements]
    public class Data{
        [BsonIgnoreIfDefault]
		[BsonDefaultValue(0L)]
		[BsonElement]
		[BsonId]
        public long Id {get;set;}

        [BsonIgnoreIfNull]
        public string Name {get;set;}

    }
    public static class DataFactory
    {
        public static T CreateWithId<T>() where T : Data
        {
            Type type = typeof (T);
            T data = (T)Activator.CreateInstance(type);;
            data.Id = IdGenerate.GenerateId();
            
            return data;
        }
        public static T CreateWithId<T>(string name) where T : Data
        {
            Type type = typeof (T);
            T data = (T)Activator.CreateInstance(type);;
            data.Id = IdGenerate.GenerateId();
            data.Name = name;
            
            return data;
        }

        public static T CreateWithId<T>(long id,string name) where T : Data
        {
            Type type = typeof (T);
            T data = (T)Activator.CreateInstance(type);;
            data.Id = id;
            data.Name = name;
            
            return data;
        }
        
    }
}
#endif