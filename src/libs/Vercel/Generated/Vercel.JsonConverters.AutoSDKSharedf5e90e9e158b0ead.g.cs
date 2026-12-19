#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public class AutoSDKSharedf5e90e9e158b0eadJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.AutoSDKSharedf5e90e9e158b0ead>
    {
        /// <inheritdoc />
        public override global::Vercel.AutoSDKSharedf5e90e9e158b0ead Read(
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
            if (__jsonProps.Contains("createdAt")) __score0++;
            if (__jsonProps.Contains("deployHooks")) __score0++;
            if (__jsonProps.Contains("gitCredentialId")) __score0++;
            if (__jsonProps.Contains("org")) __score0++;
            if (__jsonProps.Contains("productionBranch")) __score0++;
            if (__jsonProps.Contains("repo")) __score0++;
            if (__jsonProps.Contains("repoId")) __score0++;
            if (__jsonProps.Contains("repoOwnerId")) __score0++;
            if (__jsonProps.Contains("sourceless")) __score0++;
            if (__jsonProps.Contains("type")) __score0++;
            if (__jsonProps.Contains("updatedAt")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("createdAt")) __score1++;
            if (__jsonProps.Contains("deployHooks")) __score1++;
            if (__jsonProps.Contains("gitCredentialId")) __score1++;
            if (__jsonProps.Contains("org")) __score1++;
            if (__jsonProps.Contains("productionBranch")) __score1++;
            if (__jsonProps.Contains("repo")) __score1++;
            if (__jsonProps.Contains("repoId")) __score1++;
            if (__jsonProps.Contains("repoOwnerId")) __score1++;
            if (__jsonProps.Contains("sourceless")) __score1++;
            if (__jsonProps.Contains("type")) __score1++;
            if (__jsonProps.Contains("updatedAt")) __score1++;
            var __score2 = 0;
            if (__jsonProps.Contains("createdAt")) __score2++;
            if (__jsonProps.Contains("deployHooks")) __score2++;
            if (__jsonProps.Contains("gitCredentialId")) __score2++;
            if (__jsonProps.Contains("host")) __score2++;
            if (__jsonProps.Contains("org")) __score2++;
            if (__jsonProps.Contains("productionBranch")) __score2++;
            if (__jsonProps.Contains("repo")) __score2++;
            if (__jsonProps.Contains("repoId")) __score2++;
            if (__jsonProps.Contains("repoOwnerId")) __score2++;
            if (__jsonProps.Contains("sourceless")) __score2++;
            if (__jsonProps.Contains("type")) __score2++;
            if (__jsonProps.Contains("updatedAt")) __score2++;
            var __score3 = 0;
            if (__jsonProps.Contains("createdAt")) __score3++;
            if (__jsonProps.Contains("deployHooks")) __score3++;
            if (__jsonProps.Contains("gitCredentialId")) __score3++;
            if (__jsonProps.Contains("productionBranch")) __score3++;
            if (__jsonProps.Contains("projectId")) __score3++;
            if (__jsonProps.Contains("projectName")) __score3++;
            if (__jsonProps.Contains("projectNameWithNamespace")) __score3++;
            if (__jsonProps.Contains("projectNamespace")) __score3++;
            if (__jsonProps.Contains("projectOwnerId")) __score3++;
            if (__jsonProps.Contains("projectUrl")) __score3++;
            if (__jsonProps.Contains("sourceless")) __score3++;
            if (__jsonProps.Contains("type")) __score3++;
            if (__jsonProps.Contains("updatedAt")) __score3++;
            var __score4 = 0;
            if (__jsonProps.Contains("createdAt")) __score4++;
            if (__jsonProps.Contains("deployHooks")) __score4++;
            if (__jsonProps.Contains("gitCredentialId")) __score4++;
            if (__jsonProps.Contains("name")) __score4++;
            if (__jsonProps.Contains("owner")) __score4++;
            if (__jsonProps.Contains("productionBranch")) __score4++;
            if (__jsonProps.Contains("slug")) __score4++;
            if (__jsonProps.Contains("sourceless")) __score4++;
            if (__jsonProps.Contains("type")) __score4++;
            if (__jsonProps.Contains("updatedAt")) __score4++;
            if (__jsonProps.Contains("uuid")) __score4++;
            if (__jsonProps.Contains("workspaceUuid")) __score4++;
            var __score5 = 0;
            if (__jsonProps.Contains("createdAt")) __score5++;
            if (__jsonProps.Contains("deployHooks")) __score5++;
            if (__jsonProps.Contains("gitCredentialId")) __score5++;
            if (__jsonProps.Contains("org")) __score5++;
            if (__jsonProps.Contains("productionBranch")) __score5++;
            if (__jsonProps.Contains("repo")) __score5++;
            if (__jsonProps.Contains("repoId")) __score5++;
            if (__jsonProps.Contains("sourceless")) __score5++;
            if (__jsonProps.Contains("type")) __score5++;
            if (__jsonProps.Contains("updatedAt")) __score5++;
            var __score6 = 0;
            if (__jsonProps.Contains("createdAt")) __score6++;
            if (__jsonProps.Contains("deployHooks")) __score6++;
            if (__jsonProps.Contains("gitCredentialId")) __score6++;
            if (__jsonProps.Contains("org")) __score6++;
            if (__jsonProps.Contains("productionBranch")) __score6++;
            if (__jsonProps.Contains("repo")) __score6++;
            if (__jsonProps.Contains("repoId")) __score6++;
            if (__jsonProps.Contains("sourceless")) __score6++;
            if (__jsonProps.Contains("type")) __score6++;
            if (__jsonProps.Contains("updatedAt")) __score6++;
            var __score7 = 0;
            if (__jsonProps.Contains("createdAt")) __score7++;
            if (__jsonProps.Contains("deployHooks")) __score7++;
            if (__jsonProps.Contains("gitCredentialId")) __score7++;
            if (__jsonProps.Contains("owner")) __score7++;
            if (__jsonProps.Contains("ownerId")) __score7++;
            if (__jsonProps.Contains("productionBranch")) __score7++;
            if (__jsonProps.Contains("repo")) __score7++;
            if (__jsonProps.Contains("repoId")) __score7++;
            if (__jsonProps.Contains("sourceless")) __score7++;
            if (__jsonProps.Contains("type")) __score7++;
            if (__jsonProps.Contains("updatedAt")) __score7++;
            var __score8 = 0;
            if (__jsonProps.Contains("apiBaseUrl")) __score8++;
            if (__jsonProps.Contains("cloneUrl")) __score8++;
            if (__jsonProps.Contains("createdAt")) __score8++;
            if (__jsonProps.Contains("deployHooks")) __score8++;
            if (__jsonProps.Contains("entireCloneUrl")) __score8++;
            if (__jsonProps.Contains("gitCredentialId")) __score8++;
            if (__jsonProps.Contains("owner")) __score8++;
            if (__jsonProps.Contains("ownerId")) __score8++;
            if (__jsonProps.Contains("path")) __score8++;
            if (__jsonProps.Contains("productionBranch")) __score8++;
            if (__jsonProps.Contains("repo")) __score8++;
            if (__jsonProps.Contains("repoId")) __score8++;
            if (__jsonProps.Contains("sourceless")) __score8++;
            if (__jsonProps.Contains("type")) __score8++;
            if (__jsonProps.Contains("updatedAt")) __score8++;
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

            global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant1? autoSDKSharedf5e90e9e158b0eadVariant1 = default;
            global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant2? autoSDKSharedf5e90e9e158b0eadVariant2 = default;
            global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant3? autoSDKSharedf5e90e9e158b0eadVariant3 = default;
            global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant4? autoSDKSharedf5e90e9e158b0eadVariant4 = default;
            global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant5? autoSDKSharedf5e90e9e158b0eadVariant5 = default;
            global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant6? autoSDKSharedf5e90e9e158b0eadVariant6 = default;
            global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant7? autoSDKSharedf5e90e9e158b0eadVariant7 = default;
            global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant8? autoSDKSharedf5e90e9e158b0eadVariant8 = default;
            global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant9? autoSDKSharedf5e90e9e158b0eadVariant9 = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant1> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant1).Name}");
                        autoSDKSharedf5e90e9e158b0eadVariant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant2> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant2).Name}");
                        autoSDKSharedf5e90e9e158b0eadVariant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant3> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant3).Name}");
                        autoSDKSharedf5e90e9e158b0eadVariant3 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant4> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant4).Name}");
                        autoSDKSharedf5e90e9e158b0eadVariant4 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant5> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant5).Name}");
                        autoSDKSharedf5e90e9e158b0eadVariant5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant6> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant6).Name}");
                        autoSDKSharedf5e90e9e158b0eadVariant6 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant7> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant7).Name}");
                        autoSDKSharedf5e90e9e158b0eadVariant7 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant8), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant8> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant8).Name}");
                        autoSDKSharedf5e90e9e158b0eadVariant8 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant9), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant9> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant9).Name}");
                        autoSDKSharedf5e90e9e158b0eadVariant9 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedf5e90e9e158b0eadVariant1 == null && autoSDKSharedf5e90e9e158b0eadVariant2 == null && autoSDKSharedf5e90e9e158b0eadVariant3 == null && autoSDKSharedf5e90e9e158b0eadVariant4 == null && autoSDKSharedf5e90e9e158b0eadVariant5 == null && autoSDKSharedf5e90e9e158b0eadVariant6 == null && autoSDKSharedf5e90e9e158b0eadVariant7 == null && autoSDKSharedf5e90e9e158b0eadVariant8 == null && autoSDKSharedf5e90e9e158b0eadVariant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant1> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant1).Name}");
                    autoSDKSharedf5e90e9e158b0eadVariant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedf5e90e9e158b0eadVariant1 == null && autoSDKSharedf5e90e9e158b0eadVariant2 == null && autoSDKSharedf5e90e9e158b0eadVariant3 == null && autoSDKSharedf5e90e9e158b0eadVariant4 == null && autoSDKSharedf5e90e9e158b0eadVariant5 == null && autoSDKSharedf5e90e9e158b0eadVariant6 == null && autoSDKSharedf5e90e9e158b0eadVariant7 == null && autoSDKSharedf5e90e9e158b0eadVariant8 == null && autoSDKSharedf5e90e9e158b0eadVariant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant2> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant2).Name}");
                    autoSDKSharedf5e90e9e158b0eadVariant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedf5e90e9e158b0eadVariant1 == null && autoSDKSharedf5e90e9e158b0eadVariant2 == null && autoSDKSharedf5e90e9e158b0eadVariant3 == null && autoSDKSharedf5e90e9e158b0eadVariant4 == null && autoSDKSharedf5e90e9e158b0eadVariant5 == null && autoSDKSharedf5e90e9e158b0eadVariant6 == null && autoSDKSharedf5e90e9e158b0eadVariant7 == null && autoSDKSharedf5e90e9e158b0eadVariant8 == null && autoSDKSharedf5e90e9e158b0eadVariant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant3> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant3).Name}");
                    autoSDKSharedf5e90e9e158b0eadVariant3 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedf5e90e9e158b0eadVariant1 == null && autoSDKSharedf5e90e9e158b0eadVariant2 == null && autoSDKSharedf5e90e9e158b0eadVariant3 == null && autoSDKSharedf5e90e9e158b0eadVariant4 == null && autoSDKSharedf5e90e9e158b0eadVariant5 == null && autoSDKSharedf5e90e9e158b0eadVariant6 == null && autoSDKSharedf5e90e9e158b0eadVariant7 == null && autoSDKSharedf5e90e9e158b0eadVariant8 == null && autoSDKSharedf5e90e9e158b0eadVariant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant4> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant4).Name}");
                    autoSDKSharedf5e90e9e158b0eadVariant4 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedf5e90e9e158b0eadVariant1 == null && autoSDKSharedf5e90e9e158b0eadVariant2 == null && autoSDKSharedf5e90e9e158b0eadVariant3 == null && autoSDKSharedf5e90e9e158b0eadVariant4 == null && autoSDKSharedf5e90e9e158b0eadVariant5 == null && autoSDKSharedf5e90e9e158b0eadVariant6 == null && autoSDKSharedf5e90e9e158b0eadVariant7 == null && autoSDKSharedf5e90e9e158b0eadVariant8 == null && autoSDKSharedf5e90e9e158b0eadVariant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant5> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant5).Name}");
                    autoSDKSharedf5e90e9e158b0eadVariant5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedf5e90e9e158b0eadVariant1 == null && autoSDKSharedf5e90e9e158b0eadVariant2 == null && autoSDKSharedf5e90e9e158b0eadVariant3 == null && autoSDKSharedf5e90e9e158b0eadVariant4 == null && autoSDKSharedf5e90e9e158b0eadVariant5 == null && autoSDKSharedf5e90e9e158b0eadVariant6 == null && autoSDKSharedf5e90e9e158b0eadVariant7 == null && autoSDKSharedf5e90e9e158b0eadVariant8 == null && autoSDKSharedf5e90e9e158b0eadVariant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant6> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant6).Name}");
                    autoSDKSharedf5e90e9e158b0eadVariant6 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedf5e90e9e158b0eadVariant1 == null && autoSDKSharedf5e90e9e158b0eadVariant2 == null && autoSDKSharedf5e90e9e158b0eadVariant3 == null && autoSDKSharedf5e90e9e158b0eadVariant4 == null && autoSDKSharedf5e90e9e158b0eadVariant5 == null && autoSDKSharedf5e90e9e158b0eadVariant6 == null && autoSDKSharedf5e90e9e158b0eadVariant7 == null && autoSDKSharedf5e90e9e158b0eadVariant8 == null && autoSDKSharedf5e90e9e158b0eadVariant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant7> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant7).Name}");
                    autoSDKSharedf5e90e9e158b0eadVariant7 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedf5e90e9e158b0eadVariant1 == null && autoSDKSharedf5e90e9e158b0eadVariant2 == null && autoSDKSharedf5e90e9e158b0eadVariant3 == null && autoSDKSharedf5e90e9e158b0eadVariant4 == null && autoSDKSharedf5e90e9e158b0eadVariant5 == null && autoSDKSharedf5e90e9e158b0eadVariant6 == null && autoSDKSharedf5e90e9e158b0eadVariant7 == null && autoSDKSharedf5e90e9e158b0eadVariant8 == null && autoSDKSharedf5e90e9e158b0eadVariant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant8), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant8> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant8).Name}");
                    autoSDKSharedf5e90e9e158b0eadVariant8 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (autoSDKSharedf5e90e9e158b0eadVariant1 == null && autoSDKSharedf5e90e9e158b0eadVariant2 == null && autoSDKSharedf5e90e9e158b0eadVariant3 == null && autoSDKSharedf5e90e9e158b0eadVariant4 == null && autoSDKSharedf5e90e9e158b0eadVariant5 == null && autoSDKSharedf5e90e9e158b0eadVariant6 == null && autoSDKSharedf5e90e9e158b0eadVariant7 == null && autoSDKSharedf5e90e9e158b0eadVariant8 == null && autoSDKSharedf5e90e9e158b0eadVariant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant9), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant9> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant9).Name}");
                    autoSDKSharedf5e90e9e158b0eadVariant9 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            var __value = new global::Vercel.AutoSDKSharedf5e90e9e158b0ead(
                autoSDKSharedf5e90e9e158b0eadVariant1,

                autoSDKSharedf5e90e9e158b0eadVariant2,

                autoSDKSharedf5e90e9e158b0eadVariant3,

                autoSDKSharedf5e90e9e158b0eadVariant4,

                autoSDKSharedf5e90e9e158b0eadVariant5,

                autoSDKSharedf5e90e9e158b0eadVariant6,

                autoSDKSharedf5e90e9e158b0eadVariant7,

                autoSDKSharedf5e90e9e158b0eadVariant8,

                autoSDKSharedf5e90e9e158b0eadVariant9
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.AutoSDKSharedf5e90e9e158b0ead value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsAutoSDKSharedf5e90e9e158b0eadVariant1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedf5e90e9e158b0eadVariant1(), typeInfo);
            }
            else if (value.IsAutoSDKSharedf5e90e9e158b0eadVariant2)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant2?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant2).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedf5e90e9e158b0eadVariant2(), typeInfo);
            }
            else if (value.IsAutoSDKSharedf5e90e9e158b0eadVariant3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant3?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant3).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedf5e90e9e158b0eadVariant3(), typeInfo);
            }
            else if (value.IsAutoSDKSharedf5e90e9e158b0eadVariant4)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant4?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant4).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedf5e90e9e158b0eadVariant4(), typeInfo);
            }
            else if (value.IsAutoSDKSharedf5e90e9e158b0eadVariant5)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant5?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant5).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedf5e90e9e158b0eadVariant5(), typeInfo);
            }
            else if (value.IsAutoSDKSharedf5e90e9e158b0eadVariant6)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant6?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant6).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedf5e90e9e158b0eadVariant6(), typeInfo);
            }
            else if (value.IsAutoSDKSharedf5e90e9e158b0eadVariant7)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant7?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant7).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedf5e90e9e158b0eadVariant7(), typeInfo);
            }
            else if (value.IsAutoSDKSharedf5e90e9e158b0eadVariant8)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant8), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant8?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant8).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedf5e90e9e158b0eadVariant8(), typeInfo);
            }
            else if (value.IsAutoSDKSharedf5e90e9e158b0eadVariant9)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant9), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant9?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vercel.AutoSDKSharedf5e90e9e158b0eadVariant9).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoSDKSharedf5e90e9e158b0eadVariant9(), typeInfo);
            }
        }
    }
}