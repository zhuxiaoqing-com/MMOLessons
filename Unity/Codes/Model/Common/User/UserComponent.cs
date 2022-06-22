using System.Collections.Generic;
using System.Linq;
namespace ET
{
    [ObjectSystem]
    public class AwakeSystem : AwakeSystem<UserComponent>
    {
        public override void Awake(UserComponent self)
        {
            self.Awake();
        }
    }
    
    public class UserComponent : Entity, IAwake, IDestroy
    {
        public long MyId;
        public static UserComponent Instance { get; private set; }
        private readonly Dictionary<long, User> idUsers = new Dictionary<long, User>();

        public void Awake()
		{
			Instance = this;
		}

        public void Add(User user)
        {
            if(Get(user.Id) == null)
            {
                this.idUsers.Add(user.Id, user);
            }
            else
            {
                Log.Error("重复登录！");
            }
        }

        public User Get(long id)
        {
            this.idUsers.TryGetValue(id, out User user);
            return user;
        }

        public void Remove(long id)
        {
            this.idUsers.Remove(id);
            User u = this.GetChild<User>(id);
            u?.Dispose();
        }

        public User[] GetAll()
        {
            return this.idUsers.Values.ToArray();
        }

        public int Count
        {
            get
            {
                return this.idUsers.Count;
            }
        }

        public override void Dispose()
        {
            if (this.IsDisposed)
            {
                return;
            }
            base.Dispose();

            foreach (User user in this.idUsers.Values)
            {
                user.Dispose();
            }
            this.idUsers.Clear();
            Instance = null;
        }
    }
}