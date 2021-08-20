using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace App
{
	[BsonIgnoreExtraElements]
	public partial class Entity 
	{
        // [BsonId]
        // public ObjectId _id { get; set; }

        [BsonId]
		public long Id { get; set; }

        private long _InstanceId=0;

        [BsonIgnore]
		public long InstanceId { 
            get{
                if (_InstanceId == 0)
				{
					_InstanceId = IdGenerater.GenerateId();
				}
                return _InstanceId;
            }
        }

		public Entity()
		{
		}
    }
}