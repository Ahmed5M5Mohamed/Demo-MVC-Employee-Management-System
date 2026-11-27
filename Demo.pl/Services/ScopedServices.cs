using System;

namespace Demo.pl.Services
{
    public class ScopedServices : IScopedServices
    {
        public Guid Guid { get ; set ; }

        public ScopedServices()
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
