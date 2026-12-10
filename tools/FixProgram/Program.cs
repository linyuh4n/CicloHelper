using System;
using System.IO;

class Program
{
    static void Main()
    {
        string path = @"D:\Projetos\CicloHelper\src\CicloHelper.API\Program.cs";
        string content = File.ReadAllText(path);
        // Fix the using statement - replace the single line
        string oldUsing = "using CicloHelper.Infrastructure.Persistence;";
        string newUsing = "using CicloHelper.Infrastructure.Persistence;\nusing CicloHelper.Infrastructure.Authentication;";
        content = content.Replace(oldUsing, newUsing);

        // Add test endpoints registration after app.MapControllers()
        string targetMap = "app.MapControllers();";
        int idxMap = content.IndexOf(targetMap);
        if (idxMap >= 0)
        {
            int endIdxMap = idxMap + targetMap.Length;
            string replacementMap = "\n\n    // Register test email endpoints (Development only)\n    if (app.Environment.IsDevelopment())\n    {\n        app.MapTestEmailEndpoints(app.Environment);\n    }";
            content = content.Substring(0, endIdxMap) + replacementMap + content.Substring(endIdxMap);
        }
        File.WriteAllText(path, content);
        Console.WriteLine("File updated successfully");
    }
}
