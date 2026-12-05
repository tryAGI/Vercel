#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AutoSDKSharedd51588eb862ffb05 : global::System.IEquatable<AutoSDKSharedd51588eb862ffb05>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedaeb603b44053f54c>? Shared6e51355d36131d71 { get; init; }
#else
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedaeb603b44053f54c>? Shared6e51355d36131d71 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared6e51355d36131d71))]
#endif
        public bool IsShared6e51355d36131d71 => Shared6e51355d36131d71 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared6e51355d36131d71(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedaeb603b44053f54c>? value)
        {
            value = Shared6e51355d36131d71;
            return IsShared6e51355d36131d71;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedaeb603b44053f54c> PickShared6e51355d36131d71() => Shared6e51355d36131d71 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared6e51355d36131d71' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared5ec4cff59c627963>? Sharedcf85d7ac5a06522d { get; init; }
#else
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared5ec4cff59c627963>? Sharedcf85d7ac5a06522d { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Sharedcf85d7ac5a06522d))]
#endif
        public bool IsSharedcf85d7ac5a06522d => Sharedcf85d7ac5a06522d != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSharedcf85d7ac5a06522d(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared5ec4cff59c627963>? value)
        {
            value = Sharedcf85d7ac5a06522d;
            return IsSharedcf85d7ac5a06522d;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared5ec4cff59c627963> PickSharedcf85d7ac5a06522d() => Sharedcf85d7ac5a06522d is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Sharedcf85d7ac5a06522d' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
        public AutoSDKSharedd51588eb862ffb05(
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedaeb603b44053f54c>? shared6e51355d36131d71,
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared5ec4cff59c627963>? sharedcf85d7ac5a06522d
            )
        {
            Shared6e51355d36131d71 = shared6e51355d36131d71;
            Sharedcf85d7ac5a06522d = sharedcf85d7ac5a06522d;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Sharedcf85d7ac5a06522d as object ??
            Shared6e51355d36131d71 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Shared6e51355d36131d71?.ToString() ??
            Sharedcf85d7ac5a06522d?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsShared6e51355d36131d71 && !IsSharedcf85d7ac5a06522d || !IsShared6e51355d36131d71 && IsSharedcf85d7ac5a06522d;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedaeb603b44053f54c>, TResult>? shared6e51355d36131d71 = null,
            global::System.Func<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared5ec4cff59c627963>, TResult>? sharedcf85d7ac5a06522d = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared6e51355d36131d71 is { } __value0 && shared6e51355d36131d71 != null)
            {
                return shared6e51355d36131d71(__value0);
            }
            else if (Sharedcf85d7ac5a06522d is { } __value1 && sharedcf85d7ac5a06522d != null)
            {
                return sharedcf85d7ac5a06522d(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedaeb603b44053f54c>>? shared6e51355d36131d71 = null,

            global::System.Action<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared5ec4cff59c627963>>? sharedcf85d7ac5a06522d = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared6e51355d36131d71 is { } __value0)
            {
                shared6e51355d36131d71?.Invoke(__value0);
            }
            else if (Sharedcf85d7ac5a06522d is { } __value1)
            {
                sharedcf85d7ac5a06522d?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedaeb603b44053f54c>>? shared6e51355d36131d71 = null,
            global::System.Action<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared5ec4cff59c627963>>? sharedcf85d7ac5a06522d = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared6e51355d36131d71 is { } __value0)
            {
                shared6e51355d36131d71?.Invoke(__value0);
            }
            else if (Sharedcf85d7ac5a06522d is { } __value1)
            {
                sharedcf85d7ac5a06522d?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Shared6e51355d36131d71,
                typeof(global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedaeb603b44053f54c>),
                Sharedcf85d7ac5a06522d,
                typeof(global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared5ec4cff59c627963>),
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
        public bool Equals(AutoSDKSharedd51588eb862ffb05 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedaeb603b44053f54c>?>.Default.Equals(Shared6e51355d36131d71, other.Shared6e51355d36131d71) &&
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared5ec4cff59c627963>?>.Default.Equals(Sharedcf85d7ac5a06522d, other.Sharedcf85d7ac5a06522d)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutoSDKSharedd51588eb862ffb05 obj1, AutoSDKSharedd51588eb862ffb05 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutoSDKSharedd51588eb862ffb05>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutoSDKSharedd51588eb862ffb05 obj1, AutoSDKSharedd51588eb862ffb05 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutoSDKSharedd51588eb862ffb05 o && Equals(o);
        }
    }
}
