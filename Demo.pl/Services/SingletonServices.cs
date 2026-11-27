using System;

namespace Demo.pl.Services
{
    public class SingletonServices : ISingletonServices
    {
        public Guid Guid { get ; set ; }

        public SingletonServices()
        {
            Guid = Guid.NewGuid();
        }

        public string GetGuid()
        {
            return Guid.ToString();
        }
        public override string ToString()
        {
            return Guid.ToString();
        }
    }
}
