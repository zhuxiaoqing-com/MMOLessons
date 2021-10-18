using ET;
using ProtoBuf;
using System.Collections.Generic;
namespace ET
{
	[ResponseType(typeof(TestMessage_S2C))]
	[Message(TestOpcode.TestMessage_C2S)]
	[ProtoContract]
	public partial class TestMessage_C2S: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Info { get; set; }

		[ProtoMember(2)]
		public byte[] Route { get; set; }

		[ProtoMember(3)]
		public List<PhoneNumber> Phones = new List<PhoneNumber>();

		[ProtoMember(4)]
		public IDictionary<string, string> Attributes { get; set; }

	}

	[Message(TestOpcode.TestMessage_S2C)]
	[ProtoContract]
	public partial class TestMessage_S2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public string Message { get; set; }

	}

	[Message(TestOpcode.PhoneNumber)]
	[ProtoContract]
	public partial class PhoneNumber: Object
	{
		[ProtoMember(1)]
		public string Number { get; set; }

		[ProtoMember(2)]
		public PhoneType Type { get; set; }

	}

	[ProtoContract]
	public enum PhoneType: int
	{ MOBILE = 1, HOME = 2, WORK = 3, }

	[ResponseType(typeof(TestCharacter_G2C))]
	[Message(TestOpcode.TestGetCharacter_C2G)]
	[ProtoContract]
	public partial class TestGetCharacter_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public long CharaId { get; set; }

	}

	[Message(TestOpcode.TestCharacter_G2C)]
	[ProtoContract]
	public partial class TestCharacter_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public CharacterInfo Character { get; set; }

	}

	[ResponseType(typeof(LoginGate_G2C))]
	[Message(TestOpcode.LoginGate_C2G)]
	[ProtoContract]
	public partial class LoginGate_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long Key { get; set; }

	}

	[Message(TestOpcode.LoginGate_G2C)]
	[ProtoContract]
	public partial class LoginGate_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[ResponseType(typeof(Login_R2C))]
	[Message(TestOpcode.Login_C2R)]
	[ProtoContract]
	public partial class Login_C2R: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Account { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

	}

	[Message(TestOpcode.Login_R2C)]
	[ProtoContract]
	public partial class Login_R2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string Address { get; set; }

		[ProtoMember(2)]
		public long Key { get; set; }

		[ProtoMember(3)]
		public string GateApp { get; set; }

	}

	[Message(TestOpcode.Logout_C2G)]
	[ProtoContract]
	public partial class Logout_C2G: Object, IMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(TestOpcode.KickOutPlayer_R2C)]
	[ProtoContract]
	public partial class KickOutPlayer_R2C: Object, IMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(typeof(Register_R2C))]
	[Message(TestOpcode.Register_C2R)]
	[ProtoContract]
	public partial class Register_C2R: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Account { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

		[ProtoMember(3)]
		public int Partition { get; set; }

	}

	[Message(TestOpcode.Register_R2C)]
	[ProtoContract]
	public partial class Register_R2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(typeof(GetGamerInfo_G2C))]
	[Message(TestOpcode.GetGamerInfo_C2G)]
	[ProtoContract]
	public partial class GetGamerInfo_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(TestOpcode.GetGamerInfo_G2C)]
	[ProtoContract]
	public partial class GetGamerInfo_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string UserName { get; set; }

		[ProtoMember(2)]
		public long Phone { get; set; }

		[ProtoMember(3)]
		public string Email { get; set; }

		[ProtoMember(4)]
		public string Sex { get; set; }

		[ProtoMember(5)]
		public string Title { get; set; }

	}

	[ResponseType(typeof(SetGamerInfo_G2C))]
	[Message(TestOpcode.SetGamerInfo_C2G)]
	[ProtoContract]
	public partial class SetGamerInfo_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long Phone { get; set; }

		[ProtoMember(2)]
		public string Email { get; set; }

		[ProtoMember(3)]
		public string Sex { get; set; }

		[ProtoMember(4)]
		public string Title { get; set; }

	}

	[Message(TestOpcode.SetGamerInfo_G2C)]
	[ProtoContract]
	public partial class SetGamerInfo_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long Phone { get; set; }

		[ProtoMember(2)]
		public string Email { get; set; }

		[ProtoMember(3)]
		public string Sex { get; set; }

		[ProtoMember(4)]
		public string Title { get; set; }

	}

	[ResponseType(typeof(EnterMap_G2C))]
	[Message(TestOpcode.EnterMap_C2G)]
	[ProtoContract]
	public partial class EnterMap_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public long CharaId { get; set; }

		[ProtoMember(3)]
		public int MapId { get; set; }

	}

	[Message(TestOpcode.EnterMap_G2C)]
	[ProtoContract]
	public partial class EnterMap_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int MapId { get; set; }

	}

	[Message(TestOpcode.CreateUnits_M2C)]
	[ProtoContract]
	public partial class CreateUnits_M2C: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public List<UnitInfo> Units = new List<UnitInfo>();

	}

	[Message(TestOpcode.SelectTarget_C2M)]
	[ProtoContract]
	public partial class SelectTarget_C2M: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public int TargetNetId { get; set; }

	}

	[Message(TestOpcode.SelectTarget_M2C)]
	[ProtoContract]
	public partial class SelectTarget_M2C: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int TargetNetId { get; set; }

	}

	[Message(TestOpcode.CreateSprites_M2C)]
	[ProtoContract]
	public partial class CreateSprites_M2C: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public List<SpriteInfo> SpriteInfos = new List<SpriteInfo>();

	}

	[Message(TestOpcode.InputMove_C2M)]
	[ProtoContract]
	public partial class InputMove_C2M: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public long ActorId { get; set; }

		[ProtoMember(92)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int Frame { get; set; }

		[ProtoMember(3)]
		public StateInfo State { get; set; }

		[ProtoMember(4)]
		public Vector3Info MovePosition { get; set; }

		[ProtoMember(5)]
		public float YRotation { get; set; }

		[ProtoMember(6)]
		public float JumpLeg { get; set; }

		[ProtoMember(7)]
		public float NSpeed { get; set; }

	}

	[Message(TestOpcode.ResultMove_M2C)]
	[ProtoContract]
	public partial class ResultMove_M2C: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int Frame { get; set; }

		[ProtoMember(3)]
		public StateInfo State { get; set; }

		[ProtoMember(4)]
		public Vector3Info MovePosition { get; set; }

		[ProtoMember(5)]
		public float YRotation { get; set; }

		[ProtoMember(6)]
		public float JumpLeg { get; set; }

		[ProtoMember(7)]
		public float NSpeed { get; set; }

	}

	[Message(TestOpcode.Input_UseSkill_C2M)]
	[ProtoContract]
	public partial class Input_UseSkill_C2M: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public long TargetId { get; set; }

		[ProtoMember(3)]
		public int Frame { get; set; }

		[ProtoMember(4)]
		public int SkillId { get; set; }

		[ProtoMember(5)]
		public Vector3Info Direction { get; set; }

	}

	[Message(TestOpcode.Result_UseSkill_M2C)]
	[ProtoContract]
	public partial class Result_UseSkill_M2C: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int SkillId { get; set; }

		[ProtoMember(3)]
		public long TargetId { get; set; }

		[ProtoMember(4)]
		public int Frame { get; set; }

		[ProtoMember(5)]
		public bool Success { get; set; }

	}

	[Message(TestOpcode.StartSkill_M2C)]
	[ProtoContract]
	public partial class StartSkill_M2C: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int SkillId { get; set; }

		[ProtoMember(3)]
		public long TargetId { get; set; }

		[ProtoMember(4)]
		public int Frame { get; set; }

		[ProtoMember(5)]
		public Vector3Info Direction { get; set; }

		[ProtoMember(6)]
		public string State { get; set; }

	}

	[Message(TestOpcode.FinishSkill_M2C)]
	[ProtoContract]
	public partial class FinishSkill_M2C: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int Frame { get; set; }

		[ProtoMember(3)]
		public int SkillId { get; set; }

		[ProtoMember(4)]
		public int Damage { get; set; }

		[ProtoMember(5)]
		public string State { get; set; }

	}

	[ResponseType(typeof(GetGamerInfo_InLobby_G2C))]
	[Message(TestOpcode.GetGamerInfo_InLobby_C2G)]
	[ProtoContract]
	public partial class GetGamerInfo_InLobby_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(TestOpcode.GetGamerInfo_InLobby_G2C)]
	[ProtoContract]
	public partial class GetGamerInfo_InLobby_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string NickName { get; set; }

		[ProtoMember(2)]
		public int Wins { get; set; }

		[ProtoMember(3)]
		public int Loses { get; set; }

		[ProtoMember(4)]
		public long Money { get; set; }

	}

	[ResponseType(typeof(CharacterMessage_G2C))]
	[Message(TestOpcode.CreateNewCharacter_C2G)]
	[ProtoContract]
	public partial class CreateNewCharacter_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public string Class { get; set; }

		[ProtoMember(3)]
		public string Race { get; set; }

		[ProtoMember(4)]
		public string Name { get; set; }

		[ProtoMember(5)]
		public int Index { get; set; }

		[ProtoMember(6)]
		public string Sex { get; set; }

		[ProtoMember(7)]
		public int Max { get; set; }

		[ProtoMember(8)]
		public float X { get; set; }

		[ProtoMember(9)]
		public float Y { get; set; }

		[ProtoMember(10)]
		public float Z { get; set; }

		[ProtoMember(11)]
		public string Region { get; set; }

	}

	[Message(TestOpcode.CharacterMessage_G2C)]
	[ProtoContract]
	public partial class CharacterMessage_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public CharacterInfo Character { get; set; }

	}

	[ResponseType(typeof(GetCharacters_G2C))]
	[Message(TestOpcode.GetCharacters_C2G)]
	[ProtoContract]
	public partial class GetCharacters_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(TestOpcode.GetCharacters_G2C)]
	[ProtoContract]
	public partial class GetCharacters_G2C: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<CharacterInfo> Characters = new List<CharacterInfo>();

	}

	[ResponseType(typeof(CharacterInfo))]
	[Message(TestOpcode.GetCharacter_C2G)]
	[ProtoContract]
	public partial class GetCharacter_C2G: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public long CharaId { get; set; }

	}

	[Message(TestOpcode.CharacterInfo)]
	[ProtoContract]
	public partial class CharacterInfo: Object
	{
		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public long UserId { get; set; }

		[ProtoMember(3)]
		public int Zone { get; set; }

		[ProtoMember(4)]
		public string Name { get; set; }

		[ProtoMember(5)]
		public string Sex { get; set; }

		[ProtoMember(6)]
		public string Class { get; set; }

		[ProtoMember(7)]
		public string Race { get; set; }

		[ProtoMember(8)]
		public int Level { get; set; }

		[ProtoMember(9)]
		public long Experience { get; set; }

		[ProtoMember(10)]
		public int Money { get; set; }

		[ProtoMember(11)]
		public int Mail { get; set; }

		[ProtoMember(12)]
		public string Title { get; set; }

		[ProtoMember(13)]
		public long Map { get; set; }

		[ProtoMember(14)]
		public long Region { get; set; }

		[ProtoMember(15)]
		public float X { get; set; }

		[ProtoMember(16)]
		public float Y { get; set; }

		[ProtoMember(17)]
		public float Z { get; set; }

		[ProtoMember(18)]
		public long SkillExperience { get; set; }

		[ProtoMember(19)]
		public int Health { get; set; }

		[ProtoMember(20)]
		public int Mana { get; set; }

		[ProtoMember(21)]
		public List<EquipInfo> Equipments = new List<EquipInfo>();

	}

	[Message(TestOpcode.EquipInfo)]
	[ProtoContract]
	public partial class EquipInfo: Object
	{
		[ProtoMember(1)]
		public int ItemId { get; set; }

		[ProtoMember(2)]
		public string CatType { get; set; }

		[ProtoMember(3)]
		public string Name { get; set; }

		[ProtoMember(4)]
		public int Endurance { get; set; }

		[ProtoMember(5)]
		public int Strength { get; set; }

		[ProtoMember(6)]
		public int Intellect { get; set; }

		[ProtoMember(7)]
		public int Agility { get; set; }

		[ProtoMember(8)]
		public int Amount { get; set; }

	}

	[Message(TestOpcode.GamerInfo)]
	[ProtoContract]
	public partial class GamerInfo: Object
	{
		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(TestOpcode.SpriteInfo)]
	[ProtoContract]
	public partial class SpriteInfo: Object
	{
		[ProtoMember(1)]
		public string Class { get; set; }

		[ProtoMember(2)]
		public string Name { get; set; }

		[ProtoMember(3)]
		public string Type { get; set; }

		[ProtoMember(4)]
		public Vector3Info Position { get; set; }

		[ProtoMember(5)]
		public float Rotation { get; set; }

		[ProtoMember(6)]
		public int MapId { get; set; }

		[ProtoMember(7)]
		public int TaskId { get; set; }

		[ProtoMember(8)]
		public int BattleState { get; set; }

		[ProtoMember(9)]
		public long PickingsId { get; set; }

		[ProtoMember(10)]
		public int NetId { get; set; }

	}

	[Message(TestOpcode.Vector3Info)]
	[ProtoContract]
	public partial class Vector3Info: Object
	{
		[ProtoMember(1)]
		public float X { get; set; }

		[ProtoMember(2)]
		public float Y { get; set; }

		[ProtoMember(3)]
		public float Z { get; set; }

	}

	[ProtoContract]
	public enum StateInfo: ushort
	{ IDLE = 0, RUNNING = 1, AIRBORNE = 2, SWIMMING = 3, MOUNTED = 4, MOUNTED_AIRBORNE = 5, MOUNTED_SWIMMING = 6, DEAD = 7, }

}