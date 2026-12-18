//用法：
//dotnet script toBase64.csx -- <输入文件>
//csi toBase64.csx <输入文件>

using System;
using System.IO;
using System.Text;

if (Args.Count != 1){
    Console.Error.WriteLine("用法：\ndotnet script toBase64.csx -- <输入文件>\ncsi toBase64.csx <输入文件>");
    Environment.Exit(1);
}

var iptPath = Path.GetFullPath(Args[0]);
if (!File.Exists(iptPath)){
    Console.Error.WriteLine($"未找到文件: {iptPath}");
    Environment.Exit(1);
}

var otptPath = iptPath + ".b64";
var b64 = Convert.ToBase64String(File.ReadAllBytes(iptPath));
File.WriteAllText(otptPath, b64, Encoding.ASCII);

Console.WriteLine($"输出: {otptPath}");
Console.WriteLine($"Base64长度: {b64.Length}");