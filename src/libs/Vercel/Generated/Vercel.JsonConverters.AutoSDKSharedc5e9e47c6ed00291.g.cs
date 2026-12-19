#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public class AutoSDKSharedc5e9e47c6ed00291JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.AutoSDKSharedc5e9e47c6ed00291>
    {
        /// <inheritdoc />
        public override global::Vercel.AutoSDKSharedc5e9e47c6ed00291 Read(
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

                }
            }

            var __score0 = 0;
            if (__jsonProps.Contains("defaultBranch")) __score0++;
            if (__jsonProps.Contains("name")) __score0++;
            if (__jsonProps.Contains("namespace")) __score0++;
            if (__jsonProps.Contains("ownerType")) __score0++;
            if (__jsonProps.Contains("path")) __score0++;
            if (__jsonProps.Contains("private")) __score0++;
            if (__jsonProps.Contains("projectId")) __score0++;
            if (__jsonProps.Contains("type")) __score0++;
            if (__jsonProps.Contains("url")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("defaultBranch")) __score1++;
            if (__jsonProps.Contains("name")) __score1++;
            if (__jsonProps.Contains("org")) __score1++;
            if (__jsonProps.Contains("ownerType")) __score1++;
            if (__jsonProps.Contains("path")) __score1++;
            if (__jsonProps.Contains("private")) __score1++;
            if (__jsonProps.Contains("repo")) __score1++;
            if (__jsonProps.Contains("repoId")) __score1++;
            if (__jsonProps.Contains("repoOwnerId")) __score1++;
            if (__jsonProps.Contains("type")) __score1++;
            var __score2 = 0;
            if (__jsonProps.Contains("defaultBranch")) __score2++;
            if (__jsonProps.Contains("name")) __score2++;
            if (__jsonProps.Contains("owner")) __score2++;
            if (__jsonProps.Contains("ownerType")) __score2++;
            if (__jsonProps.Contains("path")) __score2++;
            if (__jsonProps.Contains("private")) __score2++;
            if (__jsonProps.Contains("repoUuid")) __score2++;
            if (__jsonProps.Contains("slug")) __score2++;
            if (__jsonProps.Contains("type")) __score2++;
            if (__jsonProps.Contains("workspaceUuid")) __score2++;
            var __score3 = 0;
            if (__jsonProps.Contains("defaultBranch")) __score3++;
            if (__jsonProps.Contains("name")) __score3++;
            if (__jsonProps.Contains("org")) __score3++;
            if (__jsonProps.Contains("ownerType")) __score3++;
            if (__jsonProps.Contains("path")) __score3++;
            if (__jsonProps.Contains("private")) __score3++;
            if (__jsonProps.Contains("repo")) __score3++;
            if (__jsonProps.Contains("type")) __score3++;
            var __score4 = 0;
            if (__jsonProps.Contains("defaultBranch")) __score4++;
            if (__jsonProps.Contains("name")) __score4++;
            if (__jsonProps.Contains("owner")) __score4++;
            if (__jsonProps.Contains("ownerType")) __score4++;
            if (__jsonProps.Contains("path")) __score4++;
            if (__jsonProps.Contains("private")) __score4++;
            if (__jsonProps.Contains("repo")) __score4++;
            if (__jsonProps.Contains("repoId")) __score4++;
            if (__jsonProps.Contains("type")) __score4++;
            var __score5 = 0;
            if (__jsonProps.Contains("apiBaseUrl")) __score5++;
            if (__jsonProps.Contains("cloneUrl")) __score5++;
            if (__jsonProps.Contains("defaultBranch")) __score5++;
            if (__jsonProps.Contains("entireCloneUrl")) __score5++;
            if (__jsonProps.Contains("name")) __score5++;
            if (__jsonProps.Contains("owner")) __score5++;
            if (__jsonProps.Contains("ownerType")) __score5++;
            if (__jsonProps.Contains("path")) __score5++;
            if (__jsonProps.Contains("private")) __score5++;
            if (__jsonProps.Contains("repo")) __score5++;
            if (__jsonProps.Contains("repoId")) __score5++;
            if (__jsonProps.Contains("type")) __score5++;
            var __bestScore = 0;
            var __bestIndex = -1;
            if (__score0 > __bestScore) { __bestScore = __score0; __bestIndex = 0; }
            if (__score1 > __bestScore) { __bestScore = __score1; __bestIndex = 1; }
            if (__score2 > __bestScore) { __bestScore = __score2; __bestIndex = 2; }
            if (__score3 > __bestScore) { __bestScore = __score3; __bestIndex = 3; }
            if (__score4 > __bestScore) { __bestScore = __score4; __bestIndex = 4; }
            if (__score5 > __bestScore) { __bestScore = __score5; __bestIndex = 5; }

            global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant1? autoSDKSharedc5e9e47c6ed00291Variant1 = default;
            global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant2? autoSDKSharedc5e9e47c6ed00291Variant2 = default;
            global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant3? autoSDKSharedc5e9e47c6ed00291Variant3 = default;
            global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant4? autoSDKSharedc5e9e47c6ed00291Variant4 = default;
            global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant5? autoSDKSharedc5e9e47c6ed00291Variant5 = default;
            global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant6? autoSDKSharedc5e9e47c6ed00291Variant6 = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant1> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant1).Name}");
                        autoSDKSharedc5e9e47c6ed00291Variant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant2> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant2).Name}");
                        autoSDKSharedc5e9e47c6ed00291Variant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant3> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant3).Name}");
                        autoSDKSharedc5e9e47c6ed00291Variant3 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant4> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant4).Name}");
                        autoSDKSharedc5e9e47c6ed00291Variant4 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant5> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant5).Name}");
                        autoSDKSharedc5e9e47c6ed00291Variant5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant6> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant6).Name}");
                        autoSDKSharedc5e9e47c6ed00291Variant6 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedc5e9e47c6ed00291Variant1 == null && autoSDKSharedc5e9e47c6ed00291Variant2 == null && autoSDKSharedc5e9e47c6ed00291Variant3 == null && autoSDKSharedc5e9e47c6ed00291Variant4 == null && autoSDKSharedc5e9e47c6ed00291Variant5 == null && autoSDKSharedc5e9e47c6ed00291Variant6 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant1> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant1).Name}");
                    autoSDKSharedc5e9e47c6ed00291Variant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedc5e9e47c6ed00291Variant1 == null && autoSDKSharedc5e9e47c6ed00291Variant2 == null && autoSDKSharedc5e9e47c6ed00291Variant3 == null && autoSDKSharedc5e9e47c6ed00291Variant4 == null && autoSDKSharedc5e9e47c6ed00291Variant5 == null && autoSDKSharedc5e9e47c6ed00291Variant6 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant2> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant2).Name}");
                    autoSDKSharedc5e9e47c6ed00291Variant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedc5e9e47c6ed00291Variant1 == null && autoSDKSharedc5e9e47c6ed00291Variant2 == null && autoSDKSharedc5e9e47c6ed00291Variant3 == null && autoSDKSharedc5e9e47c6ed00291Variant4 == null && autoSDKSharedc5e9e47c6ed00291Variant5 == null && autoSDKSharedc5e9e47c6ed00291Variant6 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant3> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant3).Name}");
                    autoSDKSharedc5e9e47c6ed00291Variant3 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedc5e9e47c6ed00291Variant1 == null && autoSDKSharedc5e9e47c6ed00291Variant2 == null && autoSDKSharedc5e9e47c6ed00291Variant3 == null && autoSDKSharedc5e9e47c6ed00291Variant4 == null && autoSDKSharedc5e9e47c6ed00291Variant5 == null && autoSDKSharedc5e9e47c6ed00291Variant6 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant4> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant4).Name}");
                    autoSDKSharedc5e9e47c6ed00291Variant4 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedc5e9e47c6ed00291Variant1 == null && autoSDKSharedc5e9e47c6ed00291Variant2 == null && autoSDKSharedc5e9e47c6ed00291Variant3 == null && autoSDKSharedc5e9e47c6ed00291Variant4 == null && autoSDKSharedc5e9e47c6ed00291Variant5 == null && autoSDKSharedc5e9e47c6ed00291Variant6 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant5> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant5).Name}");
                    autoSDKSharedc5e9e47c6ed00291Variant5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedc5e9e47c6ed00291Variant1 == null && autoSDKSharedc5e9e47c6ed00291Variant2 == null && autoSDKSharedc5e9e47c6ed00291Variant3 == null && autoSDKSharedc5e9e47c6ed00291Variant4 == null && autoSDKSharedc5e9e47c6ed00291Variant5 == null && autoSDKSharedc5e9e47c6ed00291Variant6 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant6> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant6).Name}");
                    autoSDKSharedc5e9e47c6ed00291Variant6 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            var __value = new global::Vercel.AutoSDKSharedc5e9e47c6ed00291(
                autoSDKSharedc5e9e47c6ed00291Variant1,

                autoSDKSharedc5e9e47c6ed00291Variant2,

                autoSDKSharedc5e9e47c6ed00291Variant3,

                autoSDKSharedc5e9e47c6ed00291Variant4,

                autoSDKSharedc5e9e47c6ed00291Variant5,

                autoSDKSharedc5e9e47c6ed00291Variant6
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.AutoSDKSharedc5e9e47c6ed00291 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsAutoSDKSharedc5e9e47c6ed00291Variant1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedc5e9e47c6ed00291Variant1(), typeInfo);
            }
            else if (value.IsAutoSDKSharedc5e9e47c6ed00291Variant2)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant2?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant2).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedc5e9e47c6ed00291Variant2(), typeInfo);
            }
            else if (value.IsAutoSDKSharedc5e9e47c6ed00291Variant3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant3?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant3).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedc5e9e47c6ed00291Variant3(), typeInfo);
            }
            else if (value.IsAutoSDKSharedc5e9e47c6ed00291Variant4)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant4?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant4).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedc5e9e47c6ed00291Variant4(), typeInfo);
            }
            else if (value.IsAutoSDKSharedc5e9e47c6ed00291Variant5)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant5?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant5).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedc5e9e47c6ed00291Variant5(), typeInfo);
            }
            else if (value.IsAutoSDKSharedc5e9e47c6ed00291Variant6)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant6?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedc5e9e47c6ed00291Variant6).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedc5e9e47c6ed00291Variant6(), typeInfo);
            }
        }
    }
}