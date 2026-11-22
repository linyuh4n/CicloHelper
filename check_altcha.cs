using System;
using System.Reflection;
using Altcha;

var asm = Assembly.LoadFrom(@"D:\NugetPackages\altcha\1.2.0\lib\net10.0\Altcha.dll");
foreach (var type in asm.GetTypes())
{
    Console.WriteLine($"Type: {type.FullName}");
    foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
    {
        Console.WriteLine($"  Method: {method.Name} ({string.Join(", ", method.GetParameters().Select(p => p.ParameterType.Name + " " + p.Name))})");
    }
}
