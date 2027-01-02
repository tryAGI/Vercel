#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AutoSDKShared07d0d14a14feab16 : global::System.IEquatable<AutoSDKShared07d0d14a14feab16>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKSharedbfbe704ae2498be6? Sharedbfbe704ae2498be6 { get; init; }
#else
        public global::Vercel.AutoSDKSharedbfbe704ae2498be6? Sharedbfbe704ae2498be6 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Sharedbfbe704ae2498be6))]
#endif
        public bool IsSharedbfbe704ae2498be6 => Sharedbfbe704ae2498be6 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSharedbfbe704ae2498be6(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKSharedbfbe704ae2498be6? value)
        {
            value = Sharedbfbe704ae2498be6;
            return IsSharedbfbe704ae2498be6;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKSharedbfbe704ae2498be6 PickSharedbfbe704ae2498be6() => Sharedbfbe704ae2498be6 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Sharedbfbe704ae2498be6' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vercel.AutoSDKShareddee6bee196956e41? Shareddee6bee196956e41 { get; init; }
#else
        public global::Vercel.AutoSDKShareddee6bee196956e41? Shareddee6bee196956e41 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shareddee6bee196956e41))]
#endif
        public bool IsShareddee6bee196956e41 => Shareddee6bee196956e41 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShareddee6bee196956e41(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vercel.AutoSDKShareddee6bee196956e41? value)
        {
            value = Shareddee6bee196956e41;
            return IsShareddee6bee196956e41;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vercel.AutoSDKShareddee6bee196956e41 PickShareddee6bee196956e41() => Shareddee6bee196956e41 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shareddee6bee196956e41' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShared07d0d14a14feab16(global::Vercel.AutoSDKSharedbfbe704ae2498be6 value) => new AutoSDKShared07d0d14a14feab16((global::Vercel.AutoSDKSharedbfbe704ae2498be6?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKSharedbfbe704ae2498be6?(AutoSDKShared07d0d14a14feab16 @this) => @this.Sharedbfbe704ae2498be6;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared07d0d14a14feab16(global::Vercel.AutoSDKSharedbfbe704ae2498be6? value)
        {
            Sharedbfbe704ae2498be6 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShared07d0d14a14feab16 FromSharedbfbe704ae2498be6(global::Vercel.AutoSDKSharedbfbe704ae2498be6? value) => new AutoSDKShared07d0d14a14feab16(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AutoSDKShared07d0d14a14feab16(global::Vercel.AutoSDKShareddee6bee196956e41 value) => new AutoSDKShared07d0d14a14feab16((global::Vercel.AutoSDKShareddee6bee196956e41?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vercel.AutoSDKShareddee6bee196956e41?(AutoSDKShared07d0d14a14feab16 @this) => @this.Shareddee6bee196956e41;

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared07d0d14a14feab16(global::Vercel.AutoSDKShareddee6bee196956e41? value)
        {
            Shareddee6bee196956e41 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AutoSDKShared07d0d14a14feab16 FromShareddee6bee196956e41(global::Vercel.AutoSDKShareddee6bee196956e41? value) => new AutoSDKShared07d0d14a14feab16(value);

        /// <summary>
        ///
        /// </summary>
        public AutoSDKShared07d0d14a14feab16(
            global::Vercel.AutoSDKSharedbfbe704ae2498be6? sharedbfbe704ae2498be6,
            global::Vercel.AutoSDKShareddee6bee196956e41? shareddee6bee196956e41
            )
        {
            Sharedbfbe704ae2498be6 = sharedbfbe704ae2498be6;
            Shareddee6bee196956e41 = shareddee6bee196956e41;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Shareddee6bee196956e41 as object ??
            Sharedbfbe704ae2498be6 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Sharedbfbe704ae2498be6?.ToString() ??
            Shareddee6bee196956e41?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSharedbfbe704ae2498be6 && !IsShareddee6bee196956e41 || !IsSharedbfbe704ae2498be6 && IsShareddee6bee196956e41;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vercel.AutoSDKSharedbfbe704ae2498be6, TResult>? sharedbfbe704ae2498be6 = null,
            global::System.Func<global::Vercel.AutoSDKShareddee6bee196956e41, TResult>? shareddee6bee196956e41 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sharedbfbe704ae2498be6 is { } __value0 && sharedbfbe704ae2498be6 != null)
            {
                return sharedbfbe704ae2498be6(__value0);
            }
            else if (Shareddee6bee196956e41 is { } __value1 && shareddee6bee196956e41 != null)
            {
                return shareddee6bee196956e41(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vercel.AutoSDKSharedbfbe704ae2498be6>? sharedbfbe704ae2498be6 = null,

            global::System.Action<global::Vercel.AutoSDKShareddee6bee196956e41>? shareddee6bee196956e41 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sharedbfbe704ae2498be6 is { } __value0)
            {
                sharedbfbe704ae2498be6?.Invoke(__value0);
            }
            else if (Shareddee6bee196956e41 is { } __value1)
            {
                shareddee6bee196956e41?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vercel.AutoSDKSharedbfbe704ae2498be6>? sharedbfbe704ae2498be6 = null,
            global::System.Action<global::Vercel.AutoSDKShareddee6bee196956e41>? shareddee6bee196956e41 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sharedbfbe704ae2498be6 is { } __value0)
            {
                sharedbfbe704ae2498be6?.Invoke(__value0);
            }
            else if (Shareddee6bee196956e41 is { } __value1)
            {
                shareddee6bee196956e41?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Sharedbfbe704ae2498be6,
                typeof(global::Vercel.AutoSDKSharedbfbe704ae2498be6),
                Shareddee6bee196956e41,
                typeof(global::Vercel.AutoSDKShareddee6bee196956e41),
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
        public bool Equals(AutoSDKShared07d0d14a14feab16 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKSharedbfbe704ae2498be6?>.Default.Equals(Sharedbfbe704ae2498be6, other.Sharedbfbe704ae2498be6) &&
                global::System.Collections.Generic.EqualityComparer<global::Vercel.AutoSDKShareddee6bee196956e41?>.Default.Equals(Shareddee6bee196956e41, other.Shareddee6bee196956e41)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AutoSDKShared07d0d14a14feab16 obj1, AutoSDKShared07d0d14a14feab16 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AutoSDKShared07d0d14a14feab16>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AutoSDKShared07d0d14a14feab16 obj1, AutoSDKShared07d0d14a14feab16 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AutoSDKShared07d0d14a14feab16 o && Equals(o);
        }
    }
}
