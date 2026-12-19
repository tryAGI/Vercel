
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The billing plan for the child team. Required for `mode: "link"`. Optional for `mode: "create"` (defaults to `platform`). A `platform` child team runs on Pro, and its usage rolls up to the organization's billing team. An `enterprise` child team draws down the organization's Flex commit. The API cannot delete an `enterprise` child team.<br/>
    /// Example: platform
    /// </summary>
    public enum AddOrganizationTeamRequestBillingPlan
    {
        /// <summary>
        /// "link"`. Optional for `mode: "create"` (defaults to `platform`). A `platform` child team runs on Pro, and its usage rolls up to the organization's billing team. An `enterprise` child team draws down the organization's Flex commit. The API cannot delete an `enterprise` child team.
        /// </summary>
        Enterprise,
        /// <summary>
        /// "link"`. Optional for `mode: "create"` (defaults to `platform`). A `platform` child team runs on Pro, and its usage rolls up to the organization's billing team. An `enterprise` child team draws down the organization's Flex commit. The API cannot delete an `enterprise` child team.
        /// </summary>
        Platform,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AddOrganizationTeamRequestBillingPlanExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AddOrganizationTeamRequestBillingPlan value)
        {
            return value switch
            {
                AddOrganizationTeamRequestBillingPlan.Enterprise => "enterprise",
                AddOrganizationTeamRequestBillingPlan.Platform => "platform",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AddOrganizationTeamRequestBillingPlan? ToEnum(string value)
        {
            return value switch
            {
                "enterprise" => AddOrganizationTeamRequestBillingPlan.Enterprise,
                "platform" => AddOrganizationTeamRequestBillingPlan.Platform,
                _ => null,
            };
        }
    }
}