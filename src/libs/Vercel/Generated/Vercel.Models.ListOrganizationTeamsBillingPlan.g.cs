
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Filter by child-team billing plan. Enterprise includes the org billing team. Platform includes legacy child links with no billing plan and excludes the org billing team.
    /// </summary>
    public enum ListOrganizationTeamsBillingPlan
    {
        /// <summary>
        ///
        /// </summary>
        Enterprise,
        /// <summary>
        ///
        /// </summary>
        Platform,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListOrganizationTeamsBillingPlanExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListOrganizationTeamsBillingPlan value)
        {
            return value switch
            {
                ListOrganizationTeamsBillingPlan.Enterprise => "enterprise",
                ListOrganizationTeamsBillingPlan.Platform => "platform",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListOrganizationTeamsBillingPlan? ToEnum(string value)
        {
            return value switch
            {
                "enterprise" => ListOrganizationTeamsBillingPlan.Enterprise,
                "platform" => ListOrganizationTeamsBillingPlan.Platform,
                _ => null,
            };
        }
    }
}