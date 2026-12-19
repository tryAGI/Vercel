#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AutoSDKShared2c08ecd56617c020 : global::System.IEquatable<AutoSDKShared2c08ecd56617c020>
    {
        /// <summary>
        /// Network access policy for the sandbox.<br/>
        ///     Controls which external hosts the sandbox can communicate with.<br/>
        ///     Use "allow-all" mode to allow all traffic, "deny-all" to block all traffic or "custom" to provide specific rules.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared6b66ae39fff6a187? Shared6b66ae39fff6a187 { get; init; }
#else
        public global::Vercel.AutoSDKShared6b66ae39fff6a187? Shared6b66ae39fff6a187 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared6b66ae39fff6a187))]
#endif
        public bool IsShared6b66ae39fff6a187 => Shared6b66ae39fff6a187 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared6b66ae39fff6a187(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared6b66ae39fff6a187? value)
        {
            value = Shared6b66ae39fff6a187;
            return IsShared6b66ae39fff6a187;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared6b66ae39fff6a187 PickShared6b66ae39fff6a187() => Shared6b66ae39fff6a187 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared6b66ae39fff6a187' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared650e942fd9ba5744? Shared650e942fd9ba5744 { get; init; }
#else
        public global::Vercel.AutoSDKShared650e942fd9ba5744? Shared650e942fd9ba5744 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared650e942fd9ba5744))]
#endif
        public bool IsShared650e942fd9ba5744 => Shared650e942fd9ba5744 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared650e942fd9ba5744(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared650e942fd9ba5744? value)
        {
            value = Shared650e942fd9ba5744;
            return IsShared650e942fd9ba5744;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared650e942fd9ba5744 PickShared650e942fd9ba5744() => Shared650e942fd9ba5744 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared650e942fd9ba5744' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShared2c08ecd56617c020(global::Vercel.AutoSDKShared6b66ae39fff6a187 value) => new AutoSDKShared2c08ecd56617c020((global::Vercel.AutoSDKShared6b66ae39fff6a187?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared6b66ae39fff6a187?(AutoSDKShared2c08ecd56617c020 @this) => @this.Shared6b66ae39fff6a187;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared2c08ecd56617c020(global::Vercel.AutoSDKShared6b66ae39fff6a187? value)
        {
            Shared6b66ae39fff6a187 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShared2c08ecd56617c020 FromShared6b66ae39fff6a187(global::Vercel.AutoSDKShared6b66ae39fff6a187? value) => new AutoSDKShared2c08ecd56617c020(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShared2c08ecd56617c020(global::Vercel.AutoSDKShared650e942fd9ba5744 value) => new AutoSDKShared2c08ecd56617c020((global::Vercel.AutoSDKShared650e942fd9ba5744?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared650e942fd9ba5744?(AutoSDKShared2c08ecd56617c020 @this) => @this.Shared650e942fd9ba5744;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared2c08ecd56617c020(global::Vercel.AutoSDKShared650e942fd9ba5744? value)
        {
            Shared650e942fd9ba5744 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShared2c08ecd56617c020 FromShared650e942fd9ba5744(global::Vercel.AutoSDKShared650e942fd9ba5744? value) => new AutoSDKShared2c08ecd56617c020(value);

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared2c08ecd56617c020(
            global::Vercel.AutoSDKShared6b66ae39fff6a187? shared6b66ae39fff6a187,
            global::Vercel.AutoSDKShared650e942fd9ba5744? shared650e942fd9ba5744
            )
        {
            Shared6b66ae39fff6a187 = shared6b66ae39fff6a187;
            Shared650e942fd9ba5744 = shared650e942fd9ba5744;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Shared650e942fd9ba5744 as object ??
            Shared6b66ae39fff6a187 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Shared6b66ae39fff6a187?.ToString() ??
            Shared650e942fd9ba5744?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsShared6b66ae39fff6a187 && !IsShared650e942fd9ba5744 || !IsShared6b66ae39fff6a187 && IsShared650e942fd9ba5744;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vercel.AutoSDKShared6b66ae39fff6a187, TResult>? shared6b66ae39fff6a187 = null,
            global::System.Func<global::Vercel.AutoSDKShared650e942fd9ba5744, TResult>? shared650e942fd9ba5744 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared6b66ae39fff6a187 is { } __value0 && shared6b66ae39fff6a187 != null)
            {
                return shared6b66ae39fff6a187(__value0);
            }
            else if (Shared650e942fd9ba5744 is { } __value1 && shared650e942fd9ba5744 != null)
            {
                return shared650e942fd9ba5744(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vercel.AutoSDKShared6b66ae39fff6a187>? shared6b66ae39fff6a187 = null,

            global::System.Action<global::Vercel.AutoSDKShared650e942fd9ba5744>? shared650e942fd9ba5744 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared6b66ae39fff6a187 is { } __value0)
            {
                shared6b66ae39fff6a187?.Invoke(__value0);
            }
            else if (Shared650e942fd9ba5744 is { } __value1)
            {
                shared650e942fd9ba5744?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vercel.AutoSDKShared6b66ae39fff6a187>? shared6b66ae39fff6a187 = null,
            global::System.Action<global::Vercel.AutoSDKShared650e942fd9ba5744>? shared650e942fd9ba5744 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared6b66ae39fff6a187 is { } __value0)
            {
                shared6b66ae39fff6a187?.Invoke(__value0);
            }
            else if (Shared650e942fd9ba5744 is { } __value1)
            {
                shared650e942fd9ba5744?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Shared6b66ae39fff6a187,
                typeof(global::Vercel.AutoSDKShared6b66ae39fff6a187),
                Shared650e942fd9ba5744,
                typeof(global::Vercel.AutoSDKShared650e942fd9ba5744),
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
        public bool Equals(AutoSDKShared2c08ecd56617c020 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared6b66ae39fff6a187?>.Default.Equals(Shared6b66ae39fff6a187, other.Shared6b66ae39fff6a187) &&
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared650e942fd9ba5744?>.Default.Equals(Shared650e942fd9ba5744, other.Shared650e942fd9ba5744)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutoSDKShared2c08ecd56617c020 obj1, AutoSDKShared2c08ecd56617c020 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutoSDKShared2c08ecd56617c020>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutoSDKShared2c08ecd56617c020 obj1, AutoSDKShared2c08ecd56617c020 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutoSDKShared2c08ecd56617c020 o && Equals(o);
        }
    }
}
