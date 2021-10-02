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

	[ResponseType(typeof(GetLoginKey_G2R))]
	[Message(TestOpcode.GetLoginKey_R2G)]
	[ProtoContract]
	public partial class GetLoginKey_R2G: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long Account { get; set; }

	}

	[Message(TestOpcode.GetLoginKey_G2R)]
	[ProtoContract]
	public partial class GetLoginKey_G2R: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long Key { get; set; }

		[ProtoMember(2)]
		public string GateApp { get; set; }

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

	}

	[ResponseType(typeof(CreateUnit_M2G))]
	[Message(TestOpcode.CreateUnit_G2M)]
	[ProtoContract]
	public partial class CreateUnit_G2M: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long GateSessionId { get; set; }

		[ProtoMember(2)]
		public int MapId { get; set; }

	}

	[Message(TestOpcode.CreateUnit_M2G)]
	[ProtoContract]
	public partial class CreateUnit_M2G: Object, IActorResponse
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
		public long InstanceId { get; set; }

	}

	[ResponseType(typeof(Actor_TransferResponse_M2C))]
	[Message(TestOpcode.Actor_TransferRequest_C2M)]
	[ProtoContract]
	public partial class Actor_TransferRequest_C2M: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int MapId { get; set; }

	}

	[Message(TestOpcode.Actor_TransferResponse_M2C)]
	[ProtoContract]
	public partial class Actor_TransferResponse_M2C: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(typeof(TrasferUnitResponse_M2M))]
	[Message(TestOpcode.TrasferUnitRequest_M2M)]
	[ProtoContract]
	public partial class TrasferUnitRequest_M2M: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public long InstanceId { get; set; }

		[ProtoMember(3)]
		public long GateSessionId { get; set; }

		[ProtoMember(4)]
		public int MapId { get; set; }

	}

	[Message(TestOpcode.TrasferUnitResponse_M2M)]
	[ProtoContract]
	public partial class TrasferUnitResponse_M2M: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long InstanceId { get; set; }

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

}