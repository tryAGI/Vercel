#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AutoSDKSharedd58984d66bace3bd : global::System.IEquatable<AutoSDKSharedd58984d66bace3bd>
    {
        /// <summary>
        /// Services detected during build from vercel.json experimentalServices or auto-detected from project structure. Used to inject service URLs as environment variables at runtime.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared99ace36c02877517? Shared99ace36c02877517 { get; init; }
#else
        public global::Vercel.AutoSDKShared99ace36c02877517? Shared99ace36c02877517 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared99ace36c02877517))]
#endif
        public bool IsShared99ace36c02877517 => Shared99ace36c02877517 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared99ace36c02877517(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared99ace36c02877517? value)
        {
            value = Shared99ace36c02877517;
            return IsShared99ace36c02877517;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared99ace36c02877517 PickShared99ace36c02877517() => Shared99ace36c02877517 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared99ace36c02877517' but the value was {ToString()}.");

        /// <summary>
        /// Services detected during build from vercel.json experimentalServices or auto-detected from project structure. Used to inject service URLs as environment variables at runtime.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShared84331d48cfa725c5? Shared84331d48cfa725c5 { get; init; }
#else
        public global::Vercel.AutoSDKShared84331d48cfa725c5? Shared84331d48cfa725c5 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shared84331d48cfa725c5))]
#endif
        public bool IsShared84331d48cfa725c5 => Shared84331d48cfa725c5 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShared84331d48cfa725c5(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShared84331d48cfa725c5? value)
        {
            value = Shared84331d48cfa725c5;
            return IsShared84331d48cfa725c5;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShared84331d48cfa725c5 PickShared84331d48cfa725c5() => Shared84331d48cfa725c5 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shared84331d48cfa725c5' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKSharedd58984d66bace3bd(global::Vercel.AutoSDKShared99ace36c02877517 value) => new AutoSDKSharedd58984d66bace3bd((global::Vercel.AutoSDKShared99ace36c02877517?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared99ace36c02877517?(AutoSDKSharedd58984d66bace3bd @this) => @this.Shared99ace36c02877517;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKSharedd58984d66bace3bd(global::Vercel.AutoSDKShared99ace36c02877517? value)
        {
            Shared99ace36c02877517 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKSharedd58984d66bace3bd FromShared99ace36c02877517(global::Vercel.AutoSDKShared99ace36c02877517? value) => new AutoSDKSharedd58984d66bace3bd(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKSharedd58984d66bace3bd(global::Vercel.AutoSDKShared84331d48cfa725c5 value) => new AutoSDKSharedd58984d66bace3bd((global::Vercel.AutoSDKShared84331d48cfa725c5?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShared84331d48cfa725c5?(AutoSDKSharedd58984d66bace3bd @this) => @this.Shared84331d48cfa725c5;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKSharedd58984d66bace3bd(global::Vercel.AutoSDKShared84331d48cfa725c5? value)
        {
            Shared84331d48cfa725c5 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKSharedd58984d66bace3bd FromShared84331d48cfa725c5(global::Vercel.AutoSDKShared84331d48cfa725c5? value) => new AutoSDKSharedd58984d66bace3bd(value);

        /// <summary>
        ///
        /// </summary>
        public AutoSDKSharedd58984d66bace3bd(
            global::Vercel.AutoSDKShared99ace36c02877517? shared99ace36c02877517,
            global::Vercel.AutoSDKShared84331d48cfa725c5? shared84331d48cfa725c5
            )
        {
            Shared99ace36c02877517 = shared99ace36c02877517;
            Shared84331d48cfa725c5 = shared84331d48cfa725c5;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Shared84331d48cfa725c5 as object ??
            Shared99ace36c02877517 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Shared99ace36c02877517?.ToString() ??
            Shared84331d48cfa725c5?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsShared99ace36c02877517 && !IsShared84331d48cfa725c5 || !IsShared99ace36c02877517 && IsShared84331d48cfa725c5;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vercel.AutoSDKShared99ace36c02877517, TResult>? shared99ace36c02877517 = null,
            global::System.Func<global::Vercel.AutoSDKShared84331d48cfa725c5, TResult>? shared84331d48cfa725c5 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared99ace36c02877517 is { } __value0 && shared99ace36c02877517 != null)
            {
                return shared99ace36c02877517(__value0);
            }
            else if (Shared84331d48cfa725c5 is { } __value1 && shared84331d48cfa725c5 != null)
            {
                return shared84331d48cfa725c5(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vercel.AutoSDKShared99ace36c02877517>? shared99ace36c02877517 = null,

            global::System.Action<global::Vercel.AutoSDKShared84331d48cfa725c5>? shared84331d48cfa725c5 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared99ace36c02877517 is { } __value0)
            {
                shared99ace36c02877517?.Invoke(__value0);
            }
            else if (Shared84331d48cfa725c5 is { } __value1)
            {
                shared84331d48cfa725c5?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vercel.AutoSDKShared99ace36c02877517>? shared99ace36c02877517 = null,
            global::System.Action<global::Vercel.AutoSDKShared84331d48cfa725c5>? shared84331d48cfa725c5 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Shared99ace36c02877517 is { } __value0)
            {
                shared99ace36c02877517?.Invoke(__value0);
            }
            else if (Shared84331d48cfa725c5 is { } __value1)
            {
                shared84331d48cfa725c5?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Shared99ace36c02877517,
                typeof(global::Vercel.AutoSDKShared99ace36c02877517),
                Shared84331d48cfa725c5,
                typeof(global::Vercel.AutoSDKShared84331d48cfa725c5),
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
        public bool Equals(AutoSDKSharedd58984d66bace3bd other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared99ace36c02877517?>.Default.Equals(Shared99ace36c02877517, other.Shared99ace36c02877517) &&
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShared84331d48cfa725c5?>.Default.Equals(Shared84331d48cfa725c5, other.Shared84331d48cfa725c5)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutoSDKSharedd58984d66bace3bd obj1, AutoSDKSharedd58984d66bace3bd obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutoSDKSharedd58984d66bace3bd>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutoSDKSharedd58984d66bace3bd obj1, AutoSDKSharedd58984d66bace3bd obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutoSDKSharedd58984d66bace3bd o && Equals(o);
        }
    }
}
