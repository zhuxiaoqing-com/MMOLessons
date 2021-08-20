using System;
using System.Collections.Generic;
using System.Reflection;
namespace Core{
    // 理解分清：编译时(compile-time)，运行时(runtime)
    // 编译阶段创建: new 
    // 运行阶段创建: Activator.CreateInstance(Type)，GameObject.Instantiate(object)
                // 通过字符串名创建对象。 .GetType("objectName")
                // Type:元数据类型。 .GetType(),typeof()都是返回Type
    // 编译时常量和运行时常量
                // C# 规定参数的默认值必须是编译时常量值。
                // 参数的默认值类型可以是 C# 基元类型:
                        // sbyte / byte / short / ushort /int /uint / long / ulong / char / float / double / bool / decimal /object / string
                // Color 这个枚举类属于运行时常量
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

        // UnOrderMultiMap 无序多重容器：
        // 比如这里是，可以用同一个key，把多个IStartSystem对象存在一个List中
        // this.startSystems.Add(startSystem.Type(),startSystem);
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

                // UnOrderMultiMap 无序多重容器：
                // 比如这里是，可以用同一个key，把多个IStartSystem对象存在一个List中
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
			if(startSystems.Count==0) return;
            
            List<IStartSystem> iStartSystems = this.startSystems[component.GetType()];

            if (iStartSystems == null) return;
            foreach (IStartSystem iStartSystem in iStartSystems)
            {
                try
                {
                    iStartSystem.Run(component);
                    // startSystems.Remove(component.GetType()); // 思考：写在这有什么问题？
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