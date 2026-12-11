#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AutoSDKSharedb289ce28323d8ec7 : global::System.IEquatable<AutoSDKSharedb289ce28323d8ec7>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared57a368271f301217>? Shared5f2accce53063bb8 { get; init; }
#else
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared57a368271f301217>? Shared5f2accce53063bb8 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared5f2accce53063bb8))]
#endif
        public bool IsShared5f2accce53063bb8 => Shared5f2accce53063bb8 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared5f2accce53063bb8(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared57a368271f301217>? value)
        {
            value = Shared5f2accce53063bb8;
            return IsShared5f2accce53063bb8;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared57a368271f301217> PickShared5f2accce53063bb8() => Shared5f2accce53063bb8 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared5f2accce53063bb8' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared1be57e82fc20ba42>? Shareda09948026f5db814 { get; init; }
#else
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared1be57e82fc20ba42>? Shareda09948026f5db814 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shareda09948026f5db814))]
#endif
        public bool IsShareda09948026f5db814 => Shareda09948026f5db814 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShareda09948026f5db814(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared1be57e82fc20ba42>? value)
        {
            value = Shareda09948026f5db814;
            return IsShareda09948026f5db814;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared1be57e82fc20ba42> PickShareda09948026f5db814() => Shareda09948026f5db814 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shareda09948026f5db814' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
        public AutoSDKSharedb289ce28323d8ec7(
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared57a368271f301217>? shared5f2accce53063bb8,
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared1be57e82fc20ba42>? shareda09948026f5db814
            )
        {
            Shared5f2accce53063bb8 = shared5f2accce53063bb8;
            Shareda09948026f5db814 = shareda09948026f5db814;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Shareda09948026f5db814 as object ??
            Shared5f2accce53063bb8 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Shared5f2accce53063bb8?.ToString() ??
            Shareda09948026f5db814?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsShared5f2accce53063bb8 && !IsShareda09948026f5db814 || !IsShared5f2accce53063bb8 && IsShareda09948026f5db814;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared57a368271f301217>, TResult>? shared5f2accce53063bb8 = null,
            global::System.Func<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared1be57e82fc20ba42>, TResult>? shareda09948026f5db814 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared5f2accce53063bb8 is { } __value0 && shared5f2accce53063bb8 != null)
            {
                return shared5f2accce53063bb8(__value0);
            }
            else if (Shareda09948026f5db814 is { } __value1 && shareda09948026f5db814 != null)
            {
                return shareda09948026f5db814(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared57a368271f301217>>? shared5f2accce53063bb8 = null,

            global::System.Action<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared1be57e82fc20ba42>>? shareda09948026f5db814 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared5f2accce53063bb8 is { } __value0)
            {
                shared5f2accce53063bb8?.Invoke(__value0);
            }
            else if (Shareda09948026f5db814 is { } __value1)
            {
                shareda09948026f5db814?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared57a368271f301217>>? shared5f2accce53063bb8 = null,
            global::System.Action<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared1be57e82fc20ba42>>? shareda09948026f5db814 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared5f2accce53063bb8 is { } __value0)
            {
                shared5f2accce53063bb8?.Invoke(__value0);
            }
            else if (Shareda09948026f5db814 is { } __value1)
            {
                shareda09948026f5db814?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Shared5f2accce53063bb8,
                typeof(global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared57a368271f301217>),
                Shareda09948026f5db814,
                typeof(global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared1be57e82fc20ba42>),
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
        public bool Equals(AutoSDKSharedb289ce28323d8ec7 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared57a368271f301217>?>.Default.Equals(Shared5f2accce53063bb8, other.Shared5f2accce53063bb8) &&
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared1be57e82fc20ba42>?>.Default.Equals(Shareda09948026f5db814, other.Shareda09948026f5db814)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutoSDKSharedb289ce28323d8ec7 obj1, AutoSDKSharedb289ce28323d8ec7 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutoSDKSharedb289ce28323d8ec7>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutoSDKSharedb289ce28323d8ec7 obj1, AutoSDKSharedb289ce28323d8ec7 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutoSDKSharedb289ce28323d8ec7 o && Equals(o);
        }
    }
}
