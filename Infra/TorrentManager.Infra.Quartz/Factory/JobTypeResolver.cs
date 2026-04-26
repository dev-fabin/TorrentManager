using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.Quartz.Factory
{
    public static class JobTypeResolver
    {
        public static Type Resolve(string typeName)
        {
            var type = Type.GetType(typeName);

            if (type != null)
                return type;

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                type = assembly.GetType(typeName);

                if (type != null)
                    return type;
            }

            throw new Exception($"Job type '{typeName}' not found");
        }
    }
}
