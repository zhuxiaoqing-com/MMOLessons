using System.Collections.Generic;
using System.Linq;
using ET;
namespace MMOGame
{
	public class SpriteComponentSystem : AwakeSystem<SpriteComponent>
	{
		public override void Awake(SpriteComponent self)
		{
			self.Awake();
		}
	}
	
	public class SpriteComponent : Component
	{
		public static SpriteComponent Instance { get; private set; }
		
		private readonly Dictionary<long, Sprite> idSprites = new Dictionary<long, Sprite>();

		public void Awake()
		{
			Instance = this;
		}
		
		public void Add(Sprite sprite)
		{
			this.idSprites.Add(sprite.Id, sprite);
		}

		public Sprite Get(long id)
		{
			this.idSprites.TryGetValue(id, out Sprite sprite);
			return sprite;
		}

		public void Remove(long id)
		{
			this.idSprites.Remove(id);
			Sprite p = this.GetChild<Sprite>(id);
            p?.Dispose();
		}

		public int Count
		{
			get
			{
				return this.idSprites.Count;
			}
		}

		public Sprite[] GetAll()
		{
			return this.idSprites.Values.ToArray();
		}

		public override void Dispose()
		{
			if (this.IsDisposed)
			{
				return;
			}
			
			base.Dispose();

			foreach (Sprite sprite in this.idSprites.Values)
			{
				sprite.Dispose();
			}

			Instance = null;
		}
	}
}