using System;

namespace IdokladSdk.Models.Notification.NotificationData
{
    /// <summary>
    /// ApiLimitExceededNotificationV2GetModel.
    /// </summary>
    public class ApiLimitExceededNotificationV2GetModel : NotificationDataGetModel
    {
        /// <summary>
        /// Gets or sets limit on the number of requests.
        /// </summary>
        public long LimitValue { get; set; }

        /// <summary>
        /// Gets or sets actual requests count.
        /// </summary>
        public long ActualRequestCount { get; set; }

        /// <summary>
        /// Gets or sets requests count renewal date.
        /// </summary>
        public DateTime DateOfRenewal { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether requests count is exceeded.
        /// </summary>
        public bool IsExeeded { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether subscription level is premium.
        /// </summary>
        public bool IsPremium { get; set; }
    }
}
