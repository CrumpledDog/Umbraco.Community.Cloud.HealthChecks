namespace Umbraco.Community.Cloud.HealthChecks
{
    /// <summary>
    /// Configuration options for Umbraco Cloud Health Checks
    /// </summary>
    public class CloudHealthChecksOptions
    {
        /// <summary>
        /// Configuration section name in appsettings.json
        /// </summary>
        public const string SectionName = "CloudHealthChecks";

        /// <summary>
        /// Enable local test mode to test health checks outside of Azure environment.
        /// When enabled, uses local paths for testing Azure and NuGet health checks.
        /// </summary>
        public bool LocalTestMode { get; set; } = false;

        /// <summary>
        /// Options for background folder size scanning
        /// </summary>
        public BackgroundScanOptions BackgroundScan { get; set; } = new();

        /// <summary>
        /// Options for Azure Storage health check
        /// </summary>
        public AzureStorageOptions AzureStorage { get; set; } = new();

        /// <summary>
        /// Options for NuGet Cache health check
        /// </summary>
        public NuGetCacheOptions NuGetCache { get; set; } = new();

        /// <summary>
        /// Options for Umbraco Logs health check
        /// </summary>
        public UmbracoLogsOptions UmbracoLogs { get; set; } = new();

        /// <summary>
        /// Options for Local Temp folder health check
        /// </summary>
        public LocalTempOptions LocalTemp { get; set; } = new();

        public class BackgroundScanOptions
        {
            /// <summary>
            /// Enable background folder size scanning (default: true)
            /// </summary>
            public bool Enabled { get; set; } = true;

            /// <summary>
            /// How often to scan folders in hours (default: 6 hours)
            /// </summary>
            public double ScanIntervalHours { get; set; } = 6.0;

            /// <summary>
            /// How long to cache results in hours (default: 30 days / 720 hours)
            /// Acts as a safety net if background scanning is disabled
            /// </summary>
            public double CacheExpirationHours { get; set; } = 720.0;

            /// <summary>
            /// Time limit in minutes for scanning one folder (default: 15). On overrun the scan is abandoned and an
            /// error result ("took longer than the limit, will retry") is stored instead of a partial number.
            /// </summary>
            public double ScanTimeLimitMinutes { get; set; } = 15.0;

            /// <summary>
            /// Storage mode for health check results (default: KeyValue)
            /// Use DistributedCache for deployments with a distributed cache provider.
            /// </summary>
            public HealthCheckStorageMode StorageMode { get; set; } = HealthCheckStorageMode.KeyValue;
        }

        public class AzureStorageOptions
        {
            /// <summary>
            /// Warning threshold percentage for storage usage (default: 75%)
            /// </summary>
            public double WarningThresholdPercentage { get; set; } = 75.0;

            /// <summary>
            /// Error threshold percentage for storage usage (default: 90%)
            /// </summary>
            public double ErrorThresholdPercentage { get; set; } = 90.0;
        }

        public class NuGetCacheOptions
        {
            /// <summary>
            /// Warning threshold in MB for NuGet cache size.
            /// When null (default), automatically calculates as 75% of error threshold.
            /// </summary>
            public long? WarningThresholdMb { get; set; } = null;

            /// <summary>
            /// Error threshold in MB for NuGet cache size.
            /// When null (default), automatically calculates as 50% of total home directory size (rounded to nearest GB), capped at 5 GB.
            /// </summary>
            public long? ErrorThresholdMb { get; set; } = null;
        }

        public class UmbracoLogsOptions
        {
            /// <summary>
            /// Warning threshold in MB for logs folder size (default: 250 MB)
            /// </summary>
            public long WarningThresholdMb { get; set; } = 250;

            /// <summary>
            /// Error threshold in MB for logs folder size (default: 500 MB)
            /// </summary>
            public long ErrorThresholdMb { get; set; } = 500;

            /// <summary>
            /// Warning threshold in days for old log files (default: 550 days)
            /// </summary>
            public int FileAgeWarningThresholdDays { get; set; } = 550;

            /// <summary>
            /// Error threshold in days for old log files (default: 730 days)
            /// </summary>
            public int FileAgeErrorThresholdDays { get; set; } = 730;
        }

        public class LocalTempOptions
        {
            /// <summary>
            /// Warning threshold percentage for D:\local temp folder usage (default: 66%)
            /// </summary>
            public double WarningThresholdPercentage { get; set; } = 66.0;

            /// <summary>
            /// Error threshold percentage for D:\local temp folder usage (default: 90%)
            /// </summary>
            public double ErrorThresholdPercentage { get; set; } = 90.0;
        }
    }

    /// <summary>
    /// Storage mode for health check results
    /// </summary>
    public enum HealthCheckStorageMode
    {
        /// <summary>
        /// Use IDistributedCache for storing health check results (in-memory or Redis)
        /// </summary>
        DistributedCache = 0,

        /// <summary>
        /// Use Umbraco KeyValue table for storing health check results (database)
        /// </summary>
        KeyValue = 1
    }
}
