using System;

namespace App
{
	public static class EntityFactory
	{
        public static T Create<T>() where T : Entity
		{
			Type type = typeof (T);
			T entity;
			
			entity = (T)Activator.CreateInstance(type);	
	
			entity.Id = entity.InstanceId;
			
			return entity;
		}
    }
}