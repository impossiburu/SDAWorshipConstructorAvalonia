using SDAWorshipConstructor.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace SDAWorshipConstructor.Services
{
    public class HttpService(HttpClient httpClient) : IHttpService
    {
        public async Task<ObservableCollection<FormItem>> LoadAsync(string url)
        {
            return await httpClient.GetFromJsonAsync<ObservableCollection<FormItem>>(url)
                   ?? [];
        }
    }
}
