将p2g.bat 复制到Bin目录，命令行执行

基本理解Program中的代码逻辑，基本理解这些命令行参数
dotnet p2gen.dll -i="..\Proto" -o="..\..\..\ETServer\Server\Model\Generate\Message" -f=OuterMessage.proto -s=ET -c=OuterOpcode -n=100 
dotnet p2gen.dll -i="..\Proto" -o="..\..\..\Unity\Assets\ETFramework\Model\Generate\Message" -f=OuterMessage.proto -s=ET -c=OuterOpcode -n=100 

dotnet p2gen.dll -i="..\Proto" -o="..\..\..\ETServer\Server\Model\Generate\Message" -f=InnerMessage.proto -s=ET -c=InnerOpcode -n=5000 
dotnet p2gen.dll -i="..\Proto" -o="..\..\..\Unity\Assets\ETFramework\Model\Generate\Message" -f=InnerMessage.proto -s=ET -c=InnerOpcode -n=5000 