using PDS_Tracer.App.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace PDS_Tracer.App.Services
{
    public interface IPdsClient
    {
        /// <summary>
        /// Performs a FHIR search against the PDS API using query parameters.
        /// Returns a wrapped PdsResponse containing a FHIR Bundle.
        /// </summary>
        Task<PdsResponse<PdsBundle>> SearchPatientAsync(PdsSearchParameters parameters);

        /// <summary>
        /// Retrieves a single patient by NHS number.
        /// Returns a wrapped PdsResponse containing a PdsPatient resource.
        /// </summary>
        Task<PdsResponse<PdsPatient>> GetPatientAsync(string nhsNumber);

        /// <summary>
        /// Performs a rate-safe, retry-aware bulk patient fetch.
        /// Includes:
        /// - Cancellation token support
        /// - Progress callback for UI updates
        /// - Invalid NHS number detection
        /// - Retry logic for 429 Too Many Requests
        /// - Failure tracking for exception reporting
        ///
        /// Returns BulkResult containing success, failed, and invalid lists.
        /// </summary>
        Task<BulkResult> GetPatientsBulkAsync(
            IEnumerable<string> nhsNumbers,
            Action<int> progressCallback,
            CancellationToken cancellationToken);
    }
}
