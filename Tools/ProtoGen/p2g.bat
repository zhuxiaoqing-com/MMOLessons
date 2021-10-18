::生成全部proto消息协议
::dotnet p2gen.dll
::生成et消息协议与指定proto消息指令
dotnet p2gen.dll -i="..\Proto" -o="..\..\..\MMOServer\Server\Model\MMOGame\Generate" -f=TestMessage.proto -s=ET -c=TestOpcode -n=30000
dotnet p2gen.dll -i="..\Proto" -o="..\..\..\Unity\Assets\MMORPG\Script\MMOGame\Generate" -f=TestMessage.proto -s=ET -c=TestOpcode -n=30000 

dotnet p2gen.dll -i="..\Proto" -o="..\..\..\MMOServer\Server\Model\Generate\Message" -f=OuterMessage.proto -s=ET -c=OuterOpcode -n=20000 
dotnet p2gen.dll -i="..\Proto" -o="..\..\..\Unity\Assets\ETFramework\Model\Generate\Message" -f=OuterMessage.proto -s=ET -c=OuterOpcode -n=20000 

dotnet p2gen.dll -i="..\Proto" -o="..\..\..\MMOServer\Server\Model\Generate\Message" -f=InnerMessage.proto -s=ET -c=InnerOpcode -n=5000 
dotnet p2gen.dll -i="..\Proto" -o="..\..\..\Unity\Assets\ETFramework\Model\Generate\Message" -f=InnerMessage.proto -s=ET -c=InnerOpcode -n=5000 
