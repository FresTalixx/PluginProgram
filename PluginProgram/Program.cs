using System.Reflection;
using PluginBase;


//Програма повинна
//1.Шукати всі DLL у папці Plugins
//2. Завантажувати DLL динамічно
//3. Знаходити класи, що реалізують IPlugin (Через Reflection GetTypes())
//4. Створювати об'єкти плагінів (через Activator.CreateInstance())
//5. Викликати метод Execute()

var pluginDirectoryFiles = Directory.GetFiles("D:\\IT STEP\\SystemProgramming\\PluginProgram\\PluginProgram\\Plugins", "*.dll");

if (pluginDirectoryFiles.Length == 0)
{
    Console.WriteLine("No plugins found in the Plugins directory.");
    return;
}

foreach (var file in pluginDirectoryFiles)
{
    var assembly = Assembly.LoadFrom(file);
    
    var pluginTypes = assembly.GetTypes().Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface);

    foreach (var pluginType in pluginTypes)
    {

        var pluginInstance = (IPlugin)Activator.CreateInstance(pluginType);
        Console.WriteLine($"[{pluginInstance.Name}]");
        pluginInstance.Execute();
        Console.WriteLine();

    }
}

