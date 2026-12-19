
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The current state of the endpoint. - `creating`: the endpoint is being created. - `pending-acceptance`: waiting for the endpoint service owner to accept the connection. - `provisioning`: the connection was accepted and AWS is finishing setup. - `available`: the endpoint is fully provisioned and ready to use. - `rejected`: the endpoint service owner rejected the connection. - `failed`: the endpoint could not be provisioned. - `deleting`: the endpoint is being deleted.<br/>
    /// Example: available
    /// </summary>
    public enum PrivateLinkNetworkEndpointStatus
    {
        /// <summary>
        /// the endpoint is being created. - `pending-acceptance`: waiting for the endpoint service owner to accept the connection. - `provisioning`: the connection was accepted and AWS is finishing setup. - `available`: the endpoint is fully provisioned and ready to use. - `rejected`: the endpoint service owner rejected the connection. - `failed`: the endpoint could not be provisioned. - `deleting`: the endpoint is being deleted.
        /// </summary>
        Available,
        /// <summary>
        /// the endpoint is being created. - `pending-acceptance`: waiting for the endpoint service owner to accept the connection. - `provisioning`: the connection was accepted and AWS is finishing setup. - `available`: the endpoint is fully provisioned and ready to use. - `rejected`: the endpoint service owner rejected the connection. - `failed`: the endpoint could not be provisioned. - `deleting`: the endpoint is being deleted.
        /// </summary>
        Creating,
        /// <summary>
        /// the endpoint is being created. - `pending-acceptance`: waiting for the endpoint service owner to accept the connection. - `provisioning`: the connection was accepted and AWS is finishing setup. - `available`: the endpoint is fully provisioned and ready to use. - `rejected`: the endpoint service owner rejected the connection. - `failed`: the endpoint could not be provisioned. - `deleting`: the endpoint is being deleted.
        /// </summary>
        Deleting,
        /// <summary>
        /// the endpoint is being created. - `pending-acceptance`: waiting for the endpoint service owner to accept the connection. - `provisioning`: the connection was accepted and AWS is finishing setup. - `available`: the endpoint is fully provisioned and ready to use. - `rejected`: the endpoint service owner rejected the connection. - `failed`: the endpoint could not be provisioned. - `deleting`: the endpoint is being deleted.
        /// </summary>
        Failed,
        /// <summary>
        /// the endpoint is being created. - `pending-acceptance`: waiting for the endpoint service owner to accept the connection. - `provisioning`: the connection was accepted and AWS is finishing setup. - `available`: the endpoint is fully provisioned and ready to use. - `rejected`: the endpoint service owner rejected the connection. - `failed`: the endpoint could not be provisioned. - `deleting`: the endpoint is being deleted.
        /// </summary>
        PendingAcceptance,
        /// <summary>
        /// the endpoint is being created. - `pending-acceptance`: waiting for the endpoint service owner to accept the connection. - `provisioning`: the connection was accepted and AWS is finishing setup. - `available`: the endpoint is fully provisioned and ready to use. - `rejected`: the endpoint service owner rejected the connection. - `failed`: the endpoint could not be provisioned. - `deleting`: the endpoint is being deleted.
        /// </summary>
        Provisioning,
        /// <summary>
        /// the endpoint is being created. - `pending-acceptance`: waiting for the endpoint service owner to accept the connection. - `provisioning`: the connection was accepted and AWS is finishing setup. - `available`: the endpoint is fully provisioned and ready to use. - `rejected`: the endpoint service owner rejected the connection. - `failed`: the endpoint could not be provisioned. - `deleting`: the endpoint is being deleted.
        /// </summary>
        Rejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PrivateLinkNetworkEndpointStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PrivateLinkNetworkEndpointStatus value)
        {
            return value switch
            {
                PrivateLinkNetworkEndpointStatus.Available => "available",
                PrivateLinkNetworkEndpointStatus.Creating => "creating",
                PrivateLinkNetworkEndpointStatus.Deleting => "deleting",
                PrivateLinkNetworkEndpointStatus.Failed => "failed",
                PrivateLinkNetworkEndpointStatus.PendingAcceptance => "pending-acceptance",
                PrivateLinkNetworkEndpointStatus.Provisioning => "provisioning",
                PrivateLinkNetworkEndpointStatus.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PrivateLinkNetworkEndpointStatus? ToEnum(string value)
        {
            return value switch
            {
                "available" => PrivateLinkNetworkEndpointStatus.Available,
                "creating" => PrivateLinkNetworkEndpointStatus.Creating,
                "deleting" => PrivateLinkNetworkEndpointStatus.Deleting,
                "failed" => PrivateLinkNetworkEndpointStatus.Failed,
                "pending-acceptance" => PrivateLinkNetworkEndpointStatus.PendingAcceptance,
                "provisioning" => PrivateLinkNetworkEndpointStatus.Provisioning,
                "rejected" => PrivateLinkNetworkEndpointStatus.Rejected,
                _ => null,
            };
        }
    }
}