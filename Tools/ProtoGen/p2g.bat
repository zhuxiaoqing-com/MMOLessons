::生成全部proto消息协议
::dotnet p2gen.dll
::生成et消息协议与指定proto消息指令

dotnet p2gen.dll -i="..\Proto" -o="..\..\..\ETServer\Server\Model\Generate\Message" -f=TestMessage.proto -s=ET -c=TestOpcode -n=5000 
dotnet p2gen.dll -i="..\Proto" -o="..\..\..\Unity\Codes\Model\Generate\Message" -f=TestMessage.proto -s=ET -c=TestOpcode -n=5000 

dotnet p2gen.dll -i="..\Proto" -o="..\..\..\ETServer\Server\Model\Generate\Message" -f=OuterMessage.proto -s=ET -c=OuterOpcode -n=10000 
dotnet p2gen.dll -i="..\Proto" -o="..\..\..\Unity\Codes\Model\Generate\Message" -f=OuterMessage.proto -s=ET -c=OuterOpcode -n=10000 

dotnet p2gen.dll -i="..\Proto" -o="..\..\..\ETServer\Server\Model\Generate\Message" -f=InnerMessage.proto -s=ET -c=InnerOpcode -n=20000 
dotnet p2gen.dll -i="..\Proto" -o="..\..\..\ETServer\Server\Model\Generate\Message" -f=MongoMessage.proto -s=ET -c=MongoOpcode -n=30000