using Avalonia.Controls;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace SDAWorshipConstructor.ViewModels
{
    public partial class AboutWindowViewModel : ViewModelBase
    {
        [RelayCommand]
        private void Close(Window window)
        {
            window?.Close();
        }
    }
}
