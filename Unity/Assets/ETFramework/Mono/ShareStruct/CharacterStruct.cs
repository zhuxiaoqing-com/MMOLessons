using System;
namespace MMOGame
{
	[Serializable]
	public struct CharacterInfo
	{
		public long Id{ get; set; }
		public string Name{get;set;}
		public long UserId { get; set; }
		public int Zone { get; set; }
		public string Sex { get; set; }
		public string Class { get; set; }
		public string Race { get; set; }
		public int Level { get; set; }
		public long Experience { get; set; }
		public int Money { get; set; }
		public int Mail { get; set; }
		public string Title { get; set; }
		public long Map { get; set; }
		public long Region { get; set; }
		public float X { get; set; }
		public float Y { get; set; }
		public float Z { get; set; }
		public long SkillExperience { get; set; }
		public int Health { get;set;}
		public int Mana {get;set;}
		public ItemInfo[] Equipments {get;set;}

		public InventoryInfo Inventory {get;set;}

		public long UnitId {get;set;}
		public uint NetId {get;set;}
	}
}