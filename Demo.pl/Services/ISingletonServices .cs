using System;

namespace Demo.pl.Services
{
    public interface ISingletonServices
    {
        public Guid Guid { get; set; }

        string GetGuid();
    }
}

