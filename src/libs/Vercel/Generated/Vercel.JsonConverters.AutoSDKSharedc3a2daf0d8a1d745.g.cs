#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public class AutoSDKSharedc3a2daf0d8a1d745JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.AutoSDKSharedc3a2daf0d8a1d745>
    {
        /// <inheritdoc />
        public override global::Vercel.AutoSDKSharedc3a2daf0d8a1d745 Read(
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
            if (__jsonProps.Contains("approvalRuleKey")) __score0++;
            if (__jsonProps.Contains("approvalScope")) __score0++;
            if (__jsonProps.Contains("astHash")) __score0++;
            if (__jsonProps.Contains("contentHash")) __score0++;
            if (__jsonProps.Contains("decisionHistory")) __score0++;
            if (__jsonProps.Contains("firstSeen")) __score0++;
            if (__jsonProps.Contains("id")) __score0++;
            if (__jsonProps.Contains("justification")) __score0++;
            if (__jsonProps.Contains("kind")) __score0++;
            if (__jsonProps.Contains("lastChecked")) __score0++;
            if (__jsonProps.Contains("lastSeen")) __score0++;
            if (__jsonProps.Contains("modifiedAt")) __score0++;
            if (__jsonProps.Contains("modifiedBy")) __score0++;
            if (__jsonProps.Contains("modifier")) __score0++;
            if (__jsonProps.Contains("modifier.id")) __score0++;
            if (__jsonProps.Contains("modifier.name")) __score0++;
            if (__jsonProps.Contains("modifier.type")) __score0++;
            if (__jsonProps.Contains("seenInPreview")) __score0++;
            if (__jsonProps.Contains("seenInProduction")) __score0++;
            if (__jsonProps.Contains("seenOnPages")) __score0++;
            if (__jsonProps.Contains("source")) __score0++;
            if (__jsonProps.Contains("staticSignals")) __score0++;
            if (__jsonProps.Contains("staticSignals.destinationHosts")) __score0++;
            if (__jsonProps.Contains("staticSignals.hasDynamicDestinations")) __score0++;
            if (__jsonProps.Contains("staticSignals.inputCapture")) __score0++;
            if (__jsonProps.Contains("staticSignals.networkApis")) __score0++;
            if (__jsonProps.Contains("staticSignals.obfuscation")) __score0++;
            if (__jsonProps.Contains("staticSignals.targetingKeywords")) __score0++;
            if (__jsonProps.Contains("status")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("approved")) __score1++;
            if (__jsonProps.Contains("headerName")) __score1++;
            if (__jsonProps.Contains("id")) __score1++;
            if (__jsonProps.Contains("kind")) __score1++;
            if (__jsonProps.Contains("pending")) __score1++;
            if (__jsonProps.Contains("rejected")) __score1++;
            var __score2 = 0;
            if (__jsonProps.Contains("allowlistScope")) __score2++;
            if (__jsonProps.Contains("allowlistedValue")) __score2++;
            if (__jsonProps.Contains("approvalScope")) __score2++;
            if (__jsonProps.Contains("decisionHistory")) __score2++;
            if (__jsonProps.Contains("firstSeen")) __score2++;
            if (__jsonProps.Contains("id")) __score2++;
            if (__jsonProps.Contains("initiatingScripts")) __score2++;
            if (__jsonProps.Contains("justification")) __score2++;
            if (__jsonProps.Contains("kind")) __score2++;
            if (__jsonProps.Contains("lastSeen")) __score2++;
            if (__jsonProps.Contains("modifiedAt")) __score2++;
            if (__jsonProps.Contains("modifiedBy")) __score2++;
            if (__jsonProps.Contains("modifier")) __score2++;
            if (__jsonProps.Contains("modifier.id")) __score2++;
            if (__jsonProps.Contains("modifier.name")) __score2++;
            if (__jsonProps.Contains("modifier.type")) __score2++;
            if (__jsonProps.Contains("normalization")) __score2++;
            if (__jsonProps.Contains("normalization.appliedDomain")) __score2++;
            if (__jsonProps.Contains("normalization.justification")) __score2++;
            if (__jsonProps.Contains("normalization.normalized")) __score2++;
            if (__jsonProps.Contains("normalization.pathPattern")) __score2++;
            if (__jsonProps.Contains("normalization.ruleSource")) __score2++;
            if (__jsonProps.Contains("seenInPreview")) __score2++;
            if (__jsonProps.Contains("seenInProduction")) __score2++;
            if (__jsonProps.Contains("seenOnPages")) __score2++;
            if (__jsonProps.Contains("source")) __score2++;
            if (__jsonProps.Contains("status")) __score2++;
            var __bestScore = 0;
            var __bestIndex = -1;
            if (__score0 > __bestScore) { __bestScore = __score0; __bestIndex = 0; }
            if (__score1 > __bestScore) { __bestScore = __score1; __bestIndex = 1; }
            if (__score2 > __bestScore) { __bestScore = __score2; __bestIndex = 2; }

            global::Vercel.AutoSDKShared6b0410b84d032651? shared6b0410b84d032651 = default;
            global::Vercel.AutoSDKSharedab35da6f13b8ef8e? sharedab35da6f13b8ef8e = default;
            global::Vercel.AutoSDKShared5032f46c529c51de? shared5032f46c529c51de = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared6b0410b84d032651), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared6b0410b84d032651> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared6b0410b84d032651).Name}");
                        shared6b0410b84d032651 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedab35da6f13b8ef8e), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedab35da6f13b8ef8e> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedab35da6f13b8ef8e).Name}");
                        sharedab35da6f13b8ef8e = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared5032f46c529c51de), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared5032f46c529c51de> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared5032f46c529c51de).Name}");
                        shared5032f46c529c51de = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (shared6b0410b84d032651 == null && sharedab35da6f13b8ef8e == null && shared5032f46c529c51de == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared6b0410b84d032651), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared6b0410b84d032651> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared6b0410b84d032651).Name}");
                    shared6b0410b84d032651 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (shared6b0410b84d032651 == null && sharedab35da6f13b8ef8e == null && shared5032f46c529c51de == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedab35da6f13b8ef8e), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedab35da6f13b8ef8e> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedab35da6f13b8ef8e).Name}");
                    sharedab35da6f13b8ef8e = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (shared6b0410b84d032651 == null && sharedab35da6f13b8ef8e == null && shared5032f46c529c51de == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared5032f46c529c51de), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared5032f46c529c51de> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared5032f46c529c51de).Name}");
                    shared5032f46c529c51de = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            var __value = new global::Vercel.AutoSDKSharedc3a2daf0d8a1d745(
                shared6b0410b84d032651,

                sharedab35da6f13b8ef8e,

                shared5032f46c529c51de
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.AutoSDKSharedc3a2daf0d8a1d745 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsShared6b0410b84d032651)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared6b0410b84d032651), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared6b0410b84d032651?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared6b0410b84d032651).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickShared6b0410b84d032651(), typeInfo);
            }
            else if (value.IsSharedab35da6f13b8ef8e)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedab35da6f13b8ef8e), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedab35da6f13b8ef8e?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedab35da6f13b8ef8e).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSharedab35da6f13b8ef8e(), typeInfo);
            }
            else if (value.IsShared5032f46c529c51de)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared5032f46c529c51de), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared5032f46c529c51de?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared5032f46c529c51de).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickShared5032f46c529c51de(), typeInfo);
            }
        }
    }
}