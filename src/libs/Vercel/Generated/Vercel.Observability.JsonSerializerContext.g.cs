
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        GenerationMode = global::System.Text.Json.Serialization.JsonSourceGenerationMode.Metadata
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>), TypeInfoPropertyName = "DictionaryStringString_System_Collections_Generic_Dictionary_string_string")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.ObservabilityApiErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.QueryObservabilityMetricsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.UpdateObservabilityMetricMetadataRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.UpdateObservabilityMetricMetadataRequestUnit), TypeInfoPropertyName = "UpdateObservabilityMetricMetadataRequestUnit2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.UpdateObservabilityConfigurationProjectRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.CreateObservabilityQueryRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.ListObservabilityMetricsKind), TypeInfoPropertyName = "ListObservabilityMetricsKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.ListObservabilityMetricsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vercel.ListObservabilityMetricsResponseMetric>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.ListObservabilityMetricsResponseMetric))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.ListObservabilityMetricsResponseMetricKind), TypeInfoPropertyName = "ListObservabilityMetricsResponseMetricKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.ListObservabilityMetricsResponsePagination))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.QueryObservabilityMetricsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.ListObservabilityMetricAttributesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.ListObservabilityMetricAttributesResponsePagination))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.GetObservabilityMetricMetadataResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.GetObservabilityMetricMetadataResponseMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.GetObservabilityMetricMetadataResponseMetadataUnit), TypeInfoPropertyName = "GetObservabilityMetricMetadataResponseMetadataUnit2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.UpdateObservabilityMetricMetadataResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.UpdateObservabilityMetricMetadataResponseMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.UpdateObservabilityMetricMetadataResponseMetadataUnit), TypeInfoPropertyName = "UpdateObservabilityMetricMetadataResponseMetadataUnit2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.DeleteObservabilityMetricMetadataResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.GetObservabilityConfigurationProjectsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vercel.GetObservabilityConfigurationProjectsResponseDisabledProject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.GetObservabilityConfigurationProjectsResponseDisabledProject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.UpdateObservabilityConfigurationProjectResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.GetObservabilitySchemaResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vercel.GetObservabilitySchemaResponseMetric>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.GetObservabilitySchemaResponseMetric))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vercel.GetObservabilitySchemaByMetricIdResponseItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.GetObservabilitySchemaByMetricIdResponseItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vercel.GetObservabilitySchemaByMetricIdResponseItemDimension>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.GetObservabilitySchemaByMetricIdResponseItemDimension))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, double>), TypeInfoPropertyName = "DictionaryStringDouble_System_Collections_Generic_Dictionary_string_double")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, int>), TypeInfoPropertyName = "DictionaryStringInt32_System_Collections_Generic_Dictionary_string_int")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, int?>), TypeInfoPropertyName = "DictionaryStringInt32_System_Collections_Generic_Dictionary_string_int_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string?>), TypeInfoPropertyName = "DictionaryStringString_System_Collections_Generic_Dictionary_string_string_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, double?>), TypeInfoPropertyName = "DictionaryStringDouble_System_Collections_Generic_Dictionary_string_double_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.UpdateObservabilityMetricMetadataRequestUnit?), TypeInfoPropertyName = "NullableUpdateObservabilityMetricMetadataRequestUnit2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.ListObservabilityMetricsKind?), TypeInfoPropertyName = "NullableListObservabilityMetricsKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.ListObservabilityMetricsResponseMetricKind?), TypeInfoPropertyName = "NullableListObservabilityMetricsResponseMetricKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.GetObservabilityMetricMetadataResponseMetadataUnit?), TypeInfoPropertyName = "NullableGetObservabilityMetricMetadataResponseMetadataUnit2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vercel.UpdateObservabilityMetricMetadataResponseMetadataUnit?), TypeInfoPropertyName = "NullableUpdateObservabilityMetricMetadataResponseMetadataUnit2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vercel.ListObservabilityMetricsResponseMetric>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vercel.GetObservabilityConfigurationProjectsResponseDisabledProject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vercel.GetObservabilitySchemaResponseMetric>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vercel.GetObservabilitySchemaByMetricIdResponseItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vercel.GetObservabilitySchemaByMetricIdResponseItemDimension>))]
    internal sealed partial class ObservabilitySourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ObservabilitySourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static ObservabilitySourceGenerationContext Default { get; } = new(DefaultOptions);

        private ObservabilitySourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            global::Vercel.PartitionCoreSourceGenerationContext.AddConverters(options);
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Vercel.UpdateObservabilityMetricMetadataRequestUnit)

                    || typeToConvert == typeof(global::Vercel.UpdateObservabilityMetricMetadataRequestUnit?)

                    || typeToConvert == typeof(global::Vercel.ListObservabilityMetricsKind)

                    || typeToConvert == typeof(global::Vercel.ListObservabilityMetricsKind?)

                    || typeToConvert == typeof(global::Vercel.ListObservabilityMetricsResponseMetricKind)

                    || typeToConvert == typeof(global::Vercel.ListObservabilityMetricsResponseMetricKind?)

                    || typeToConvert == typeof(global::Vercel.GetObservabilityMetricMetadataResponseMetadataUnit)

                    || typeToConvert == typeof(global::Vercel.GetObservabilityMetricMetadataResponseMetadataUnit?)

                    || typeToConvert == typeof(global::Vercel.UpdateObservabilityMetricMetadataResponseMetadataUnit)

                    || typeToConvert == typeof(global::Vercel.UpdateObservabilityMetricMetadataResponseMetadataUnit?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Vercel.UpdateObservabilityMetricMetadataRequestUnit))
                {
                    return new global::Vercel.JsonConverters.UpdateObservabilityMetricMetadataRequestUnitJsonConverter();
                }

                if (typeToConvert == typeof(global::Vercel.UpdateObservabilityMetricMetadataRequestUnit?))
                {
                    return new global::Vercel.JsonConverters.UpdateObservabilityMetricMetadataRequestUnitNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vercel.ListObservabilityMetricsKind))
                {
                    return new global::Vercel.JsonConverters.ListObservabilityMetricsKindJsonConverter();
                }

                if (typeToConvert == typeof(global::Vercel.ListObservabilityMetricsKind?))
                {
                    return new global::Vercel.JsonConverters.ListObservabilityMetricsKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vercel.ListObservabilityMetricsResponseMetricKind))
                {
                    return new global::Vercel.JsonConverters.ListObservabilityMetricsResponseMetricKindJsonConverter();
                }

                if (typeToConvert == typeof(global::Vercel.ListObservabilityMetricsResponseMetricKind?))
                {
                    return new global::Vercel.JsonConverters.ListObservabilityMetricsResponseMetricKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vercel.GetObservabilityMetricMetadataResponseMetadataUnit))
                {
                    return new global::Vercel.JsonConverters.GetObservabilityMetricMetadataResponseMetadataUnitJsonConverter();
                }

                if (typeToConvert == typeof(global::Vercel.GetObservabilityMetricMetadataResponseMetadataUnit?))
                {
                    return new global::Vercel.JsonConverters.GetObservabilityMetricMetadataResponseMetadataUnitNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vercel.UpdateObservabilityMetricMetadataResponseMetadataUnit))
                {
                    return new global::Vercel.JsonConverters.UpdateObservabilityMetricMetadataResponseMetadataUnitJsonConverter();
                }

                if (typeToConvert == typeof(global::Vercel.UpdateObservabilityMetricMetadataResponseMetadataUnit?))
                {
                    return new global::Vercel.JsonConverters.UpdateObservabilityMetricMetadataResponseMetadataUnitNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[2];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new ObservabilitySourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),

                    1 => global::Vercel.PartitionCoreSourceGenerationContext.TypeInfoResolver,
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}