using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using McMaster.Extensions.CommandLineUtils;

namespace TiiTools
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

        [Option("-t|--Type", "目标版本",CommandOptionType.SingleValue)]
		public string type { get; set; } = "et6";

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
        private static void Proto2CS(string outPath,string protoPath,string protoName,string type="et6"){
            if(type=="et6") return;

            string protolib = "protogen";
            if(type=="google") protolib = "protoc";
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                protolib += ".exe";
            
            string filePath = $"{protoPath}/{protoName}";

            if(type=="google") 
                ProcessHelper.Run(protolib, $"-I={protoPath} --csharp_out={outPath} {filePath}", waitExit: true);
            if(type=="netbuf") 
                ProcessHelper.Run(protolib, $"--proto_path={protoPath} {filePath} --csharp_out={outPath}", waitExit: true);
            
        }


        internal class OpcodeInfo
        {
            public string Name;
            public int Opcode;
        }
        private static readonly char[] splitChars = { ' ', '\t' };
        private static readonly List<OpcodeInfo> msgOpcode = new List<OpcodeInfo>();
        public static void Proto2Opcode(string ns, string opcodeClassName,string protoName, 
                                    string outputPath,string protoPath,  int startOpcode,string type="et6")
        {
            if (!Directory.Exists(outputPath))
            {
                Directory.CreateDirectory(outputPath);
            }
            
            msgOpcode.Clear();
            string proto = $"{protoPath}/{protoName}";
            string s = File.ReadAllText(proto);

            StringBuilder sb = new StringBuilder();
            sb.Append($"using {ns};\n");
            sb.Append("using ProtoBuf;\n");
            sb.Append("using System.Collections.Generic;\n");
            sb.Append($"namespace {ns}\n");
            
            sb.Append("{\n");
            
            StringBuilder sbCode = new StringBuilder();
            sbCode.Append($"using {ns};\n"); 
           
            bool isMsgStart = false;
            bool isEnumStart = false;

            foreach (string line in s.Split('\n'))
            {
                string newline = line.Trim();
                if (newline == "") continue;

                if (newline.StartsWith("//ResponseType"))
                {
                    string responseType = line.Split(" ")[1].TrimEnd('\r', '\n');
                    sb.AppendLine($"\t[ResponseType(nameof({responseType}))]");
                    continue;
                }
                
                if (newline.StartsWith("//") && type=="google")sbCode.Append($"{newline}\n");

                if (newline.StartsWith("message"))
                {
                    string parentClass = "";
                    isMsgStart = true;
                    string msgName = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    string[] ss = newline.Split(new[] { "//" }, StringSplitOptions.RemoveEmptyEntries);
                    if (ss.Length == 2) parentClass = ss[1].Trim();
                    else parentClass = "";
                    
                    msgOpcode.Add(new OpcodeInfo() { Name = msgName, Opcode = ++startOpcode });

                    if(type=="google"){
                        sbCode.Append($"namespace {ns}\n");
                        sbCode.Append("{\n");
                        sbCode.Append($"\t[Message({opcodeClassName}.{msgName})]\n");
                        sbCode.Append($"\tpublic partial class {msgName} ");
                        if (parentClass != "") sbCode.Append($": {parentClass} ");
                        sbCode.Append("{}\n\n");
                        sbCode.Append("}\n");
                    }

                    if(type=="et6"){
                        sb.Append($"\t[Message({opcodeClassName}.{msgName})]\n");
                        sb.Append($"\t[ProtoContract]\n");
                        sb.Append($"\tpublic partial class {msgName}: Object");
                        if (parentClass == "IActorMessage" || parentClass == "IActorRequest" || parentClass == "IActorResponse")
                            sb.Append($", {parentClass}\n");
                        else if (parentClass != "")sb.Append($", {parentClass}\n");
                        else sb.Append("\n");
                    }
                    continue;
                }

                if(newline.StartsWith("enum")&&type=="et6"){
                    string parentClass = "";
                    isEnumStart = true;
                    string enumName = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    string[] ss = newline.Split(new[] { "//" }, StringSplitOptions.RemoveEmptyEntries);
                    if (ss.Length == 2) parentClass = ss[1].Trim();
                    else parentClass = "";

                    sb.Append($"\t[ProtoContract]\n");
                    sb.Append($"\tpublic enum {enumName}:");
                    if(parentClass=="")
                        sb.Append($" Object");
                    else sb.Append($" {parentClass}");
                    sb.Append("\n");
                    continue;
                }

                if (isMsgStart||isEnumStart)
                {
                    if (newline == "{")
                    {
                        if(isEnumStart) sb.Append("\t{ ");
                        if(isMsgStart) sb.Append("\t{\n");
                        continue;
                    }

                    if (newline == "}")
                    {
                        if(isEnumStart) sb.Append("}\n\n");
                        if(isMsgStart) sb.Append("\t}\n\n");
                        isMsgStart = false;
                        isEnumStart = false;
                        continue;
                    }

                    if (newline.Trim().StartsWith("//"))
                    {
                        sb.AppendLine(newline);
                        continue;
                    }

                    if (newline.Trim() != "" && newline != "}")
                    {
                        if (newline.StartsWith("repeated"))
                            Repeated(sb, ns, newline);
                        else if (newline.StartsWith("map"))
                            Maped(sb, ns, newline);
                        else if (!isMsgStart) 
                            Enums(sb,newline);
                        else Members(sb, newline, true);
                    }
                }
                
            }
            sb.Append("}");

            if(type=="et6") {
                string csPath = Path.Combine(outputPath, Path.GetFileNameWithoutExtension(proto) + ".cs");
                File.WriteAllText(csPath, sb.ToString());
            }
            
            GenerateOpcode(ns, opcodeClassName, outputPath, sbCode);
        }

        private static void GenerateOpcode(string ns, string outputFileName, string outputPath, StringBuilder sbCode)
        {
            sbCode.AppendLine($"namespace {ns}");
            sbCode.AppendLine("{");
            sbCode.AppendLine($"\tpublic static partial class {outputFileName}");
            sbCode.AppendLine("\t{");
            foreach (OpcodeInfo info in msgOpcode)
            {
                sbCode.AppendLine($"\t\t public const ushort {info.Name} = {info.Opcode};");
            }

            sbCode.AppendLine("\t}");
            sbCode.AppendLine("}");

            string csPath = Path.Combine(outputPath, outputFileName + ".cs");
            File.WriteAllText(csPath, sbCode.ToString());
        }

        private static void Repeated(StringBuilder sb, string ns, string newline)
        {
            try
            {
                int index = newline.IndexOf(";");
                newline = newline.Remove(index);
                string[] ss = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries);
                string type = ss[1];
                type = ConvertType(type);
                string name = ss[2];
                int n = int.Parse(ss[4]);

                sb.Append($"\t\t[ProtoMember({n})]\n");
                sb.Append($"\t\tpublic List<{type}> {name} = new List<{type}>();\n\n");
            }
            catch (Exception e)
            {
                Console.WriteLine($"{newline}\n {e}");
            }
        }

        private static void Maped(StringBuilder sb, string ns, string newline)
        {
            try
            {
                int index = newline.IndexOf(";");
                newline = newline.Remove(index);
                string[] ss = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries);
                string type = ss[0];
                string[] ss2 = type.Split(",", StringSplitOptions.RemoveEmptyEntries);
                string Ktype = ConvertType(ss2[0].Split("map<", StringSplitOptions.RemoveEmptyEntries)[0]);
                string Vtype = ConvertType(ss2[1].Split(">", StringSplitOptions.RemoveEmptyEntries)[0]);
                string name = ss[1];
                int n = int.Parse(ss[3]);
                sb.Append($"\t\t[ProtoMember({n})]\n");
                sb.Append($"\t\tpublic IDictionary<{Ktype}, {Vtype}> {name} {{ get; set; }}\n\n");
            }
            catch (Exception e)
            {
                Console.WriteLine($"{newline}\n {e}");
            }
        }

        private static string ConvertType(string type)
        {
            string typeCs = "";
            switch (type)
            {
                case "int16":
                    typeCs = "short";
                    break;
                case "int32":
                    typeCs = "int";
                    break;
                case "bytes":
                    typeCs = "byte[]";
                    break;
                case "uint32":
                    typeCs = "uint";
                    break;
                case "long":
                    typeCs = "long";
                    break;
                case "int64":
                    typeCs = "long";
                    break;
                case "uint64":
                    typeCs = "ulong";
                    break;
                case "uint16":
                    typeCs = "ushort";
                    break;
                default:
                    typeCs = type;
                    break;
            }

            return typeCs;
        }

        private static void Enums(StringBuilder sb, string newline)
        {
            int index = newline.IndexOf(";");
            newline = newline.Remove(index);
            string[] ss = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries);
            string name = ss[0];
            var value = ss[2];
            sb.Append($"{name} = {value}, ");
        }

        private static void Members(StringBuilder sb, string newline, bool isRequired)
        {
            try
            {
                int index = newline.IndexOf(";");
                newline = newline.Remove(index);
                string[] ss = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries);
                string type = ss[0];
                string name = ss[1];
                int n = int.Parse(ss[3]);
                string typeCs = ConvertType(type);
                
                sb.Append($"\t\t[ProtoMember({n})]\n");
                sb.Append($"\t\tpublic {typeCs} {name} {{ get; set; }}\n\n");
            }
            catch (Exception e)
            {
                Console.WriteLine($"{newline}\n {e}");
            }
        }
    }
}
