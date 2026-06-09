using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace SDAWorshipConstructor.Models
{
    public partial class ResponsibleItem : FormItem
    {
        public ResponsibleItem()
        {
            Label = "Пункт с ответственным";
        }

        [ObservableProperty]
        public string? responsible;
    }
}
