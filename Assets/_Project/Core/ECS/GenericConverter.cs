using System;
using System.Linq;
using _Project.Core.ECS.Messages.Handlers;

namespace _Project.Core.ECS
{
    public class GenericConverter
    {
        public static Type AsMessage<T>() where T : IMessageHandler
        {
            return As<T>(typeof(IMessageHandler<>))[0];
        }
        
        public static Type AsFactory<T>() where T : IEcsFactory
        {
            return As<T>(typeof(IEcsFactory<>))[0];
        }

        public static Type[] As<T>(Type type)
        {
            Type firstEqualType = typeof(T).GetInterfaces()
                .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == type);

            Type[] genericTypeArguments = firstEqualType?.GenericTypeArguments;
            
            return genericTypeArguments;
        }
    }
}