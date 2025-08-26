using Newtonsoft.Json;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Rubberbandaid;

public class MainConfig 
{
    /// <summary>The threshold value used by the Harmony patch. Higher numbers can adversely affect performance start at 10
    /// and keep increasing until rubber banding stops. Try to have set to lowest possible number (vanilla default is 10)
    /// to where you no longer experience rubber banding.</summary>
    [Category("Advanced")]
    [Range(10, 200)]
    [DefaultValue(20)]
    public int markdirtythreshold { get; set; } = 20;
}
