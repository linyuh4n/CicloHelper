using System;
using System.Reflection;
using Altcha;

var asm = Assembly.LoadFrom(@"D:\NugetPackages\altcha\1.2.0\lib\net10.0\Altcha.dll");
var enumType = asm.GetType("Altcha.AltchaHashAlgorithm");
if (enumType != null)
{
    foreach (var value in Enum.GetValues(enumType))
    {
        Console.WriteLine($"  {value} = {(int)value}");
    }
}
