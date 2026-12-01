using System.IO;
using System.Reflection;
using Xunit;

namespace Blasphemous.MapWarp.Tests;

public sealed class ModMetadataTests
{
    private static readonly Assembly ModAssembly = typeof(Blasphemous.MapWarp.MapWarp).Assembly;

    [Fact]
    public void ModMetadataMatchesGeneratedIdentity()
    {
        Assert.Equal("MapWarp", ModAssembly.GetName().Name);

        System.Type modType = ModAssembly.GetType("Blasphemous.MapWarp.MapWarp", true)!;
        Assert.Equal("Blasphemous.MapWarp", modType.Namespace);

        System.Type modInfoType = ModAssembly.GetType("Blasphemous.MapWarp.ModInfo", true)!;
        Assert.Equal("Blasphemous.MapWarp", GetConstant(modInfoType, "MOD_ID"));
        Assert.Equal("Map Warp", GetConstant(modInfoType, "MOD_NAME"));
        Assert.Equal("NewbieElton", GetConstant(modInfoType, "MOD_AUTHOR"));
        Assert.False(string.IsNullOrWhiteSpace(GetConstant(modInfoType, "MOD_VERSION")));
        Assert.Equal("MapWarp.dll", Path.GetFileName(ModAssembly.Location));
    }

    private static string GetConstant(System.Type type, string name)
    {
        FieldInfo? field = type.GetField(name, BindingFlags.Public | BindingFlags.Static);
        Assert.NotNull(field);
        return (string)field!.GetRawConstantValue()!;
    }
}
