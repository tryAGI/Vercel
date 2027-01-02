
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Whether Directory Sync events are processed. Absent for directories connected before this state existed, which behave as `ACTIVE`.
    /// </summary>
    public enum OrganizationTeamListItemSamlDirectorySyncState
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Setup,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OrganizationTeamListItemSamlDirectorySyncStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OrganizationTeamListItemSamlDirectorySyncState value)
        {
            return value switch
            {
                OrganizationTeamListItemSamlDirectorySyncState.Active => "ACTIVE",
                OrganizationTeamListItemSamlDirectorySyncState.Setup => "SETUP",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OrganizationTeamListItemSamlDirectorySyncState? ToEnum(string value)
        {
            return value switch
            {
                "ACTIVE" => OrganizationTeamListItemSamlDirectorySyncState.Active,
                "SETUP" => OrganizationTeamListItemSamlDirectorySyncState.Setup,
                _ => null,
            };
        }
    }
}