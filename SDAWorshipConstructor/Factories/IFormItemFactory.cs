using SDAWorshipConstructor.Enums;
using SDAWorshipConstructor.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SDAWorshipConstructor.Factories
{
    public interface IFormItemFactory
    {
        FormItem Create(ToolType tool);
    }
}
