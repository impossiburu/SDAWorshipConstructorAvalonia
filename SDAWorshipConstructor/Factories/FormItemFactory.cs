using Avalonia.Controls;
using SDAWorshipConstructor.Enums;
using SDAWorshipConstructor.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SDAWorshipConstructor.Factories
{
    public class FormItemFactory : IFormItemFactory
    {
        public FormItem Create(ToolType tool)
        {
            return tool switch
            {
                ToolType.Title => new TitleItem(),
                ToolType.Text => new TextItem(),
                ToolType.Responsible => new ResponsibleItem(),
                ToolType.Hymn => new HymnItem(),
                _ => new TextItem()
            };
        }
    }
}
