using System;

namespace Demo.pl.Services
{
    public interface IScopedServices
    {
        public Guid Guid { get; set; }

        string GetGuid();
    }
}
