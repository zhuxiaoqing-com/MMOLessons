using System;
using System.Collections.Generic;
using System.Reflection;
namespace Core{
    
    public sealed class EventSystem
	{
        private static EventSystem _instance;
        public static EventSystem instance
		{
			get
			{
				return _instance ?? (_instance = new EventSystem());
			}
		}
        private readonly UnOrderMultiMap<Type,IStartSystem> startSystems = new UnOrderMultiMap<Type,IStartSystem>();
        
        // 扫描添加的程序集中的ObjectSystemAttribute对象
        public void Add(Assembly assembly)
		{
			
            foreach (Type type in assembly.GetTypes())
            {
                object[] objects = type.GetCustomAttributes(typeof(ObjectSystemAttribute), false);
                if (objects.Length == 0)
                {
                    continue;
                }

                IStartSystem startSystem = Activator.CreateInstance(type) as IStartSystem;
                this.startSystems.Add(startSystem.Type(),startSystem);
				// switch (obj)
				// {
				// 	case IStartSystem startSystem:
				// 		this.startSystems.Add(startSystem.Type(),startSystem);
				// 		break;
				// }
            }
			
        }

        // 调用组件的Start方法
        public void Start(Component component)
		{
			if(startSystems.Count==0){
                return;
            }
            List<IStartSystem> iStartSystems = this.startSystems[component.GetType()];
            if (iStartSystems == null)
            {
                return;
            }
            
            foreach (IStartSystem iStartSystem in iStartSystems)
            {
                try
                {
                    iStartSystem.Run(component);
                    // startSystems.Remove(component.GetType());
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }

            startSystems.Remove(component.GetType());
			
		}
    }
}