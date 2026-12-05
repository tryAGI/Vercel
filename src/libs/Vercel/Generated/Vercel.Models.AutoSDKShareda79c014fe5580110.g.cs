#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AutoSDKShareda79c014fe5580110 : global::System.IEquatable<AutoSDKShareda79c014fe5580110>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKSharedaeb603b44053f54c? Sharedaeb603b44053f54c { get; init; }
#else
        public global::Vercel.AutoSDKSharedaeb603b44053f54c? Sharedaeb603b44053f54c { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Sharedaeb603b44053f54c))]
#endif
        public bool IsSharedaeb603b44053f54c => Sharedaeb603b44053f54c != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSharedaeb603b44053f54c(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKSharedaeb603b44053f54c? value)
        {
            value = Sharedaeb603b44053f54c;
            return IsSharedaeb603b44053f54c;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKSharedaeb603b44053f54c PickSharedaeb603b44053f54c() => Sharedaeb603b44053f54c is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Sharedaeb603b44053f54c' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared5ec4cff59c627963? Shared5ec4cff59c627963 { get; init; }
#else
        public global::Vercel.AutoSDKShared5ec4cff59c627963? Shared5ec4cff59c627963 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared5ec4cff59c627963))]
#endif
        public bool IsShared5ec4cff59c627963 => Shared5ec4cff59c627963 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared5ec4cff59c627963(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared5ec4cff59c627963? value)
        {
            value = Shared5ec4cff59c627963;
            return IsShared5ec4cff59c627963;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared5ec4cff59c627963 PickShared5ec4cff59c627963() => Shared5ec4cff59c627963 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared5ec4cff59c627963' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShareda79c014fe5580110(global::Vercel.AutoSDKSharedaeb603b44053f54c value) => new AutoSDKShareda79c014fe5580110((global::Vercel.AutoSDKSharedaeb603b44053f54c?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKSharedaeb603b44053f54c?(AutoSDKShareda79c014fe5580110 @this) => @this.Sharedaeb603b44053f54c;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShareda79c014fe5580110(global::Vercel.AutoSDKSharedaeb603b44053f54c? value)
        {
            Sharedaeb603b44053f54c = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShareda79c014fe5580110 FromSharedaeb603b44053f54c(global::Vercel.AutoSDKSharedaeb603b44053f54c? value) => new AutoSDKShareda79c014fe5580110(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShareda79c014fe5580110(global::Vercel.AutoSDKShared5ec4cff59c627963 value) => new AutoSDKShareda79c014fe5580110((global::Vercel.AutoSDKShared5ec4cff59c627963?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared5ec4cff59c627963?(AutoSDKShareda79c014fe5580110 @this) => @this.Shared5ec4cff59c627963;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShareda79c014fe5580110(global::Vercel.AutoSDKShared5ec4cff59c627963? value)
        {
            Shared5ec4cff59c627963 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShareda79c014fe5580110 FromShared5ec4cff59c627963(global::Vercel.AutoSDKShared5ec4cff59c627963? value) => new AutoSDKShareda79c014fe5580110(value);

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShareda79c014fe5580110(
            global::Vercel.AutoSDKSharedaeb603b44053f54c? sharedaeb603b44053f54c,
            global::Vercel.AutoSDKShared5ec4cff59c627963? shared5ec4cff59c627963
            )
        {
            Sharedaeb603b44053f54c = sharedaeb603b44053f54c;
            Shared5ec4cff59c627963 = shared5ec4cff59c627963;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Shared5ec4cff59c627963 as object ??
            Sharedaeb603b44053f54c as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Sharedaeb603b44053f54c?.ToString() ??
            Shared5ec4cff59c627963?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSharedaeb603b44053f54c && !IsShared5ec4cff59c627963 || !IsSharedaeb603b44053f54c && IsShared5ec4cff59c627963;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vercel.AutoSDKSharedaeb603b44053f54c, TResult>? sharedaeb603b44053f54c = null,
            global::System.Func<global::Vercel.AutoSDKShared5ec4cff59c627963, TResult>? shared5ec4cff59c627963 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sharedaeb603b44053f54c is { } __value0 && sharedaeb603b44053f54c != null)
            {
                return sharedaeb603b44053f54c(__value0);
            }
            else if (Shared5ec4cff59c627963 is { } __value1 && shared5ec4cff59c627963 != null)
            {
                return shared5ec4cff59c627963(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vercel.AutoSDKSharedaeb603b44053f54c>? sharedaeb603b44053f54c = null,

            global::System.Action<global::Vercel.AutoSDKShared5ec4cff59c627963>? shared5ec4cff59c627963 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sharedaeb603b44053f54c is { } __value0)
            {
                sharedaeb603b44053f54c?.Invoke(__value0);
            }
            else if (Shared5ec4cff59c627963 is { } __value1)
            {
                shared5ec4cff59c627963?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vercel.AutoSDKSharedaeb603b44053f54c>? sharedaeb603b44053f54c = null,
            global::System.Action<global::Vercel.AutoSDKShared5ec4cff59c627963>? shared5ec4cff59c627963 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sharedaeb603b44053f54c is { } __value0)
            {
                sharedaeb603b44053f54c?.Invoke(__value0);
            }
            else if (Shared5ec4cff59c627963 is { } __value1)
            {
                shared5ec4cff59c627963?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Sharedaeb603b44053f54c,
                typeof(global::Vercel.AutoSDKSharedaeb603b44053f54c),
                Shared5ec4cff59c627963,
                typeof(global::Vercel.AutoSDKShared5ec4cff59c627963),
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
        public bool Equals(AutoSDKShareda79c014fe5580110 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKSharedaeb603b44053f54c?>.Default.Equals(Sharedaeb603b44053f54c, other.Sharedaeb603b44053f54c) &&
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared5ec4cff59c627963?>.Default.Equals(Shared5ec4cff59c627963, other.Shared5ec4cff59c627963)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutoSDKShareda79c014fe5580110 obj1, AutoSDKShareda79c014fe5580110 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutoSDKShareda79c014fe5580110>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutoSDKShareda79c014fe5580110 obj1, AutoSDKShareda79c014fe5580110 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutoSDKShareda79c014fe5580110 o && Equals(o);
        }
    }
}
