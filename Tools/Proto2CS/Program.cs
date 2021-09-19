using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using McMaster.Extensions.CommandLineUtils;

namespace ETTools
{
    public class Program
    {
        public static void Main(string[] args)
            => CommandLineApplication.Execute<Program>(args);
        
        [Option("-i|--protoPath", "proto目录,绝对路径要带\"\"",CommandOptionType.SingleValue)]
		public string ProtoDir { get; set; } = "./Proto";

		[Option("-o|--outPath", "输出目录,绝对路径要带\"\"",CommandOptionType.SingleValue)]
		public string OutDir { get; set; } = "./Msg";

        [Option("-f|--ProtoFile","proto文件名",CommandOptionType.SingleValue)]
		public string protoName { get; set; }

        [Option("-s|--NameSpace","指令命名空间",CommandOptionType.SingleValue)]
		public string nameSpace { get; set; }

        [Option("-c|--OpcodeClassName", "指令类名",CommandOptionType.SingleValue)]
		public string opcodeClassName { get; set; }

        [Option("-n|--StartOpcode", "指令起始编号",CommandOptionType.SingleValue)]
		public int startOpcode { get; set; } = 0;

        private void OnExecute()
        {
            string basePath = ProcessHelper.basePath;
            Console.WriteLine($"AppPath........................{basePath} ");
            Console.WriteLine($"Start Proto2CS........................ProtoDir:{ProtoDir} ");
            Console.WriteLine($"OutDir........................OutDir:{OutDir} ");

            // 命令行输入时，相对路径win用 .\ linux用./，绝对路径要带 ""
            string protoPath,outPath;
            protoPath = ProcessHelper.MakeRelative(basePath,ProtoDir);
            outPath = ProcessHelper.MakeRelative(basePath,OutDir);
            
            
            // 生成消息指令
            // 外网起始编号100，内网起始编号1000
            if(startOpcode>0)
            {
                if(nameSpace==null||opcodeClassName==null){
                   throw new Exception("生成指令必须指定命名空间与指令类名");
                }
                Proto2Opcode(nameSpace,opcodeClassName, protoName, outPath, 
                    protoPath,startOpcode);
                Console.WriteLine($"{protoName} file :GenerateOpcode succeed!");
                return;
            }

            // 指定proto文件
            if(protoName!=null) {
                Proto2CS(outPath,protoPath,protoName);
                Console.WriteLine($"{protoName} file :proto2cs succeed!");
                return;
            }

            // 未指定proto文件，遍历proto目录
            DirectoryInfo direcinfo = new DirectoryInfo(protoPath);
            if (direcinfo != null && direcinfo.Exists)
            {
                foreach (var item in direcinfo.GetFiles())
                {
                    Console.WriteLine($"protoFile........................{item} ");
                    Proto2CS(outPath,protoPath,item.Name);
                }
            }
            Console.WriteLine($"{protoPath} dir:proto2cs succeed!");
        }


        // 由proto文档生成消息协议的方法
        private static void Proto2CS(string outPath,string protoPath,string protoName){
            string protoc = "";
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                protoc = "protoc.exe";
            else protoc = "protoc";
            string filePath = $"{protoPath}/{protoName}";
            ProcessHelper.Run(protoc, $"-I={protoPath} --csharp_out={outPath} {filePath}", waitExit: true);
            
        }


        internal class OpcodeInfo
        {
            public string Name;
            public int Opcode;
        }
        private static readonly char[] splitChars = { ' ', '\t' };
        private static readonly List<OpcodeInfo> msgOpcode = new List<OpcodeInfo>();

        // 由proto文档生成消息指令的方法
        public static void Proto2Opcode(string ns, string opcodeClassName, string protoName, string outputPath, string protoDir,int startOpcode)
        {
            msgOpcode.Clear();
            string proto = $"{protoDir}/{protoName}";

            string s = File.ReadAllText(proto);

            StringBuilder sb = new StringBuilder();
            sb.Append("using ETModel;\n"); // 如果非et项目在这里修改需要使用的命名空间
            sb.Append($"namespace {ns}\n");
            sb.Append("{\n");

            bool isMsgStart = false;

            foreach (string line in s.Split('\n'))
            {
                string newline = line.Trim();

                if (newline == "")
                {
                    continue;
                }

                if (newline.StartsWith("//"))
                {
                    sb.Append($"{newline}\n");
                }

                if (newline.StartsWith("message"))
                {
                    string parentClass = "";
                    isMsgStart = true;
                    string msgName = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    string[] ss = newline.Split(new[] { "//" }, StringSplitOptions.RemoveEmptyEntries);

                    if (ss.Length == 2)
                    {
                        parentClass = ss[1].Trim();
                    }
                    else
                    {
                        parentClass = "";
                    }

                    msgOpcode.Add(new OpcodeInfo() { Name = msgName, Opcode = ++startOpcode });

                    sb.Append($"\t[Message({opcodeClassName}.{msgName})]\n");
                    sb.Append($"\tpublic partial class {msgName} ");
                    if (parentClass != "")
                    {
                        sb.Append($": {parentClass} ");
                    }

                    sb.Append("{}\n\n");
                }

                if (isMsgStart && newline == "}")
                {
                    isMsgStart = false;
                }
            }

            sb.Append("}\n");

            GenerateOpcode(ns, opcodeClassName, outputPath, sb);
        }

        private static void GenerateOpcode(string ns, string outputFileName, string outputPath, StringBuilder sb)
        {
            sb.AppendLine($"namespace {ns}");
            sb.AppendLine("{");
            sb.AppendLine($"\tpublic static partial class {outputFileName}");
            sb.AppendLine("\t{");
            foreach (OpcodeInfo info in msgOpcode)
            {
                sb.AppendLine($"\t\t public const ushort {info.Name} = {info.Opcode};");
            }

            sb.AppendLine("\t}");
            sb.AppendLine("}");

            string csPath = Path.Combine(outputPath, outputFileName + ".cs");
            File.WriteAllText(csPath, sb.ToString());
        }
    }
}
