using SDAWorshipConstructor.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;

namespace SDAWorshipConstructor.Services
{
    public interface IHttpService
    {
        Task<ObservableCollection<FormItem>> LoadAsync(string url);
    }
}
