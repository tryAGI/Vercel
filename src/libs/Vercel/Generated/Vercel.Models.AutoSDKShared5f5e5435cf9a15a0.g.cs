#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AutoSDKShared5f5e5435cf9a15a0 : global::System.IEquatable<AutoSDKShared5f5e5435cf9a15a0>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1? AutoSDKShared5f5e5435cf9a15a0Variant1 { get; init; }
#else
        public global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1? AutoSDKShared5f5e5435cf9a15a0Variant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AutoSDKShared5f5e5435cf9a15a0Variant1))]
#endif
        public bool IsAutoSDKShared5f5e5435cf9a15a0Variant1 => AutoSDKShared5f5e5435cf9a15a0Variant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAutoSDKShared5f5e5435cf9a15a0Variant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1? value)
        {
            value = AutoSDKShared5f5e5435cf9a15a0Variant1;
            return IsAutoSDKShared5f5e5435cf9a15a0Variant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1 PickAutoSDKShared5f5e5435cf9a15a0Variant1() => AutoSDKShared5f5e5435cf9a15a0Variant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AutoSDKShared5f5e5435cf9a15a0Variant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2? AutoSDKShared5f5e5435cf9a15a0Variant2 { get; init; }
#else
        public global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2? AutoSDKShared5f5e5435cf9a15a0Variant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AutoSDKShared5f5e5435cf9a15a0Variant2))]
#endif
        public bool IsAutoSDKShared5f5e5435cf9a15a0Variant2 => AutoSDKShared5f5e5435cf9a15a0Variant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAutoSDKShared5f5e5435cf9a15a0Variant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2? value)
        {
            value = AutoSDKShared5f5e5435cf9a15a0Variant2;
            return IsAutoSDKShared5f5e5435cf9a15a0Variant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2 PickAutoSDKShared5f5e5435cf9a15a0Variant2() => AutoSDKShared5f5e5435cf9a15a0Variant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AutoSDKShared5f5e5435cf9a15a0Variant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShared5f5e5435cf9a15a0(global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1 value) => new AutoSDKShared5f5e5435cf9a15a0((global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1?(AutoSDKShared5f5e5435cf9a15a0 @this) => @this.AutoSDKShared5f5e5435cf9a15a0Variant1;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared5f5e5435cf9a15a0(global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1? value)
        {
            AutoSDKShared5f5e5435cf9a15a0Variant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShared5f5e5435cf9a15a0 FromAutoSDKShared5f5e5435cf9a15a0Variant1(global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1? value) => new AutoSDKShared5f5e5435cf9a15a0(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShared5f5e5435cf9a15a0(global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2 value) => new AutoSDKShared5f5e5435cf9a15a0((global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2?(AutoSDKShared5f5e5435cf9a15a0 @this) => @this.AutoSDKShared5f5e5435cf9a15a0Variant2;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared5f5e5435cf9a15a0(global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2? value)
        {
            AutoSDKShared5f5e5435cf9a15a0Variant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShared5f5e5435cf9a15a0 FromAutoSDKShared5f5e5435cf9a15a0Variant2(global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2? value) => new AutoSDKShared5f5e5435cf9a15a0(value);

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared5f5e5435cf9a15a0(
            global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1? autoSDKShared5f5e5435cf9a15a0Variant1,
            global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2? autoSDKShared5f5e5435cf9a15a0Variant2
            )
        {
            AutoSDKShared5f5e5435cf9a15a0Variant1 = autoSDKShared5f5e5435cf9a15a0Variant1;
            AutoSDKShared5f5e5435cf9a15a0Variant2 = autoSDKShared5f5e5435cf9a15a0Variant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            AutoSDKShared5f5e5435cf9a15a0Variant2 as object ??
            AutoSDKShared5f5e5435cf9a15a0Variant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            AutoSDKShared5f5e5435cf9a15a0Variant1?.ToString() ??
            AutoSDKShared5f5e5435cf9a15a0Variant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAutoSDKShared5f5e5435cf9a15a0Variant1 && !IsAutoSDKShared5f5e5435cf9a15a0Variant2 || !IsAutoSDKShared5f5e5435cf9a15a0Variant1 && IsAutoSDKShared5f5e5435cf9a15a0Variant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1, TResult>? autoSDKShared5f5e5435cf9a15a0Variant1 = null,
            global::System.Func<global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2, TResult>? autoSDKShared5f5e5435cf9a15a0Variant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AutoSDKShared5f5e5435cf9a15a0Variant1 is { } __value0 && autoSDKShared5f5e5435cf9a15a0Variant1 != null)
            {
                return autoSDKShared5f5e5435cf9a15a0Variant1(__value0);
            }
            else if (AutoSDKShared5f5e5435cf9a15a0Variant2 is { } __value1 && autoSDKShared5f5e5435cf9a15a0Variant2 != null)
            {
                return autoSDKShared5f5e5435cf9a15a0Variant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1>? autoSDKShared5f5e5435cf9a15a0Variant1 = null,

            global::System.Action<global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2>? autoSDKShared5f5e5435cf9a15a0Variant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AutoSDKShared5f5e5435cf9a15a0Variant1 is { } __value0)
            {
                autoSDKShared5f5e5435cf9a15a0Variant1?.Invoke(__value0);
            }
            else if (AutoSDKShared5f5e5435cf9a15a0Variant2 is { } __value1)
            {
                autoSDKShared5f5e5435cf9a15a0Variant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1>? autoSDKShared5f5e5435cf9a15a0Variant1 = null,
            global::System.Action<global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2>? autoSDKShared5f5e5435cf9a15a0Variant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AutoSDKShared5f5e5435cf9a15a0Variant1 is { } __value0)
            {
                autoSDKShared5f5e5435cf9a15a0Variant1?.Invoke(__value0);
            }
            else if (AutoSDKShared5f5e5435cf9a15a0Variant2 is { } __value1)
            {
                autoSDKShared5f5e5435cf9a15a0Variant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                AutoSDKShared5f5e5435cf9a15a0Variant1,
                typeof(global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1),
                AutoSDKShared5f5e5435cf9a15a0Variant2,
                typeof(global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(AutoSDKShared5f5e5435cf9a15a0 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant1?>.Default.Equals(AutoSDKShared5f5e5435cf9a15a0Variant1, other.AutoSDKShared5f5e5435cf9a15a0Variant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared5f5e5435cf9a15a0Variant2?>.Default.Equals(AutoSDKShared5f5e5435cf9a15a0Variant2, other.AutoSDKShared5f5e5435cf9a15a0Variant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutoSDKShared5f5e5435cf9a15a0 obj1, AutoSDKShared5f5e5435cf9a15a0 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutoSDKShared5f5e5435cf9a15a0>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutoSDKShared5f5e5435cf9a15a0 obj1, AutoSDKShared5f5e5435cf9a15a0 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutoSDKShared5f5e5435cf9a15a0 o && Equals(o);
        }
    }
}
