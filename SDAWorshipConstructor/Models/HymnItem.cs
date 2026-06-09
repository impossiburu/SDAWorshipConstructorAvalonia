using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json.Serialization;

namespace SDAWorshipConstructor.Models
{
    public partial class HymnItem : FormItem
    {
        [JsonIgnore]
        public static ObservableCollection<string> SongsSource { get; set; } = [];

        [JsonIgnore]
        public ObservableCollection<string> AvailableSongs => SongsSource;

        public HymnItem()
        {
            Label = "Гимн";
        }

        [ObservableProperty]
        private string? selectedSong;
    }
}
