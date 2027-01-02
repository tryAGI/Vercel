#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AutoSDKSharedc3a2daf0d8a1d745 : global::System.IEquatable<AutoSDKSharedc3a2daf0d8a1d745>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared6b0410b84d032651? Shared6b0410b84d032651 { get; init; }
#else
        public global::Vercel.AutoSDKShared6b0410b84d032651? Shared6b0410b84d032651 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared6b0410b84d032651))]
#endif
        public bool IsShared6b0410b84d032651 => Shared6b0410b84d032651 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared6b0410b84d032651(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared6b0410b84d032651? value)
        {
            value = Shared6b0410b84d032651;
            return IsShared6b0410b84d032651;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared6b0410b84d032651 PickShared6b0410b84d032651() => Shared6b0410b84d032651 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared6b0410b84d032651' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKSharedab35da6f13b8ef8e? Sharedab35da6f13b8ef8e { get; init; }
#else
        public global::Vercel.AutoSDKSharedab35da6f13b8ef8e? Sharedab35da6f13b8ef8e { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Sharedab35da6f13b8ef8e))]
#endif
        public bool IsSharedab35da6f13b8ef8e => Sharedab35da6f13b8ef8e != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSharedab35da6f13b8ef8e(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKSharedab35da6f13b8ef8e? value)
        {
            value = Sharedab35da6f13b8ef8e;
            return IsSharedab35da6f13b8ef8e;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKSharedab35da6f13b8ef8e PickSharedab35da6f13b8ef8e() => Sharedab35da6f13b8ef8e is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Sharedab35da6f13b8ef8e' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared5032f46c529c51de? Shared5032f46c529c51de { get; init; }
#else
        public global::Vercel.AutoSDKShared5032f46c529c51de? Shared5032f46c529c51de { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared5032f46c529c51de))]
#endif
        public bool IsShared5032f46c529c51de => Shared5032f46c529c51de != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared5032f46c529c51de(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared5032f46c529c51de? value)
        {
            value = Shared5032f46c529c51de;
            return IsShared5032f46c529c51de;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared5032f46c529c51de PickShared5032f46c529c51de() => Shared5032f46c529c51de is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared5032f46c529c51de' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKSharedc3a2daf0d8a1d745(global::Vercel.AutoSDKShared6b0410b84d032651 value) => new AutoSDKSharedc3a2daf0d8a1d745((global::Vercel.AutoSDKShared6b0410b84d032651?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared6b0410b84d032651?(AutoSDKSharedc3a2daf0d8a1d745 @this) => @this.Shared6b0410b84d032651;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKSharedc3a2daf0d8a1d745(global::Vercel.AutoSDKShared6b0410b84d032651? value)
        {
            Shared6b0410b84d032651 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKSharedc3a2daf0d8a1d745 FromShared6b0410b84d032651(global::Vercel.AutoSDKShared6b0410b84d032651? value) => new AutoSDKSharedc3a2daf0d8a1d745(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKSharedc3a2daf0d8a1d745(global::Vercel.AutoSDKSharedab35da6f13b8ef8e value) => new AutoSDKSharedc3a2daf0d8a1d745((global::Vercel.AutoSDKSharedab35da6f13b8ef8e?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKSharedab35da6f13b8ef8e?(AutoSDKSharedc3a2daf0d8a1d745 @this) => @this.Sharedab35da6f13b8ef8e;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKSharedc3a2daf0d8a1d745(global::Vercel.AutoSDKSharedab35da6f13b8ef8e? value)
        {
            Sharedab35da6f13b8ef8e = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKSharedc3a2daf0d8a1d745 FromSharedab35da6f13b8ef8e(global::Vercel.AutoSDKSharedab35da6f13b8ef8e? value) => new AutoSDKSharedc3a2daf0d8a1d745(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKSharedc3a2daf0d8a1d745(global::Vercel.AutoSDKShared5032f46c529c51de value) => new AutoSDKSharedc3a2daf0d8a1d745((global::Vercel.AutoSDKShared5032f46c529c51de?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared5032f46c529c51de?(AutoSDKSharedc3a2daf0d8a1d745 @this) => @this.Shared5032f46c529c51de;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKSharedc3a2daf0d8a1d745(global::Vercel.AutoSDKShared5032f46c529c51de? value)
        {
            Shared5032f46c529c51de = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKSharedc3a2daf0d8a1d745 FromShared5032f46c529c51de(global::Vercel.AutoSDKShared5032f46c529c51de? value) => new AutoSDKSharedc3a2daf0d8a1d745(value);

        /// <summary>
        ///
        /// </summary>
        public AutoSDKSharedc3a2daf0d8a1d745(
            global::Vercel.AutoSDKShared6b0410b84d032651? shared6b0410b84d032651,
            global::Vercel.AutoSDKSharedab35da6f13b8ef8e? sharedab35da6f13b8ef8e,
            global::Vercel.AutoSDKShared5032f46c529c51de? shared5032f46c529c51de
            )
        {
            Shared6b0410b84d032651 = shared6b0410b84d032651;
            Sharedab35da6f13b8ef8e = sharedab35da6f13b8ef8e;
            Shared5032f46c529c51de = shared5032f46c529c51de;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Shared5032f46c529c51de as object ??
            Sharedab35da6f13b8ef8e as object ??
            Shared6b0410b84d032651 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Shared6b0410b84d032651?.ToString() ??
            Sharedab35da6f13b8ef8e?.ToString() ??
            Shared5032f46c529c51de?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsShared6b0410b84d032651 && !IsSharedab35da6f13b8ef8e && !IsShared5032f46c529c51de || !IsShared6b0410b84d032651 && IsSharedab35da6f13b8ef8e && !IsShared5032f46c529c51de || !IsShared6b0410b84d032651 && !IsSharedab35da6f13b8ef8e && IsShared5032f46c529c51de;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vercel.AutoSDKShared6b0410b84d032651, TResult>? shared6b0410b84d032651 = null,
            global::System.Func<global::Vercel.AutoSDKSharedab35da6f13b8ef8e, TResult>? sharedab35da6f13b8ef8e = null,
            global::System.Func<global::Vercel.AutoSDKShared5032f46c529c51de, TResult>? shared5032f46c529c51de = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared6b0410b84d032651 is { } __value0 && shared6b0410b84d032651 != null)
            {
                return shared6b0410b84d032651(__value0);
            }
            else if (Sharedab35da6f13b8ef8e is { } __value1 && sharedab35da6f13b8ef8e != null)
            {
                return sharedab35da6f13b8ef8e(__value1);
            }
            else if (Shared5032f46c529c51de is { } __value2 && shared5032f46c529c51de != null)
            {
                return shared5032f46c529c51de(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vercel.AutoSDKShared6b0410b84d032651>? shared6b0410b84d032651 = null,

            global::System.Action<global::Vercel.AutoSDKSharedab35da6f13b8ef8e>? sharedab35da6f13b8ef8e = null,

            global::System.Action<global::Vercel.AutoSDKShared5032f46c529c51de>? shared5032f46c529c51de = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared6b0410b84d032651 is { } __value0)
            {
                shared6b0410b84d032651?.Invoke(__value0);
            }
            else if (Sharedab35da6f13b8ef8e is { } __value1)
            {
                sharedab35da6f13b8ef8e?.Invoke(__value1);
            }
            else if (Shared5032f46c529c51de is { } __value2)
            {
                shared5032f46c529c51de?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vercel.AutoSDKShared6b0410b84d032651>? shared6b0410b84d032651 = null,
            global::System.Action<global::Vercel.AutoSDKSharedab35da6f13b8ef8e>? sharedab35da6f13b8ef8e = null,
            global::System.Action<global::Vercel.AutoSDKShared5032f46c529c51de>? shared5032f46c529c51de = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared6b0410b84d032651 is { } __value0)
            {
                shared6b0410b84d032651?.Invoke(__value0);
            }
            else if (Sharedab35da6f13b8ef8e is { } __value1)
            {
                sharedab35da6f13b8ef8e?.Invoke(__value1);
            }
            else if (Shared5032f46c529c51de is { } __value2)
            {
                shared5032f46c529c51de?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Shared6b0410b84d032651,
                typeof(global::Vercel.AutoSDKShared6b0410b84d032651),
                Sharedab35da6f13b8ef8e,
                typeof(global::Vercel.AutoSDKSharedab35da6f13b8ef8e),
                Shared5032f46c529c51de,
                typeof(global::Vercel.AutoSDKShared5032f46c529c51de),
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
        public bool Equals(AutoSDKSharedc3a2daf0d8a1d745 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared6b0410b84d032651?>.Default.Equals(Shared6b0410b84d032651, other.Shared6b0410b84d032651) &&
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKSharedab35da6f13b8ef8e?>.Default.Equals(Sharedab35da6f13b8ef8e, other.Sharedab35da6f13b8ef8e) &&
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared5032f46c529c51de?>.Default.Equals(Shared5032f46c529c51de, other.Shared5032f46c529c51de)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutoSDKSharedc3a2daf0d8a1d745 obj1, AutoSDKSharedc3a2daf0d8a1d745 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutoSDKSharedc3a2daf0d8a1d745>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutoSDKSharedc3a2daf0d8a1d745 obj1, AutoSDKSharedc3a2daf0d8a1d745 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutoSDKSharedc3a2daf0d8a1d745 o && Equals(o);
        }
    }
}
