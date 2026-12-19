#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AutoSDKShared429160bb71564d91 : global::System.IEquatable<AutoSDKShared429160bb71564d91>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared460dfd8e68d49a58? Shared460dfd8e68d49a58 { get; init; }
#else
        public global::Vercel.AutoSDKShared460dfd8e68d49a58? Shared460dfd8e68d49a58 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared460dfd8e68d49a58))]
#endif
        public bool IsShared460dfd8e68d49a58 => Shared460dfd8e68d49a58 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared460dfd8e68d49a58(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared460dfd8e68d49a58? value)
        {
            value = Shared460dfd8e68d49a58;
            return IsShared460dfd8e68d49a58;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared460dfd8e68d49a58 PickShared460dfd8e68d49a58() => Shared460dfd8e68d49a58 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared460dfd8e68d49a58' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared99ce5db9addb5a0b? Shared99ce5db9addb5a0b { get; init; }
#else
        public global::Vercel.AutoSDKShared99ce5db9addb5a0b? Shared99ce5db9addb5a0b { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared99ce5db9addb5a0b))]
#endif
        public bool IsShared99ce5db9addb5a0b => Shared99ce5db9addb5a0b != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared99ce5db9addb5a0b(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared99ce5db9addb5a0b? value)
        {
            value = Shared99ce5db9addb5a0b;
            return IsShared99ce5db9addb5a0b;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared99ce5db9addb5a0b PickShared99ce5db9addb5a0b() => Shared99ce5db9addb5a0b is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared99ce5db9addb5a0b' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShared429160bb71564d91(global::Vercel.AutoSDKShared460dfd8e68d49a58 value) => new AutoSDKShared429160bb71564d91((global::Vercel.AutoSDKShared460dfd8e68d49a58?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared460dfd8e68d49a58?(AutoSDKShared429160bb71564d91 @this) => @this.Shared460dfd8e68d49a58;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared429160bb71564d91(global::Vercel.AutoSDKShared460dfd8e68d49a58? value)
        {
            Shared460dfd8e68d49a58 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShared429160bb71564d91 FromShared460dfd8e68d49a58(global::Vercel.AutoSDKShared460dfd8e68d49a58? value) => new AutoSDKShared429160bb71564d91(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShared429160bb71564d91(global::Vercel.AutoSDKShared99ce5db9addb5a0b value) => new AutoSDKShared429160bb71564d91((global::Vercel.AutoSDKShared99ce5db9addb5a0b?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared99ce5db9addb5a0b?(AutoSDKShared429160bb71564d91 @this) => @this.Shared99ce5db9addb5a0b;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared429160bb71564d91(global::Vercel.AutoSDKShared99ce5db9addb5a0b? value)
        {
            Shared99ce5db9addb5a0b = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShared429160bb71564d91 FromShared99ce5db9addb5a0b(global::Vercel.AutoSDKShared99ce5db9addb5a0b? value) => new AutoSDKShared429160bb71564d91(value);

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared429160bb71564d91(
            global::Vercel.AutoSDKShared460dfd8e68d49a58? shared460dfd8e68d49a58,
            global::Vercel.AutoSDKShared99ce5db9addb5a0b? shared99ce5db9addb5a0b
            )
        {
            Shared460dfd8e68d49a58 = shared460dfd8e68d49a58;
            Shared99ce5db9addb5a0b = shared99ce5db9addb5a0b;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Shared99ce5db9addb5a0b as object ??
            Shared460dfd8e68d49a58 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Shared460dfd8e68d49a58?.ToString() ??
            Shared99ce5db9addb5a0b?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsShared460dfd8e68d49a58 && !IsShared99ce5db9addb5a0b || !IsShared460dfd8e68d49a58 && IsShared99ce5db9addb5a0b;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vercel.AutoSDKShared460dfd8e68d49a58, TResult>? shared460dfd8e68d49a58 = null,
            global::System.Func<global::Vercel.AutoSDKShared99ce5db9addb5a0b, TResult>? shared99ce5db9addb5a0b = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared460dfd8e68d49a58 is { } __value0 && shared460dfd8e68d49a58 != null)
            {
                return shared460dfd8e68d49a58(__value0);
            }
            else if (Shared99ce5db9addb5a0b is { } __value1 && shared99ce5db9addb5a0b != null)
            {
                return shared99ce5db9addb5a0b(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vercel.AutoSDKShared460dfd8e68d49a58>? shared460dfd8e68d49a58 = null,

            global::System.Action<global::Vercel.AutoSDKShared99ce5db9addb5a0b>? shared99ce5db9addb5a0b = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared460dfd8e68d49a58 is { } __value0)
            {
                shared460dfd8e68d49a58?.Invoke(__value0);
            }
            else if (Shared99ce5db9addb5a0b is { } __value1)
            {
                shared99ce5db9addb5a0b?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vercel.AutoSDKShared460dfd8e68d49a58>? shared460dfd8e68d49a58 = null,
            global::System.Action<global::Vercel.AutoSDKShared99ce5db9addb5a0b>? shared99ce5db9addb5a0b = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared460dfd8e68d49a58 is { } __value0)
            {
                shared460dfd8e68d49a58?.Invoke(__value0);
            }
            else if (Shared99ce5db9addb5a0b is { } __value1)
            {
                shared99ce5db9addb5a0b?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Shared460dfd8e68d49a58,
                typeof(global::Vercel.AutoSDKShared460dfd8e68d49a58),
                Shared99ce5db9addb5a0b,
                typeof(global::Vercel.AutoSDKShared99ce5db9addb5a0b),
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
        public bool Equals(AutoSDKShared429160bb71564d91 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared460dfd8e68d49a58?>.Default.Equals(Shared460dfd8e68d49a58, other.Shared460dfd8e68d49a58) &&
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared99ce5db9addb5a0b?>.Default.Equals(Shared99ce5db9addb5a0b, other.Shared99ce5db9addb5a0b)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutoSDKShared429160bb71564d91 obj1, AutoSDKShared429160bb71564d91 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutoSDKShared429160bb71564d91>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutoSDKShared429160bb71564d91 obj1, AutoSDKShared429160bb71564d91 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutoSDKShared429160bb71564d91 o && Equals(o);
        }
    }
}
