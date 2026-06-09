using System;
using System.Collections.Generic;
using System.Text;

namespace SDAWorshipConstructor.Services
{
    public interface IJsonFileService
    {
        T? Load<T>(string path);
        void Save<T>(string path, T data);
    }
}
