#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AutoSDKSharedc69f968a8731aab2 : global::System.IEquatable<AutoSDKSharedc69f968a8731aab2>
    {
        /// <summary>
        /// Services detected during build from vercel.json experimentalServices or auto-detected from project structure. Used to inject service URLs as environment variables at runtime.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKSharedcd253ea16218d670? Sharedcd253ea16218d670 { get; init; }
#else
        public global::Vercel.AutoSDKSharedcd253ea16218d670? Sharedcd253ea16218d670 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Sharedcd253ea16218d670))]
#endif
        public bool IsSharedcd253ea16218d670 => Sharedcd253ea16218d670 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSharedcd253ea16218d670(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKSharedcd253ea16218d670? value)
        {
            value = Sharedcd253ea16218d670;
            return IsSharedcd253ea16218d670;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKSharedcd253ea16218d670 PickSharedcd253ea16218d670() => Sharedcd253ea16218d670 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Sharedcd253ea16218d670' but the value was {ToString()}.");

        /// <summary>
        /// Services detected during build from vercel.json experimentalServices or auto-detected from project structure. Used to inject service URLs as environment variables at runtime.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKSharede7d33d701f02471f? Sharede7d33d701f02471f { get; init; }
#else
        public global::Vercel.AutoSDKSharede7d33d701f02471f? Sharede7d33d701f02471f { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Sharede7d33d701f02471f))]
#endif
        public bool IsSharede7d33d701f02471f => Sharede7d33d701f02471f != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSharede7d33d701f02471f(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKSharede7d33d701f02471f? value)
        {
            value = Sharede7d33d701f02471f;
            return IsSharede7d33d701f02471f;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKSharede7d33d701f02471f PickSharede7d33d701f02471f() => Sharede7d33d701f02471f is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Sharede7d33d701f02471f' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKSharedc69f968a8731aab2(global::Vercel.AutoSDKSharedcd253ea16218d670 value) => new AutoSDKSharedc69f968a8731aab2((global::Vercel.AutoSDKSharedcd253ea16218d670?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKSharedcd253ea16218d670?(AutoSDKSharedc69f968a8731aab2 @this) => @this.Sharedcd253ea16218d670;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKSharedc69f968a8731aab2(global::Vercel.AutoSDKSharedcd253ea16218d670? value)
        {
            Sharedcd253ea16218d670 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKSharedc69f968a8731aab2 FromSharedcd253ea16218d670(global::Vercel.AutoSDKSharedcd253ea16218d670? value) => new AutoSDKSharedc69f968a8731aab2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKSharedc69f968a8731aab2(global::Vercel.AutoSDKSharede7d33d701f02471f value) => new AutoSDKSharedc69f968a8731aab2((global::Vercel.AutoSDKSharede7d33d701f02471f?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKSharede7d33d701f02471f?(AutoSDKSharedc69f968a8731aab2 @this) => @this.Sharede7d33d701f02471f;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKSharedc69f968a8731aab2(global::Vercel.AutoSDKSharede7d33d701f02471f? value)
        {
            Sharede7d33d701f02471f = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKSharedc69f968a8731aab2 FromSharede7d33d701f02471f(global::Vercel.AutoSDKSharede7d33d701f02471f? value) => new AutoSDKSharedc69f968a8731aab2(value);

        /// <summary>
        ///
        /// </summary>
        public AutoSDKSharedc69f968a8731aab2(
            global::Vercel.AutoSDKSharedcd253ea16218d670? sharedcd253ea16218d670,
            global::Vercel.AutoSDKSharede7d33d701f02471f? sharede7d33d701f02471f
            )
        {
            Sharedcd253ea16218d670 = sharedcd253ea16218d670;
            Sharede7d33d701f02471f = sharede7d33d701f02471f;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Sharede7d33d701f02471f as object ??
            Sharedcd253ea16218d670 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Sharedcd253ea16218d670?.ToString() ??
            Sharede7d33d701f02471f?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSharedcd253ea16218d670 && !IsSharede7d33d701f02471f || !IsSharedcd253ea16218d670 && IsSharede7d33d701f02471f;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vercel.AutoSDKSharedcd253ea16218d670, TResult>? sharedcd253ea16218d670 = null,
            global::System.Func<global::Vercel.AutoSDKSharede7d33d701f02471f, TResult>? sharede7d33d701f02471f = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sharedcd253ea16218d670 is { } __value0 && sharedcd253ea16218d670 != null)
            {
                return sharedcd253ea16218d670(__value0);
            }
            else if (Sharede7d33d701f02471f is { } __value1 && sharede7d33d701f02471f != null)
            {
                return sharede7d33d701f02471f(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vercel.AutoSDKSharedcd253ea16218d670>? sharedcd253ea16218d670 = null,

            global::System.Action<global::Vercel.AutoSDKSharede7d33d701f02471f>? sharede7d33d701f02471f = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sharedcd253ea16218d670 is { } __value0)
            {
                sharedcd253ea16218d670?.Invoke(__value0);
            }
            else if (Sharede7d33d701f02471f is { } __value1)
            {
                sharede7d33d701f02471f?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vercel.AutoSDKSharedcd253ea16218d670>? sharedcd253ea16218d670 = null,
            global::System.Action<global::Vercel.AutoSDKSharede7d33d701f02471f>? sharede7d33d701f02471f = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sharedcd253ea16218d670 is { } __value0)
            {
                sharedcd253ea16218d670?.Invoke(__value0);
            }
            else if (Sharede7d33d701f02471f is { } __value1)
            {
                sharede7d33d701f02471f?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Sharedcd253ea16218d670,
                typeof(global::Vercel.AutoSDKSharedcd253ea16218d670),
                Sharede7d33d701f02471f,
                typeof(global::Vercel.AutoSDKSharede7d33d701f02471f),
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
        public bool Equals(AutoSDKSharedc69f968a8731aab2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKSharedcd253ea16218d670?>.Default.Equals(Sharedcd253ea16218d670, other.Sharedcd253ea16218d670) &&
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKSharede7d33d701f02471f?>.Default.Equals(Sharede7d33d701f02471f, other.Sharede7d33d701f02471f)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutoSDKSharedc69f968a8731aab2 obj1, AutoSDKSharedc69f968a8731aab2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutoSDKSharedc69f968a8731aab2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutoSDKSharedc69f968a8731aab2 obj1, AutoSDKSharedc69f968a8731aab2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutoSDKSharedc69f968a8731aab2 o && Equals(o);
        }
    }
}
