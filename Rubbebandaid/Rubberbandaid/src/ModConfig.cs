using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Vintagestory.GameContent;

namespace Rubberbandaid;

[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
public class ModConfig
{
    public const string ConfigPath = "RubberbandaidConfig.json";

    public static ModConfig Instance { get; internal set; }

    /// <summary>
    /// The configuration for thirst mechanics
    /// </summary>
    public MainConfig Main { get; set; } = new();
    

    [JsonExtensionData]
    public Dictionary<string, JToken> LegacyData { get; set; }
}
