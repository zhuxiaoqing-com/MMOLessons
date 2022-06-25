using System;
using ET;
namespace MMOGame
{
    public struct SpriteInfo
	{
		
		public string Class { get; set; }

		public string Name { get; set; }

		public string Type { get; set; }

		public Vector3Info Position { get; set; }

		public float Rotation { get; set; }

		public int MapId { get; set; }

		public int TaskId { get; set; }

		public int BattleState { get; set; }

		public long PickingsId { get; set; }

		public int NetId { get; set; }

	}

}