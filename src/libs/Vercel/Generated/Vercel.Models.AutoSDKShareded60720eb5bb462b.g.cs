#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AutoSDKShareded60720eb5bb462b : global::System.IEquatable<AutoSDKShareded60720eb5bb462b>
    {
        /// <summary>
        /// Services detected during build from vercel.json experimentalServices or auto-detected from project structure. Used to inject service URLs as environment variables at runtime.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared7ea5917ad1f09105? Shared7ea5917ad1f09105 { get; init; }
#else
        public global::Vercel.AutoSDKShared7ea5917ad1f09105? Shared7ea5917ad1f09105 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared7ea5917ad1f09105))]
#endif
        public bool IsShared7ea5917ad1f09105 => Shared7ea5917ad1f09105 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared7ea5917ad1f09105(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared7ea5917ad1f09105? value)
        {
            value = Shared7ea5917ad1f09105;
            return IsShared7ea5917ad1f09105;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared7ea5917ad1f09105 PickShared7ea5917ad1f09105() => Shared7ea5917ad1f09105 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared7ea5917ad1f09105' but the value was {ToString()}.");

        /// <summary>
        /// Services detected during build from vercel.json experimentalServices or auto-detected from project structure. Used to inject service URLs as environment variables at runtime.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared54ca3eda09dbb5e1? Shared54ca3eda09dbb5e1 { get; init; }
#else
        public global::Vercel.AutoSDKShared54ca3eda09dbb5e1? Shared54ca3eda09dbb5e1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared54ca3eda09dbb5e1))]
#endif
        public bool IsShared54ca3eda09dbb5e1 => Shared54ca3eda09dbb5e1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared54ca3eda09dbb5e1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared54ca3eda09dbb5e1? value)
        {
            value = Shared54ca3eda09dbb5e1;
            return IsShared54ca3eda09dbb5e1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared54ca3eda09dbb5e1 PickShared54ca3eda09dbb5e1() => Shared54ca3eda09dbb5e1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared54ca3eda09dbb5e1' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShareded60720eb5bb462b(global::Vercel.AutoSDKShared7ea5917ad1f09105 value) => new AutoSDKShareded60720eb5bb462b((global::Vercel.AutoSDKShared7ea5917ad1f09105?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared7ea5917ad1f09105?(AutoSDKShareded60720eb5bb462b @this) => @this.Shared7ea5917ad1f09105;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShareded60720eb5bb462b(global::Vercel.AutoSDKShared7ea5917ad1f09105? value)
        {
            Shared7ea5917ad1f09105 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShareded60720eb5bb462b FromShared7ea5917ad1f09105(global::Vercel.AutoSDKShared7ea5917ad1f09105? value) => new AutoSDKShareded60720eb5bb462b(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShareded60720eb5bb462b(global::Vercel.AutoSDKShared54ca3eda09dbb5e1 value) => new AutoSDKShareded60720eb5bb462b((global::Vercel.AutoSDKShared54ca3eda09dbb5e1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared54ca3eda09dbb5e1?(AutoSDKShareded60720eb5bb462b @this) => @this.Shared54ca3eda09dbb5e1;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShareded60720eb5bb462b(global::Vercel.AutoSDKShared54ca3eda09dbb5e1? value)
        {
            Shared54ca3eda09dbb5e1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShareded60720eb5bb462b FromShared54ca3eda09dbb5e1(global::Vercel.AutoSDKShared54ca3eda09dbb5e1? value) => new AutoSDKShareded60720eb5bb462b(value);

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShareded60720eb5bb462b(
            global::Vercel.AutoSDKShared7ea5917ad1f09105? shared7ea5917ad1f09105,
            global::Vercel.AutoSDKShared54ca3eda09dbb5e1? shared54ca3eda09dbb5e1
            )
        {
            Shared7ea5917ad1f09105 = shared7ea5917ad1f09105;
            Shared54ca3eda09dbb5e1 = shared54ca3eda09dbb5e1;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Shared54ca3eda09dbb5e1 as object ??
            Shared7ea5917ad1f09105 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Shared7ea5917ad1f09105?.ToString() ??
            Shared54ca3eda09dbb5e1?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsShared7ea5917ad1f09105 && !IsShared54ca3eda09dbb5e1 || !IsShared7ea5917ad1f09105 && IsShared54ca3eda09dbb5e1;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vercel.AutoSDKShared7ea5917ad1f09105, TResult>? shared7ea5917ad1f09105 = null,
            global::System.Func<global::Vercel.AutoSDKShared54ca3eda09dbb5e1, TResult>? shared54ca3eda09dbb5e1 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared7ea5917ad1f09105 is { } __value0 && shared7ea5917ad1f09105 != null)
            {
                return shared7ea5917ad1f09105(__value0);
            }
            else if (Shared54ca3eda09dbb5e1 is { } __value1 && shared54ca3eda09dbb5e1 != null)
            {
                return shared54ca3eda09dbb5e1(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vercel.AutoSDKShared7ea5917ad1f09105>? shared7ea5917ad1f09105 = null,

            global::System.Action<global::Vercel.AutoSDKShared54ca3eda09dbb5e1>? shared54ca3eda09dbb5e1 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared7ea5917ad1f09105 is { } __value0)
            {
                shared7ea5917ad1f09105?.Invoke(__value0);
            }
            else if (Shared54ca3eda09dbb5e1 is { } __value1)
            {
                shared54ca3eda09dbb5e1?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vercel.AutoSDKShared7ea5917ad1f09105>? shared7ea5917ad1f09105 = null,
            global::System.Action<global::Vercel.AutoSDKShared54ca3eda09dbb5e1>? shared54ca3eda09dbb5e1 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared7ea5917ad1f09105 is { } __value0)
            {
                shared7ea5917ad1f09105?.Invoke(__value0);
            }
            else if (Shared54ca3eda09dbb5e1 is { } __value1)
            {
                shared54ca3eda09dbb5e1?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Shared7ea5917ad1f09105,
                typeof(global::Vercel.AutoSDKShared7ea5917ad1f09105),
                Shared54ca3eda09dbb5e1,
                typeof(global::Vercel.AutoSDKShared54ca3eda09dbb5e1),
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
        public bool Equals(AutoSDKShareded60720eb5bb462b other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared7ea5917ad1f09105?>.Default.Equals(Shared7ea5917ad1f09105, other.Shared7ea5917ad1f09105) &&
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared54ca3eda09dbb5e1?>.Default.Equals(Shared54ca3eda09dbb5e1, other.Shared54ca3eda09dbb5e1)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutoSDKShareded60720eb5bb462b obj1, AutoSDKShareded60720eb5bb462b obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutoSDKShareded60720eb5bb462b>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutoSDKShareded60720eb5bb462b obj1, AutoSDKShareded60720eb5bb462b obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutoSDKShareded60720eb5bb462b o && Equals(o);
        }
    }
}
