using System.Text.Json;

namespace NativeConsoleApp1.Classes.Extensions;

public static class JsonElementExtensions
{
    extension(JsonElement e)
    {
        public JsonElement this[string propertyName]
            => e.GetProperty(propertyName);
    }
}