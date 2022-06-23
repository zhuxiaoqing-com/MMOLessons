using System;
using System.Collections.Generic;

namespace ProtoBuf
{
    public class PType 
    {
		static PType m_Current;
		static PType Current
		{
			get
			{
				if (m_Current == null)
				{
					m_Current = new PType();
				}
				return m_Current;
			}
		}
		Dictionary<string, Type> m_Types = new Dictionary<string, Type>();

		private PType() { }
#if !NOT_UNITY
        private static Func<string, Type> getILRuntimeTypeFunc;

        private static ILRuntime.Runtime.Enviorment.AppDomain appdomain;

        
        public static void RegisterILRuntime(ILRuntime.Runtime.Enviorment.AppDomain domain, Func<string, Type> func)
        {
            appdomain = domain;
            getILRuntimeTypeFunc = func;
        }
#endif

		void RegisterTypeInternal(string metaName, Type type)
		{
			m_Types[metaName] = type;
			//if (!m_Types.ContainsKey(metaName))
			//     {
			//m_Types.Add(metaName,type);
			//     }
			//     else
			//throw new SystemException(string.Format("PropertyMeta : {0} is registered!",metaName));
		}

		Type FindTypeInternal(string metaName)
		{
			Type type = null;
			if (!m_Types.TryGetValue(metaName, out type))
			{
				throw new SystemException(string.Format("PropertyMeta : {0} is not registered!", metaName));
			}
			return type;
		}

		public static void RegisterType(string metaName, Type type)
		{
			Current.RegisterTypeInternal(metaName, type);
		}
	}
}