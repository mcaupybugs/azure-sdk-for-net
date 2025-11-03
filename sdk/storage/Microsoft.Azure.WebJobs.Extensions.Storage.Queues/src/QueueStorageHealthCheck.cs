// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Microsoft.Azure.WebJobs.Extensions.Storage.Queues
{
    /// <summary>
    /// Health check for Azure Queue Storage connectivity.
    /// </summary>
    internal class QueueStorageHealthCheck : IHealthCheck
    {
        private readonly QueueServiceClientProvider _queueServiceClientProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="QueueStorageHealthCheck"/> class.
        /// </summary>
        /// <param name="queueServiceClientProvider">The queue service client provider.</param>
        public QueueStorageHealthCheck(QueueServiceClientProvider queueServiceClientProvider)
        {
            _queueServiceClientProvider = queueServiceClientProvider ?? throw new ArgumentNullException(nameof(queueServiceClientProvider));
        }

        /// <summary>
        /// Runs the health check to verify Azure Queue Storage connectivity.
        /// </summary>
        /// <param name="context">The health check context.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The health check result.</returns>
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                var client = _queueServiceClientProvider.Get(null);
                
                await client.GetPropertiesAsync(cancellationToken).ConfigureAwait(false);
                
                return HealthCheckResult.Healthy("Azure Queue Storage is accessible.");
            }
            catch (Exception ex)
            {
                return new HealthCheckResult(
                    context.Registration.FailureStatus,
                    description: "Azure Queue Storage is not accessible.",
                    exception: ex);
            }
        }
    }
}
