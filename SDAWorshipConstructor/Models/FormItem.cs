using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace SDAWorshipConstructor.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(TitleItem), "title")]
[JsonDerivedType(typeof(TextItem), "text")]
[JsonDerivedType(typeof(HymnItem), "hymn")]
[JsonDerivedType(typeof(ResponsibleItem), "responsible")]
public abstract partial class FormItem : ObservableObject
{
    [ObservableProperty]
    public string? label;
}