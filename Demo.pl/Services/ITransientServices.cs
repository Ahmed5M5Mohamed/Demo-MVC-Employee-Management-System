using System;

namespace Demo.pl.Services
{
    public interface ITransientServices
    {
        public Guid Guid { get; set; }

        string GetGuid();
    }
}

