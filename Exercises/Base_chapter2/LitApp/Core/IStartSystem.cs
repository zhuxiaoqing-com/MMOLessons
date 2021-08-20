using System;
namespace Core{

    public interface IStartSystem
	{
        Type Type();

        // 通过Run接口传入组件的实例，不就可以调用组件扩展方法了
		void Run(object o);
	}

    public abstract class StartSystem<T> : IStartSystem
	{
        public Type Type()
		{
			return typeof(T);
		}
		public void Run(object o)
		{
			this.Start((T)o);
		}
		public abstract void Start(T self);
	}
}