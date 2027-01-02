#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public class AutoSDKShared28527e5724c9dbe4JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.AutoSDKShared28527e5724c9dbe4>
    {
        /// <inheritdoc />
        public override global::Vercel.AutoSDKShared28527e5724c9dbe4 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            using var __jsonDocument = global::System.Text.Json.JsonDocument.ParseValue(ref reader);
            var __rawJson = __jsonDocument.RootElement.GetRawText();
            var __jsonProps = new global::System.Collections.Generic.HashSet<string>();
            if (__jsonDocument.RootElement.ValueKind == global::System.Text.Json.JsonValueKind.Object)
            {
                foreach (var __jsonProp in __jsonDocument.RootElement.EnumerateObject())
                {
                    __jsonProps.Add(__jsonProp.Name);
                    if (__jsonProp.Value.ValueKind == global::System.Text.Json.JsonValueKind.Object)
                    {
                        foreach (var __nestedJsonProp in __jsonProp.Value.EnumerateObject())
                        {
                            __jsonProps.Add(__jsonProp.Name + "." + __nestedJsonProp.Name);
                        }
                    }

                }
            }

            var __score0 = 0;
            if (__jsonProps.Contains("action")) __score0++;
            if (__jsonProps.Contains("id")) __score0++;
            if (__jsonProps.Contains("value")) __score0++;
            if (__jsonProps.Contains("value.action")) __score0++;
            if (__jsonProps.Contains("value.active")) __score0++;
            if (__jsonProps.Contains("value.conditionGroup")) __score0++;
            if (__jsonProps.Contains("value.description")) __score0++;
            if (__jsonProps.Contains("value.name")) __score0++;
            if (__jsonProps.Contains("value.valid")) __score0++;
            if (__jsonProps.Contains("value.validationErrors")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("action")) __score1++;
            if (__jsonProps.Contains("id")) __score1++;
            if (__jsonProps.Contains("value")) __score1++;
            if (__jsonProps.Contains("value.action")) __score1++;
            if (__jsonProps.Contains("value.active")) __score1++;
            if (__jsonProps.Contains("value.conditionGroup")) __score1++;
            if (__jsonProps.Contains("value.description")) __score1++;
            if (__jsonProps.Contains("value.name")) __score1++;
            if (__jsonProps.Contains("value.valid")) __score1++;
            if (__jsonProps.Contains("value.validationErrors")) __score1++;
            var __score2 = 0;
            if (__jsonProps.Contains("action")) __score2++;
            if (__jsonProps.Contains("id")) __score2++;
            if (__jsonProps.Contains("value")) __score2++;
            var __score3 = 0;
            if (__jsonProps.Contains("action")) __score3++;
            if (__jsonProps.Contains("id")) __score3++;
            if (__jsonProps.Contains("value")) __score3++;
            var __score4 = 0;
            if (__jsonProps.Contains("action")) __score4++;
            if (__jsonProps.Contains("id")) __score4++;
            if (__jsonProps.Contains("value")) __score4++;
            if (__jsonProps.Contains("value.active")) __score4++;
            if (__jsonProps.Contains("value.conditionGroup")) __score4++;
            if (__jsonProps.Contains("value.description")) __score4++;
            if (__jsonProps.Contains("value.name")) __score4++;
            if (__jsonProps.Contains("value.valid")) __score4++;
            if (__jsonProps.Contains("value.validationErrors")) __score4++;
            var __score5 = 0;
            if (__jsonProps.Contains("action")) __score5++;
            if (__jsonProps.Contains("id")) __score5++;
            if (__jsonProps.Contains("value")) __score5++;
            if (__jsonProps.Contains("value.active")) __score5++;
            if (__jsonProps.Contains("value.conditionGroup")) __score5++;
            if (__jsonProps.Contains("value.description")) __score5++;
            if (__jsonProps.Contains("value.name")) __score5++;
            if (__jsonProps.Contains("value.valid")) __score5++;
            if (__jsonProps.Contains("value.validationErrors")) __score5++;
            var __score6 = 0;
            if (__jsonProps.Contains("action")) __score6++;
            if (__jsonProps.Contains("id")) __score6++;
            if (__jsonProps.Contains("value")) __score6++;
            var __score7 = 0;
            if (__jsonProps.Contains("action")) __score7++;
            if (__jsonProps.Contains("id")) __score7++;
            if (__jsonProps.Contains("value")) __score7++;
            var __score8 = 0;
            if (__jsonProps.Contains("action")) __score8++;
            if (__jsonProps.Contains("id")) __score8++;
            if (__jsonProps.Contains("value")) __score8++;
            if (__jsonProps.Contains("value.action")) __score8++;
            if (__jsonProps.Contains("value.active")) __score8++;
            if (__jsonProps.Contains("value.conditionGroup")) __score8++;
            if (__jsonProps.Contains("value.description")) __score8++;
            if (__jsonProps.Contains("value.name")) __score8++;
            if (__jsonProps.Contains("value.valid")) __score8++;
            if (__jsonProps.Contains("value.validationErrors")) __score8++;
            var __score9 = 0;
            if (__jsonProps.Contains("action")) __score9++;
            if (__jsonProps.Contains("id")) __score9++;
            if (__jsonProps.Contains("value")) __score9++;
            if (__jsonProps.Contains("value.action")) __score9++;
            if (__jsonProps.Contains("value.active")) __score9++;
            if (__jsonProps.Contains("value.conditionGroup")) __score9++;
            if (__jsonProps.Contains("value.description")) __score9++;
            if (__jsonProps.Contains("value.name")) __score9++;
            if (__jsonProps.Contains("value.valid")) __score9++;
            if (__jsonProps.Contains("value.validationErrors")) __score9++;
            var __score10 = 0;
            if (__jsonProps.Contains("action")) __score10++;
            if (__jsonProps.Contains("id")) __score10++;
            if (__jsonProps.Contains("value")) __score10++;
            var __score11 = 0;
            if (__jsonProps.Contains("action")) __score11++;
            if (__jsonProps.Contains("id")) __score11++;
            if (__jsonProps.Contains("value")) __score11++;
            var __score12 = 0;
            if (__jsonProps.Contains("action")) __score12++;
            if (__jsonProps.Contains("id")) __score12++;
            if (__jsonProps.Contains("value")) __score12++;
            if (__jsonProps.Contains("value.action")) __score12++;
            if (__jsonProps.Contains("value.active")) __score12++;
            var __score13 = 0;
            if (__jsonProps.Contains("action")) __score13++;
            if (__jsonProps.Contains("id")) __score13++;
            if (__jsonProps.Contains("value")) __score13++;
            var __score14 = 0;
            if (__jsonProps.Contains("action")) __score14++;
            if (__jsonProps.Contains("id")) __score14++;
            if (__jsonProps.Contains("value")) __score14++;
            if (__jsonProps.Contains("value.action")) __score14++;
            if (__jsonProps.Contains("value.hostname")) __score14++;
            if (__jsonProps.Contains("value.ip")) __score14++;
            if (__jsonProps.Contains("value.notes")) __score14++;
            var __score15 = 0;
            if (__jsonProps.Contains("action")) __score15++;
            if (__jsonProps.Contains("id")) __score15++;
            if (__jsonProps.Contains("value")) __score15++;
            if (__jsonProps.Contains("value.action")) __score15++;
            if (__jsonProps.Contains("value.hostname")) __score15++;
            if (__jsonProps.Contains("value.ip")) __score15++;
            if (__jsonProps.Contains("value.notes")) __score15++;
            var __score16 = 0;
            if (__jsonProps.Contains("action")) __score16++;
            if (__jsonProps.Contains("id")) __score16++;
            if (__jsonProps.Contains("value")) __score16++;
            var __score17 = 0;
            if (__jsonProps.Contains("action")) __score17++;
            if (__jsonProps.Contains("id")) __score17++;
            if (__jsonProps.Contains("value")) __score17++;
            if (__jsonProps.Contains("value.action")) __score17++;
            if (__jsonProps.Contains("value.active")) __score17++;
            var __score18 = 0;
            if (__jsonProps.Contains("action")) __score18++;
            if (__jsonProps.Contains("id")) __score18++;
            if (__jsonProps.Contains("value")) __score18++;
            var __score19 = 0;
            if (__jsonProps.Contains("action")) __score19++;
            if (__jsonProps.Contains("id")) __score19++;
            if (__jsonProps.Contains("value")) __score19++;
            var __score20 = 0;
            if (__jsonProps.Contains("action")) __score20++;
            if (__jsonProps.Contains("id")) __score20++;
            if (__jsonProps.Contains("value")) __score20++;
            var __bestScore = 0;
            var __bestIndex = -1;
            if (__score0 > __bestScore) { __bestScore = __score0; __bestIndex = 0; }
            if (__score1 > __bestScore) { __bestScore = __score1; __bestIndex = 1; }
            if (__score2 > __bestScore) { __bestScore = __score2; __bestIndex = 2; }
            if (__score3 > __bestScore) { __bestScore = __score3; __bestIndex = 3; }
            if (__score4 > __bestScore) { __bestScore = __score4; __bestIndex = 4; }
            if (__score5 > __bestScore) { __bestScore = __score5; __bestIndex = 5; }
            if (__score6 > __bestScore) { __bestScore = __score6; __bestIndex = 6; }
            if (__score7 > __bestScore) { __bestScore = __score7; __bestIndex = 7; }
            if (__score8 > __bestScore) { __bestScore = __score8; __bestIndex = 8; }
            if (__score9 > __bestScore) { __bestScore = __score9; __bestIndex = 9; }
            if (__score10 > __bestScore) { __bestScore = __score10; __bestIndex = 10; }
            if (__score11 > __bestScore) { __bestScore = __score11; __bestIndex = 11; }
            if (__score12 > __bestScore) { __bestScore = __score12; __bestIndex = 12; }
            if (__score13 > __bestScore) { __bestScore = __score13; __bestIndex = 13; }
            if (__score14 > __bestScore) { __bestScore = __score14; __bestIndex = 14; }
            if (__score15 > __bestScore) { __bestScore = __score15; __bestIndex = 15; }
            if (__score16 > __bestScore) { __bestScore = __score16; __bestIndex = 16; }
            if (__score17 > __bestScore) { __bestScore = __score17; __bestIndex = 17; }
            if (__score18 > __bestScore) { __bestScore = __score18; __bestIndex = 18; }
            if (__score19 > __bestScore) { __bestScore = __score19; __bestIndex = 19; }
            if (__score20 > __bestScore) { __bestScore = __score20; __bestIndex = 20; }

            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant1? autoSDKShared28527e5724c9dbe4Variant1 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant2? autoSDKShared28527e5724c9dbe4Variant2 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant3? autoSDKShared28527e5724c9dbe4Variant3 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant4? autoSDKShared28527e5724c9dbe4Variant4 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant5? autoSDKShared28527e5724c9dbe4Variant5 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant6? autoSDKShared28527e5724c9dbe4Variant6 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7? autoSDKShared28527e5724c9dbe4Variant7 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant8? autoSDKShared28527e5724c9dbe4Variant8 = default;
            global::Vercel.AutoSDKShared6a266e0bc4e7ec58? shared6a266e0bc4e7ec58 = default;
            global::Vercel.AutoSDKShared7d22ef7cd0f1184c? shared7d22ef7cd0f1184c = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant11? autoSDKShared28527e5724c9dbe4Variant11 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant12? autoSDKShared28527e5724c9dbe4Variant12 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant13? autoSDKShared28527e5724c9dbe4Variant13 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant14? autoSDKShared28527e5724c9dbe4Variant14 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant15? autoSDKShared28527e5724c9dbe4Variant15 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant16? autoSDKShared28527e5724c9dbe4Variant16 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant17? autoSDKShared28527e5724c9dbe4Variant17 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant18? autoSDKShared28527e5724c9dbe4Variant18 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19? autoSDKShared28527e5724c9dbe4Variant19 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20? autoSDKShared28527e5724c9dbe4Variant20 = default;
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21? autoSDKShared28527e5724c9dbe4Variant21 = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant1> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant1).Name}");
                        autoSDKShared28527e5724c9dbe4Variant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 1)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant2> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant2).Name}");
                        autoSDKShared28527e5724c9dbe4Variant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 2)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant3> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant3).Name}");
                        autoSDKShared28527e5724c9dbe4Variant3 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 3)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant4> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant4).Name}");
                        autoSDKShared28527e5724c9dbe4Variant4 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 4)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant5> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant5).Name}");
                        autoSDKShared28527e5724c9dbe4Variant5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 5)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant6> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant6).Name}");
                        autoSDKShared28527e5724c9dbe4Variant6 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 6)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7).Name}");
                        autoSDKShared28527e5724c9dbe4Variant7 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 7)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant8), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant8> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant8).Name}");
                        autoSDKShared28527e5724c9dbe4Variant8 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 8)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared6a266e0bc4e7ec58), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared6a266e0bc4e7ec58> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared6a266e0bc4e7ec58).Name}");
                        shared6a266e0bc4e7ec58 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 9)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared7d22ef7cd0f1184c), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared7d22ef7cd0f1184c> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared7d22ef7cd0f1184c).Name}");
                        shared7d22ef7cd0f1184c = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 10)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant11), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant11> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant11).Name}");
                        autoSDKShared28527e5724c9dbe4Variant11 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 11)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant12), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant12> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant12).Name}");
                        autoSDKShared28527e5724c9dbe4Variant12 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 12)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant13), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant13> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant13).Name}");
                        autoSDKShared28527e5724c9dbe4Variant13 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 13)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant14), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant14> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant14).Name}");
                        autoSDKShared28527e5724c9dbe4Variant14 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 14)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant15), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant15> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant15).Name}");
                        autoSDKShared28527e5724c9dbe4Variant15 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 15)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant16), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant16> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant16).Name}");
                        autoSDKShared28527e5724c9dbe4Variant16 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 16)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant17), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant17> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant17).Name}");
                        autoSDKShared28527e5724c9dbe4Variant17 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 17)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant18), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant18> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant18).Name}");
                        autoSDKShared28527e5724c9dbe4Variant18 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 18)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19).Name}");
                        autoSDKShared28527e5724c9dbe4Variant19 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 19)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20).Name}");
                        autoSDKShared28527e5724c9dbe4Variant20 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 20)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21).Name}");
                        autoSDKShared28527e5724c9dbe4Variant21 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant1> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant1).Name}");
                    autoSDKShared28527e5724c9dbe4Variant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant2> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant2).Name}");
                    autoSDKShared28527e5724c9dbe4Variant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant3> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant3).Name}");
                    autoSDKShared28527e5724c9dbe4Variant3 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant4> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant4).Name}");
                    autoSDKShared28527e5724c9dbe4Variant4 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant5> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant5).Name}");
                    autoSDKShared28527e5724c9dbe4Variant5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant6> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant6).Name}");
                    autoSDKShared28527e5724c9dbe4Variant6 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7).Name}");
                    autoSDKShared28527e5724c9dbe4Variant7 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant8), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant8> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant8).Name}");
                    autoSDKShared28527e5724c9dbe4Variant8 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared6a266e0bc4e7ec58), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared6a266e0bc4e7ec58> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared6a266e0bc4e7ec58).Name}");
                    shared6a266e0bc4e7ec58 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared7d22ef7cd0f1184c), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared7d22ef7cd0f1184c> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared7d22ef7cd0f1184c).Name}");
                    shared7d22ef7cd0f1184c = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant11), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant11> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant11).Name}");
                    autoSDKShared28527e5724c9dbe4Variant11 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant12), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant12> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant12).Name}");
                    autoSDKShared28527e5724c9dbe4Variant12 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant13), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant13> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant13).Name}");
                    autoSDKShared28527e5724c9dbe4Variant13 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant14), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant14> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant14).Name}");
                    autoSDKShared28527e5724c9dbe4Variant14 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant15), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant15> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant15).Name}");
                    autoSDKShared28527e5724c9dbe4Variant15 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant16), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant16> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant16).Name}");
                    autoSDKShared28527e5724c9dbe4Variant16 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant17), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant17> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant17).Name}");
                    autoSDKShared28527e5724c9dbe4Variant17 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant18), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant18> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant18).Name}");
                    autoSDKShared28527e5724c9dbe4Variant18 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19).Name}");
                    autoSDKShared28527e5724c9dbe4Variant19 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20).Name}");
                    autoSDKShared28527e5724c9dbe4Variant20 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (autoSDKShared28527e5724c9dbe4Variant1 == null && autoSDKShared28527e5724c9dbe4Variant2 == null && autoSDKShared28527e5724c9dbe4Variant3 == null && autoSDKShared28527e5724c9dbe4Variant4 == null && autoSDKShared28527e5724c9dbe4Variant5 == null && autoSDKShared28527e5724c9dbe4Variant6 == null && autoSDKShared28527e5724c9dbe4Variant7 == null && autoSDKShared28527e5724c9dbe4Variant8 == null && shared6a266e0bc4e7ec58 == null && shared7d22ef7cd0f1184c == null && autoSDKShared28527e5724c9dbe4Variant11 == null && autoSDKShared28527e5724c9dbe4Variant12 == null && autoSDKShared28527e5724c9dbe4Variant13 == null && autoSDKShared28527e5724c9dbe4Variant14 == null && autoSDKShared28527e5724c9dbe4Variant15 == null && autoSDKShared28527e5724c9dbe4Variant16 == null && autoSDKShared28527e5724c9dbe4Variant17 == null && autoSDKShared28527e5724c9dbe4Variant18 == null && autoSDKShared28527e5724c9dbe4Variant19 == null && autoSDKShared28527e5724c9dbe4Variant20 == null && autoSDKShared28527e5724c9dbe4Variant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21).Name}");
                    autoSDKShared28527e5724c9dbe4Variant21 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            var __value = new global::Vercel.AutoSDKShared28527e5724c9dbe4(
                autoSDKShared28527e5724c9dbe4Variant1,

                autoSDKShared28527e5724c9dbe4Variant2,

                autoSDKShared28527e5724c9dbe4Variant3,

                autoSDKShared28527e5724c9dbe4Variant4,

                autoSDKShared28527e5724c9dbe4Variant5,

                autoSDKShared28527e5724c9dbe4Variant6,

                autoSDKShared28527e5724c9dbe4Variant7,

                autoSDKShared28527e5724c9dbe4Variant8,

                shared6a266e0bc4e7ec58,

                shared7d22ef7cd0f1184c,

                autoSDKShared28527e5724c9dbe4Variant11,

                autoSDKShared28527e5724c9dbe4Variant12,

                autoSDKShared28527e5724c9dbe4Variant13,

                autoSDKShared28527e5724c9dbe4Variant14,

                autoSDKShared28527e5724c9dbe4Variant15,

                autoSDKShared28527e5724c9dbe4Variant16,

                autoSDKShared28527e5724c9dbe4Variant17,

                autoSDKShared28527e5724c9dbe4Variant18,

                autoSDKShared28527e5724c9dbe4Variant19,

                autoSDKShared28527e5724c9dbe4Variant20,

                autoSDKShared28527e5724c9dbe4Variant21
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.AutoSDKShared28527e5724c9dbe4 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsAutoSDKShared28527e5724c9dbe4Variant1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant1(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant2)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant2?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant2).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant2(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant3?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant3).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant3(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant4)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant4?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant4).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant4(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant5)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant5?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant5).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant5(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant6)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant6?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant6).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant6(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant7)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant7(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant8)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant8), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant8?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant8).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant8(), typeInfo);
            }
            else if (value.IsShared6a266e0bc4e7ec58)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared6a266e0bc4e7ec58), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared6a266e0bc4e7ec58?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared6a266e0bc4e7ec58).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickShared6a266e0bc4e7ec58(), typeInfo);
            }
            else if (value.IsShared7d22ef7cd0f1184c)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared7d22ef7cd0f1184c), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared7d22ef7cd0f1184c?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared7d22ef7cd0f1184c).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickShared7d22ef7cd0f1184c(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant11)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant11), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant11?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant11).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant11(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant12)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant12), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant12?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant12).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant12(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant13)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant13), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant13?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant13).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant13(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant14)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant14), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant14?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant14).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant14(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant15)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant15), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant15?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant15).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant15(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant16)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant16), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant16?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant16).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant16(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant17)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant17), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant17?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant17).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant17(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant18)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant18), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant18?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant18).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant18(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant19)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant19(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant20)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant20(), typeInfo);
            }
            else if (value.IsAutoSDKShared28527e5724c9dbe4Variant21)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared28527e5724c9dbe4Variant21(), typeInfo);
            }
        }
    }
}