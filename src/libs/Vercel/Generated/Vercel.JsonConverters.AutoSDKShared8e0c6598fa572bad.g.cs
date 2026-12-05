#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public class AutoSDKShared8e0c6598fa572badJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.AutoSDKShared8e0c6598fa572bad>
    {
        /// <inheritdoc />
        public override global::Vercel.AutoSDKShared8e0c6598fa572bad Read(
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
            if (__jsonProps.Contains("prId")) __score0++;
            if (__jsonProps.Contains("ref")) __score0++;
            if (__jsonProps.Contains("repoId")) __score0++;
            if (__jsonProps.Contains("sha")) __score0++;
            if (__jsonProps.Contains("type")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("org")) __score1++;
            if (__jsonProps.Contains("prId")) __score1++;
            if (__jsonProps.Contains("ref")) __score1++;
            if (__jsonProps.Contains("repo")) __score1++;
            if (__jsonProps.Contains("sha")) __score1++;
            if (__jsonProps.Contains("type")) __score1++;
            var __score2 = 0;
            if (__jsonProps.Contains("host")) __score2++;
            if (__jsonProps.Contains("prId")) __score2++;
            if (__jsonProps.Contains("ref")) __score2++;
            if (__jsonProps.Contains("repoId")) __score2++;
            if (__jsonProps.Contains("sha")) __score2++;
            if (__jsonProps.Contains("type")) __score2++;
            var __score3 = 0;
            if (__jsonProps.Contains("host")) __score3++;
            if (__jsonProps.Contains("org")) __score3++;
            if (__jsonProps.Contains("prId")) __score3++;
            if (__jsonProps.Contains("ref")) __score3++;
            if (__jsonProps.Contains("repo")) __score3++;
            if (__jsonProps.Contains("sha")) __score3++;
            if (__jsonProps.Contains("type")) __score3++;
            var __score4 = 0;
            if (__jsonProps.Contains("prId")) __score4++;
            if (__jsonProps.Contains("ref")) __score4++;
            if (__jsonProps.Contains("repoId")) __score4++;
            if (__jsonProps.Contains("sha")) __score4++;
            if (__jsonProps.Contains("type")) __score4++;
            var __score5 = 0;
            if (__jsonProps.Contains("org")) __score5++;
            if (__jsonProps.Contains("prId")) __score5++;
            if (__jsonProps.Contains("ref")) __score5++;
            if (__jsonProps.Contains("repo")) __score5++;
            if (__jsonProps.Contains("sha")) __score5++;
            if (__jsonProps.Contains("type")) __score5++;
            var __score6 = 0;
            if (__jsonProps.Contains("prId")) __score6++;
            if (__jsonProps.Contains("projectId")) __score6++;
            if (__jsonProps.Contains("ref")) __score6++;
            if (__jsonProps.Contains("sha")) __score6++;
            if (__jsonProps.Contains("type")) __score6++;
            var __score7 = 0;
            if (__jsonProps.Contains("prId")) __score7++;
            if (__jsonProps.Contains("ref")) __score7++;
            if (__jsonProps.Contains("repoUuid")) __score7++;
            if (__jsonProps.Contains("sha")) __score7++;
            if (__jsonProps.Contains("type")) __score7++;
            if (__jsonProps.Contains("workspaceUuid")) __score7++;
            var __score8 = 0;
            if (__jsonProps.Contains("owner")) __score8++;
            if (__jsonProps.Contains("prId")) __score8++;
            if (__jsonProps.Contains("ref")) __score8++;
            if (__jsonProps.Contains("sha")) __score8++;
            if (__jsonProps.Contains("slug")) __score8++;
            if (__jsonProps.Contains("type")) __score8++;
            var __score9 = 0;
            if (__jsonProps.Contains("commitMetadata")) __score9++;
            if (__jsonProps.Contains("commitMetadata.author")) __score9++;
            if (__jsonProps.Contains("commitMetadata.committer")) __score9++;
            if (__jsonProps.Contains("commitMetadata.message")) __score9++;
            if (__jsonProps.Contains("org")) __score9++;
            if (__jsonProps.Contains("prId")) __score9++;
            if (__jsonProps.Contains("ref")) __score9++;
            if (__jsonProps.Contains("repo")) __score9++;
            if (__jsonProps.Contains("repoId")) __score9++;
            if (__jsonProps.Contains("repoPushedAt")) __score9++;
            if (__jsonProps.Contains("sha")) __score9++;
            if (__jsonProps.Contains("type")) __score9++;
            var __score10 = 0;
            if (__jsonProps.Contains("owner")) __score10++;
            if (__jsonProps.Contains("prId")) __score10++;
            if (__jsonProps.Contains("ref")) __score10++;
            if (__jsonProps.Contains("repo")) __score10++;
            if (__jsonProps.Contains("repoId")) __score10++;
            if (__jsonProps.Contains("sha")) __score10++;
            if (__jsonProps.Contains("type")) __score10++;
            var __score11 = 0;
            if (__jsonProps.Contains("apiBaseUrl")) __score11++;
            if (__jsonProps.Contains("cloneUrl")) __score11++;
            if (__jsonProps.Contains("entireCloneUrl")) __score11++;
            if (__jsonProps.Contains("owner")) __score11++;
            if (__jsonProps.Contains("path")) __score11++;
            if (__jsonProps.Contains("prId")) __score11++;
            if (__jsonProps.Contains("ref")) __score11++;
            if (__jsonProps.Contains("repo")) __score11++;
            if (__jsonProps.Contains("repoId")) __score11++;
            if (__jsonProps.Contains("sha")) __score11++;
            if (__jsonProps.Contains("type")) __score11++;
            var __score12 = 0;
            if (__jsonProps.Contains("gitUrl")) __score12++;
            if (__jsonProps.Contains("ref")) __score12++;
            if (__jsonProps.Contains("sha")) __score12++;
            if (__jsonProps.Contains("type")) __score12++;
            var __score13 = 0;
            if (__jsonProps.Contains("org")) __score13++;
            if (__jsonProps.Contains("ref")) __score13++;
            if (__jsonProps.Contains("repo")) __score13++;
            if (__jsonProps.Contains("repoId")) __score13++;
            if (__jsonProps.Contains("sha")) __score13++;
            if (__jsonProps.Contains("type")) __score13++;
            var __score14 = 0;
            if (__jsonProps.Contains("host")) __score14++;
            if (__jsonProps.Contains("org")) __score14++;
            if (__jsonProps.Contains("ref")) __score14++;
            if (__jsonProps.Contains("repo")) __score14++;
            if (__jsonProps.Contains("repoId")) __score14++;
            if (__jsonProps.Contains("sha")) __score14++;
            if (__jsonProps.Contains("type")) __score14++;
            var __score15 = 0;
            if (__jsonProps.Contains("org")) __score15++;
            if (__jsonProps.Contains("ref")) __score15++;
            if (__jsonProps.Contains("repo")) __score15++;
            if (__jsonProps.Contains("repoId")) __score15++;
            if (__jsonProps.Contains("sha")) __score15++;
            if (__jsonProps.Contains("type")) __score15++;
            var __score16 = 0;
            if (__jsonProps.Contains("projectId")) __score16++;
            if (__jsonProps.Contains("ref")) __score16++;
            if (__jsonProps.Contains("sha")) __score16++;
            if (__jsonProps.Contains("type")) __score16++;
            var __score17 = 0;
            if (__jsonProps.Contains("owner")) __score17++;
            if (__jsonProps.Contains("ref")) __score17++;
            if (__jsonProps.Contains("repoUuid")) __score17++;
            if (__jsonProps.Contains("sha")) __score17++;
            if (__jsonProps.Contains("slug")) __score17++;
            if (__jsonProps.Contains("type")) __score17++;
            if (__jsonProps.Contains("workspaceUuid")) __score17++;
            var __score18 = 0;
            if (__jsonProps.Contains("commitMetadata")) __score18++;
            if (__jsonProps.Contains("commitMetadata.author")) __score18++;
            if (__jsonProps.Contains("commitMetadata.committer")) __score18++;
            if (__jsonProps.Contains("commitMetadata.message")) __score18++;
            if (__jsonProps.Contains("org")) __score18++;
            if (__jsonProps.Contains("ref")) __score18++;
            if (__jsonProps.Contains("repo")) __score18++;
            if (__jsonProps.Contains("repoId")) __score18++;
            if (__jsonProps.Contains("repoPushedAt")) __score18++;
            if (__jsonProps.Contains("sha")) __score18++;
            if (__jsonProps.Contains("type")) __score18++;
            var __score19 = 0;
            if (__jsonProps.Contains("owner")) __score19++;
            if (__jsonProps.Contains("ref")) __score19++;
            if (__jsonProps.Contains("repo")) __score19++;
            if (__jsonProps.Contains("repoId")) __score19++;
            if (__jsonProps.Contains("sha")) __score19++;
            if (__jsonProps.Contains("type")) __score19++;
            var __score20 = 0;
            if (__jsonProps.Contains("apiBaseUrl")) __score20++;
            if (__jsonProps.Contains("cloneUrl")) __score20++;
            if (__jsonProps.Contains("entireCloneUrl")) __score20++;
            if (__jsonProps.Contains("owner")) __score20++;
            if (__jsonProps.Contains("path")) __score20++;
            if (__jsonProps.Contains("ref")) __score20++;
            if (__jsonProps.Contains("repo")) __score20++;
            if (__jsonProps.Contains("repoId")) __score20++;
            if (__jsonProps.Contains("sha")) __score20++;
            if (__jsonProps.Contains("type")) __score20++;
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

            global::Vercel.AutoSDKShared8e0c6598fa572badVariant1? autoSDKShared8e0c6598fa572badVariant1 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant2? autoSDKShared8e0c6598fa572badVariant2 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant3? autoSDKShared8e0c6598fa572badVariant3 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant4? autoSDKShared8e0c6598fa572badVariant4 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant5? autoSDKShared8e0c6598fa572badVariant5 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant6? autoSDKShared8e0c6598fa572badVariant6 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant7? autoSDKShared8e0c6598fa572badVariant7 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant8? autoSDKShared8e0c6598fa572badVariant8 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant9? autoSDKShared8e0c6598fa572badVariant9 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant10? autoSDKShared8e0c6598fa572badVariant10 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant11? autoSDKShared8e0c6598fa572badVariant11 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant12? autoSDKShared8e0c6598fa572badVariant12 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant13? autoSDKShared8e0c6598fa572badVariant13 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant14? autoSDKShared8e0c6598fa572badVariant14 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant15? autoSDKShared8e0c6598fa572badVariant15 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant16? autoSDKShared8e0c6598fa572badVariant16 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant17? autoSDKShared8e0c6598fa572badVariant17 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant18? autoSDKShared8e0c6598fa572badVariant18 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant19? autoSDKShared8e0c6598fa572badVariant19 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant20? autoSDKShared8e0c6598fa572badVariant20 = default;
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant21? autoSDKShared8e0c6598fa572badVariant21 = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant1> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant1).Name}");
                        autoSDKShared8e0c6598fa572badVariant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant2> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant2).Name}");
                        autoSDKShared8e0c6598fa572badVariant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant3> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant3).Name}");
                        autoSDKShared8e0c6598fa572badVariant3 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant4> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant4).Name}");
                        autoSDKShared8e0c6598fa572badVariant4 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant5> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant5).Name}");
                        autoSDKShared8e0c6598fa572badVariant5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant6> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant6).Name}");
                        autoSDKShared8e0c6598fa572badVariant6 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant7> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant7).Name}");
                        autoSDKShared8e0c6598fa572badVariant7 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant8), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant8> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant8).Name}");
                        autoSDKShared8e0c6598fa572badVariant8 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant9), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant9> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant9).Name}");
                        autoSDKShared8e0c6598fa572badVariant9 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant10), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant10> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant10).Name}");
                        autoSDKShared8e0c6598fa572badVariant10 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant11), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant11> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant11).Name}");
                        autoSDKShared8e0c6598fa572badVariant11 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant12), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant12> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant12).Name}");
                        autoSDKShared8e0c6598fa572badVariant12 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant13), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant13> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant13).Name}");
                        autoSDKShared8e0c6598fa572badVariant13 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant14), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant14> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant14).Name}");
                        autoSDKShared8e0c6598fa572badVariant14 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant15), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant15> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant15).Name}");
                        autoSDKShared8e0c6598fa572badVariant15 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant16), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant16> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant16).Name}");
                        autoSDKShared8e0c6598fa572badVariant16 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant17), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant17> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant17).Name}");
                        autoSDKShared8e0c6598fa572badVariant17 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant18), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant18> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant18).Name}");
                        autoSDKShared8e0c6598fa572badVariant18 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant19), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant19> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant19).Name}");
                        autoSDKShared8e0c6598fa572badVariant19 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant20), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant20> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant20).Name}");
                        autoSDKShared8e0c6598fa572badVariant20 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant21), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant21> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant21).Name}");
                        autoSDKShared8e0c6598fa572badVariant21 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant1> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant1).Name}");
                    autoSDKShared8e0c6598fa572badVariant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant2> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant2).Name}");
                    autoSDKShared8e0c6598fa572badVariant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant3> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant3).Name}");
                    autoSDKShared8e0c6598fa572badVariant3 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant4> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant4).Name}");
                    autoSDKShared8e0c6598fa572badVariant4 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant5> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant5).Name}");
                    autoSDKShared8e0c6598fa572badVariant5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant6> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant6).Name}");
                    autoSDKShared8e0c6598fa572badVariant6 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant7> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant7).Name}");
                    autoSDKShared8e0c6598fa572badVariant7 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant8), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant8> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant8).Name}");
                    autoSDKShared8e0c6598fa572badVariant8 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant9), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant9> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant9).Name}");
                    autoSDKShared8e0c6598fa572badVariant9 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant10), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant10> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant10).Name}");
                    autoSDKShared8e0c6598fa572badVariant10 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant11), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant11> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant11).Name}");
                    autoSDKShared8e0c6598fa572badVariant11 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant12), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant12> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant12).Name}");
                    autoSDKShared8e0c6598fa572badVariant12 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant13), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant13> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant13).Name}");
                    autoSDKShared8e0c6598fa572badVariant13 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant14), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant14> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant14).Name}");
                    autoSDKShared8e0c6598fa572badVariant14 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant15), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant15> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant15).Name}");
                    autoSDKShared8e0c6598fa572badVariant15 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant16), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant16> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant16).Name}");
                    autoSDKShared8e0c6598fa572badVariant16 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant17), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant17> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant17).Name}");
                    autoSDKShared8e0c6598fa572badVariant17 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant18), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant18> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant18).Name}");
                    autoSDKShared8e0c6598fa572badVariant18 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant19), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant19> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant19).Name}");
                    autoSDKShared8e0c6598fa572badVariant19 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant20), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant20> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant20).Name}");
                    autoSDKShared8e0c6598fa572badVariant20 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKShared8e0c6598fa572badVariant1 == null && autoSDKShared8e0c6598fa572badVariant2 == null && autoSDKShared8e0c6598fa572badVariant3 == null && autoSDKShared8e0c6598fa572badVariant4 == null && autoSDKShared8e0c6598fa572badVariant5 == null && autoSDKShared8e0c6598fa572badVariant6 == null && autoSDKShared8e0c6598fa572badVariant7 == null && autoSDKShared8e0c6598fa572badVariant8 == null && autoSDKShared8e0c6598fa572badVariant9 == null && autoSDKShared8e0c6598fa572badVariant10 == null && autoSDKShared8e0c6598fa572badVariant11 == null && autoSDKShared8e0c6598fa572badVariant12 == null && autoSDKShared8e0c6598fa572badVariant13 == null && autoSDKShared8e0c6598fa572badVariant14 == null && autoSDKShared8e0c6598fa572badVariant15 == null && autoSDKShared8e0c6598fa572badVariant16 == null && autoSDKShared8e0c6598fa572badVariant17 == null && autoSDKShared8e0c6598fa572badVariant18 == null && autoSDKShared8e0c6598fa572badVariant19 == null && autoSDKShared8e0c6598fa572badVariant20 == null && autoSDKShared8e0c6598fa572badVariant21 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant21), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant21> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant21).Name}");
                    autoSDKShared8e0c6598fa572badVariant21 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            var __value = new global::Vercel.AutoSDKShared8e0c6598fa572bad(
                autoSDKShared8e0c6598fa572badVariant1,

                autoSDKShared8e0c6598fa572badVariant2,

                autoSDKShared8e0c6598fa572badVariant3,

                autoSDKShared8e0c6598fa572badVariant4,

                autoSDKShared8e0c6598fa572badVariant5,

                autoSDKShared8e0c6598fa572badVariant6,

                autoSDKShared8e0c6598fa572badVariant7,

                autoSDKShared8e0c6598fa572badVariant8,

                autoSDKShared8e0c6598fa572badVariant9,

                autoSDKShared8e0c6598fa572badVariant10,

                autoSDKShared8e0c6598fa572badVariant11,

                autoSDKShared8e0c6598fa572badVariant12,

                autoSDKShared8e0c6598fa572badVariant13,

                autoSDKShared8e0c6598fa572badVariant14,

                autoSDKShared8e0c6598fa572badVariant15,

                autoSDKShared8e0c6598fa572badVariant16,

                autoSDKShared8e0c6598fa572badVariant17,

                autoSDKShared8e0c6598fa572badVariant18,

                autoSDKShared8e0c6598fa572badVariant19,

                autoSDKShared8e0c6598fa572badVariant20,

                autoSDKShared8e0c6598fa572badVariant21
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.AutoSDKShared8e0c6598fa572bad value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsAutoSDKShared8e0c6598fa572badVariant1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant1(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant2)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant2?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant2).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant2(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant3?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant3).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant3(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant4)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant4?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant4).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant4(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant5)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant5?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant5).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant5(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant6)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant6?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant6).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant6(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant7)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant7?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant7).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant7(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant8)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant8), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant8?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant8).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant8(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant9)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant9), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant9?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant9).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant9(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant10)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant10), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant10?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant10).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant10(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant11)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant11), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant11?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant11).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant11(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant12)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant12), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant12?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant12).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant12(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant13)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant13), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant13?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant13).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant13(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant14)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant14), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant14?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant14).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant14(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant15)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant15), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant15?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant15).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant15(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant16)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant16), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant16?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant16).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant16(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant17)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant17), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant17?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant17).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant17(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant18)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant18), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant18?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant18).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant18(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant19)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant19), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant19?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant19).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant19(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant20)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant20), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant20?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant20).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant20(), typeInfo);
            }
            else if (value.IsAutoSDKShared8e0c6598fa572badVariant21)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant21), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared8e0c6598fa572badVariant21?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared8e0c6598fa572badVariant21).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKShared8e0c6598fa572badVariant21(), typeInfo);
            }
        }
    }
}