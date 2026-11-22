using System;
using System.Reflection;
using Altcha;

var asm = Assembly.LoadFrom(@"D:\NugetPackages\altcha\1.2.0\lib\net10.0\Altcha.dll");
var type = asm.GetType("Altcha.CreateChallengeOptions");
if (type != null)
{
    var prop = type.GetProperty("HmacSignatureSecret");
    Console.WriteLine($"HmacSignatureSecret: {prop?.PropertyType}");
}
