using System.Collections.Generic;
using System.Linq;
using ET;
namespace MMOGame
{
	public class RoleComponentSystem : AwakeSystem<RoleComponent>
	{
		public override void Awake(RoleComponent self)
		{
			self.Awake();
		}
	}
	
	public class RoleComponent : ET.Entity
	{
		public static RoleComponent Instance { get; private set; }
		
		private readonly Dictionary<long, RoleBase> idRoles = new Dictionary<long, RoleBase>();

		public void Awake()
		{
			Instance = this;
		}
		
		public void Add(RoleBase role)
		{
			this.idRoles.Add(role.Id, role);
		}

		public RoleBase Get(long id)
		{
			this.idRoles.TryGetValue(id, out RoleBase role);
			return role;
		}

		public void Remove(long id)
		{
			this.idRoles.Remove(id);
			RoleBase p = this.GetChild<RoleBase>(id);
            p?.Dispose();
		}

		public int Count
		{
			get
			{
				return this.idRoles.Count;
			}
		}

		public RoleBase[] GetAll()
		{
			return this.idRoles.Values.ToArray();
		}

		public override void Dispose()
		{
			if (this.IsDisposed)
			{
				return;
			}
			
			base.Dispose();

			foreach (RoleBase sprite in this.idRoles.Values)
			{
				sprite.Dispose();
			}

			Instance = null;
		}
	}
}