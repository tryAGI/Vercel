#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public class AutoSDKSharedd58984d66bace3bdJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.AutoSDKSharedd58984d66bace3bd>
    {
        /// <inheritdoc />
        public override global::Vercel.AutoSDKSharedd58984d66bace3bd Read(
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
            if (__jsonProps.Contains("buildCommand")) __score0++;
            if (__jsonProps.Contains("builder")) __score0++;
            if (__jsonProps.Contains("builder.config")) __score0++;
            if (__jsonProps.Contains("builder.src")) __score0++;
            if (__jsonProps.Contains("builder.use")) __score0++;
            if (__jsonProps.Contains("entrypoint")) __score0++;
            if (__jsonProps.Contains("env")) __score0++;
            if (__jsonProps.Contains("framework")) __score0++;
            if (__jsonProps.Contains("group")) __score0++;
            if (__jsonProps.Contains("handlerFunction")) __score0++;
            if (__jsonProps.Contains("installCommand")) __score0++;
            if (__jsonProps.Contains("name")) __score0++;
            if (__jsonProps.Contains("preDeployCommand")) __score0++;
            if (__jsonProps.Contains("routePrefix")) __score0++;
            if (__jsonProps.Contains("routePrefixSource")) __score0++;
            if (__jsonProps.Contains("runtime")) __score0++;
            if (__jsonProps.Contains("schedule")) __score0++;
            if (__jsonProps.Contains("schema")) __score0++;
            if (__jsonProps.Contains("subdomain")) __score0++;
            if (__jsonProps.Contains("topics")) __score0++;
            if (__jsonProps.Contains("trigger")) __score0++;
            if (__jsonProps.Contains("type")) __score0++;
            if (__jsonProps.Contains("workspace")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("bindings")) __score1++;
            if (__jsonProps.Contains("buildCommand")) __score1++;
            if (__jsonProps.Contains("builder")) __score1++;
            if (__jsonProps.Contains("builder.config")) __score1++;
            if (__jsonProps.Contains("builder.src")) __score1++;
            if (__jsonProps.Contains("builder.use")) __score1++;
            if (__jsonProps.Contains("cleanUrls")) __score1++;
            if (__jsonProps.Contains("command")) __score1++;
            if (__jsonProps.Contains("devCommand")) __score1++;
            if (__jsonProps.Contains("entrypoint")) __score1++;
            if (__jsonProps.Contains("framework")) __score1++;
            if (__jsonProps.Contains("functions")) __score1++;
            if (__jsonProps.Contains("headers")) __score1++;
            if (__jsonProps.Contains("ignoreCommand")) __score1++;
            if (__jsonProps.Contains("image")) __score1++;
            if (__jsonProps.Contains("installCommand")) __score1++;
            if (__jsonProps.Contains("name")) __score1++;
            if (__jsonProps.Contains("outputDirectory")) __score1++;
            if (__jsonProps.Contains("proxy")) __score1++;
            if (__jsonProps.Contains("proxy.entrypoint")) __score1++;
            if (__jsonProps.Contains("proxy.matcher")) __score1++;
            if (__jsonProps.Contains("redirects")) __score1++;
            if (__jsonProps.Contains("rewrites")) __score1++;
            if (__jsonProps.Contains("root")) __score1++;
            if (__jsonProps.Contains("routes")) __score1++;
            if (__jsonProps.Contains("runtime")) __score1++;
            if (__jsonProps.Contains("schema")) __score1++;
            if (__jsonProps.Contains("trailingSlash")) __score1++;
            var __bestScore = 0;
            var __bestIndex = -1;
            if (__score0 > __bestScore) { __bestScore = __score0; __bestIndex = 0; }
            if (__score1 > __bestScore) { __bestScore = __score1; __bestIndex = 1; }

            global::Vercel.AutoSDKShared99ace36c02877517? shared99ace36c02877517 = default;
            global::Vercel.AutoSDKShared84331d48cfa725c5? shared84331d48cfa725c5 = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared99ace36c02877517), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared99ace36c02877517> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared99ace36c02877517).Name}");
                        shared99ace36c02877517 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared84331d48cfa725c5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared84331d48cfa725c5> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared84331d48cfa725c5).Name}");
                        shared84331d48cfa725c5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (shared99ace36c02877517 == null && shared84331d48cfa725c5 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared99ace36c02877517), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared99ace36c02877517> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared99ace36c02877517).Name}");
                    shared99ace36c02877517 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (shared99ace36c02877517 == null && shared84331d48cfa725c5 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared84331d48cfa725c5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared84331d48cfa725c5> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared84331d48cfa725c5).Name}");
                    shared84331d48cfa725c5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            var __value = new global::Vercel.AutoSDKSharedd58984d66bace3bd(
                shared99ace36c02877517,

                shared84331d48cfa725c5
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.AutoSDKSharedd58984d66bace3bd value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsShared99ace36c02877517)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared99ace36c02877517), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared99ace36c02877517?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared99ace36c02877517).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickShared99ace36c02877517(), typeInfo);
            }
            else if (value.IsShared84331d48cfa725c5)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKShared84331d48cfa725c5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKShared84331d48cfa725c5?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKShared84331d48cfa725c5).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickShared84331d48cfa725c5(), typeInfo);
            }
        }
    }
}