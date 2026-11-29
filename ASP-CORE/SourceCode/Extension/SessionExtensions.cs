using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace _31241024731_MaTuanKiet.Extension;

public static class SessionExtensions
{
    public static void Set<T>(this ISession session, string key, T value)
    {
        var json = JsonConvert.SerializeObject(value, new JsonSerializerSettings
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        });

        session.SetString(key, json);
    }

    public static T Get<T>(this ISession session, string key)
    {
        var json = session.GetString(key);

        return json == null
            ? Activator.CreateInstance<T>()
            : JsonConvert.DeserializeObject<T>(json);
    }
}