#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AutoSDKShared8c0c70819b1ba4d0 : global::System.IEquatable<AutoSDKShared8c0c70819b1ba4d0>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared57a368271f301217? Shared57a368271f301217 { get; init; }
#else
        public global::Vercel.AutoSDKShared57a368271f301217? Shared57a368271f301217 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared57a368271f301217))]
#endif
        public bool IsShared57a368271f301217 => Shared57a368271f301217 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared57a368271f301217(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared57a368271f301217? value)
        {
            value = Shared57a368271f301217;
            return IsShared57a368271f301217;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared57a368271f301217 PickShared57a368271f301217() => Shared57a368271f301217 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared57a368271f301217' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared1be57e82fc20ba42? Shared1be57e82fc20ba42 { get; init; }
#else
        public global::Vercel.AutoSDKShared1be57e82fc20ba42? Shared1be57e82fc20ba42 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared1be57e82fc20ba42))]
#endif
        public bool IsShared1be57e82fc20ba42 => Shared1be57e82fc20ba42 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared1be57e82fc20ba42(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared1be57e82fc20ba42? value)
        {
            value = Shared1be57e82fc20ba42;
            return IsShared1be57e82fc20ba42;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared1be57e82fc20ba42 PickShared1be57e82fc20ba42() => Shared1be57e82fc20ba42 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared1be57e82fc20ba42' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShared8c0c70819b1ba4d0(global::Vercel.AutoSDKShared57a368271f301217 value) => new AutoSDKShared8c0c70819b1ba4d0((global::Vercel.AutoSDKShared57a368271f301217?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared57a368271f301217?(AutoSDKShared8c0c70819b1ba4d0 @this) => @this.Shared57a368271f301217;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared8c0c70819b1ba4d0(global::Vercel.AutoSDKShared57a368271f301217? value)
        {
            Shared57a368271f301217 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShared8c0c70819b1ba4d0 FromShared57a368271f301217(global::Vercel.AutoSDKShared57a368271f301217? value) => new AutoSDKShared8c0c70819b1ba4d0(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShared8c0c70819b1ba4d0(global::Vercel.AutoSDKShared1be57e82fc20ba42 value) => new AutoSDKShared8c0c70819b1ba4d0((global::Vercel.AutoSDKShared1be57e82fc20ba42?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared1be57e82fc20ba42?(AutoSDKShared8c0c70819b1ba4d0 @this) => @this.Shared1be57e82fc20ba42;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared8c0c70819b1ba4d0(global::Vercel.AutoSDKShared1be57e82fc20ba42? value)
        {
            Shared1be57e82fc20ba42 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShared8c0c70819b1ba4d0 FromShared1be57e82fc20ba42(global::Vercel.AutoSDKShared1be57e82fc20ba42? value) => new AutoSDKShared8c0c70819b1ba4d0(value);

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared8c0c70819b1ba4d0(
            global::Vercel.AutoSDKShared57a368271f301217? shared57a368271f301217,
            global::Vercel.AutoSDKShared1be57e82fc20ba42? shared1be57e82fc20ba42
            )
        {
            Shared57a368271f301217 = shared57a368271f301217;
            Shared1be57e82fc20ba42 = shared1be57e82fc20ba42;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Shared1be57e82fc20ba42 as object ??
            Shared57a368271f301217 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Shared57a368271f301217?.ToString() ??
            Shared1be57e82fc20ba42?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsShared57a368271f301217 && !IsShared1be57e82fc20ba42 || !IsShared57a368271f301217 && IsShared1be57e82fc20ba42;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vercel.AutoSDKShared57a368271f301217, TResult>? shared57a368271f301217 = null,
            global::System.Func<global::Vercel.AutoSDKShared1be57e82fc20ba42, TResult>? shared1be57e82fc20ba42 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared57a368271f301217 is { } __value0 && shared57a368271f301217 != null)
            {
                return shared57a368271f301217(__value0);
            }
            else if (Shared1be57e82fc20ba42 is { } __value1 && shared1be57e82fc20ba42 != null)
            {
                return shared1be57e82fc20ba42(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vercel.AutoSDKShared57a368271f301217>? shared57a368271f301217 = null,

            global::System.Action<global::Vercel.AutoSDKShared1be57e82fc20ba42>? shared1be57e82fc20ba42 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared57a368271f301217 is { } __value0)
            {
                shared57a368271f301217?.Invoke(__value0);
            }
            else if (Shared1be57e82fc20ba42 is { } __value1)
            {
                shared1be57e82fc20ba42?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vercel.AutoSDKShared57a368271f301217>? shared57a368271f301217 = null,
            global::System.Action<global::Vercel.AutoSDKShared1be57e82fc20ba42>? shared1be57e82fc20ba42 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared57a368271f301217 is { } __value0)
            {
                shared57a368271f301217?.Invoke(__value0);
            }
            else if (Shared1be57e82fc20ba42 is { } __value1)
            {
                shared1be57e82fc20ba42?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Shared57a368271f301217,
                typeof(global::Vercel.AutoSDKShared57a368271f301217),
                Shared1be57e82fc20ba42,
                typeof(global::Vercel.AutoSDKShared1be57e82fc20ba42),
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
        public bool Equals(AutoSDKShared8c0c70819b1ba4d0 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared57a368271f301217?>.Default.Equals(Shared57a368271f301217, other.Shared57a368271f301217) &&
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared1be57e82fc20ba42?>.Default.Equals(Shared1be57e82fc20ba42, other.Shared1be57e82fc20ba42)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutoSDKShared8c0c70819b1ba4d0 obj1, AutoSDKShared8c0c70819b1ba4d0 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutoSDKShared8c0c70819b1ba4d0>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutoSDKShared8c0c70819b1ba4d0 obj1, AutoSDKShared8c0c70819b1ba4d0 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutoSDKShared8c0c70819b1ba4d0 o && Equals(o);
        }
    }
}
