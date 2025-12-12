using Newtonsoft.Json;
using PDS_Tracer.App.Models;
using PDS_Tracer.NHS.Validation;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PDS_Tracer.App.Services
{
    public class PdsClient : IPdsClient
    {
        private readonly HttpClient _http;

        public PdsClient(HttpClient http)
        {
            _http = http;
        }

        // -----------------------------
        // Required NHS API headers
        // -----------------------------
        private void AddRequiredHeaders()
        {
            _http.DefaultRequestHeaders.Clear();

            //_http.DefaultRequestHeaders.Authorization =
            //    new AuthenticationHeaderValue("Bearer", "<token-here>");

            _http.DefaultRequestHeaders.Add("NHSD-Session-URID", "555522240100");
            _http.DefaultRequestHeaders.Add("X-Request-ID", Guid.NewGuid().ToString());
            _http.DefaultRequestHeaders.Add("X-Correlation-ID", Guid.NewGuid().ToString());
            _http.DefaultRequestHeaders.Add("NHSD-End-User-Organisation", "Y12345");
        }

        // ============================================================
        // SAFE: SEARCH PATIENT
        // ============================================================
        public async Task<PdsResponse<PdsBundle>> SearchPatientAsync(PdsSearchParameters parameters)
        {
            AddRequiredHeaders();

            var qs = parameters.ToQueryString();
            var url = $"https://sandbox.api.service.nhs.uk/personal-demographics/FHIR/R4/Patient?{qs}";

            var response = await _http.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();
            int status = (int)response.StatusCode;

            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var bundle = JsonConvert.DeserializeObject<PdsBundle>(body);
                    return new PdsResponse<PdsBundle>
                    {
                        Success = true,
                        Resource = bundle,
                        StatusCode = status,
                        RawBody = body
                    };
                }
                catch (Exception ex)
                {
                    return new PdsResponse<PdsBundle>
                    {
                        Success = false,
                        StatusCode = status,
                        ErrorMessage = "Failed to parse PDS bundle JSON: " + ex.Message,
                        RawBody = body
                    };
                }
            }

            return new PdsResponse<PdsBundle>
            {
                Success = false,
                StatusCode = status,
                ErrorMessage = $"PDS returned HTTP {status}: {response.ReasonPhrase}",
                RawBody = body
            };
        }

        // ============================================================
        // SAFE: GET PATIENT
        // ============================================================
        public async Task<PdsResponse<PdsPatient>> GetPatientAsync(string nhsNumber)
        {
            AddRequiredHeaders();

            var url = $"https://sandbox.api.service.nhs.uk/personal-demographics/FHIR/R4/Patient/{nhsNumber}";
            var response = await _http.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();
            int status = (int)response.StatusCode;

            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var patient = JsonConvert.DeserializeObject<PdsPatient>(body);
                    return new PdsResponse<PdsPatient>
                    {
                        Success = true,
                        Resource = patient,
                        StatusCode = status,
                        RawBody = body
                    };
                }
                catch (Exception ex)
                {
                    return new PdsResponse<PdsPatient>
                    {
                        Success = false,
                        StatusCode = status,
                        ErrorMessage = "Failed to parse PDS patient JSON: " + ex.Message,
                        RawBody = body
                    };
                }
            }

            return new PdsResponse<PdsPatient>
            {
                Success = false,
                StatusCode = status,
                ErrorMessage = $"PDS returned HTTP {status}: {response.ReasonPhrase}",
                RawBody = body
            };
        }

        // ============================================================
        // RETRY HANDLER FOR 429 + transient errors
        // ============================================================
        private async Task<PdsResponse<PdsPatient>> TryGetPatientWithRetriesAsync(
            string nhs,
            int maxRetries,
            CancellationToken token)
        {
            int attempt = 0;

            while (true)
            {
                token.ThrowIfCancellationRequested();

                var response = await GetPatientAsync(nhs);

                // If not success and is 429 Too Many Requests → retry
                if (!response.Success && response.StatusCode == 429)
                {
                    attempt++;

                    if (attempt > maxRetries)
                        return response;

                    // backoff: 500ms, 1000ms, ...
                    await Task.Delay(500 * attempt, token);
                    continue;
                }

                // For other failures or success → return
                return response;
            }
        }

        // ============================================================
        // BULK WITH:
        // - Rate limit safety (max 5 concurrent)
        // - Retry for 429
        // - Invalid NHS number detection
        // - Progress callback
        // - Cancellation support
        // ============================================================
        public async Task<BulkResult> GetPatientsBulkAsync(
            IEnumerable<string> nhsNumbers,
            Action<int> progressCallback,
            CancellationToken token)
        {
            var result = new BulkResult();
            var semaphore = new SemaphoreSlim(5); // NHS PDS limit
            int completed = 0;
            var list = nhsNumbers.ToList();

            var tasks = list.Select(async nhs =>
            {
                token.ThrowIfCancellationRequested();

                // NHS Number validation FIRST
                if (!NHSNumberValidator.IsValid(nhs))
                {
                    result.Invalid.Add(nhs);
                    int prog = Interlocked.Increment(ref completed);
                    progressCallback?.Invoke(prog);
                    return;
                }

                await semaphore.WaitAsync(token);

                try
                {
                    var response = await TryGetPatientWithRetriesAsync(nhs, 2, token);

                    if (response.Success && response.Resource != null)
                    {
                        result.Success.Add(response.Resource);
                    }
                    else
                    {
                        result.Failed.Add($"{nhs}: {response.StatusCode} - {response.ErrorMessage}");
                    }
                }
                catch (Exception ex)
                {
                    result.Failed.Add($"{nhs}: EXCEPTION - {ex.Message}");
                }
                finally
                {
                    semaphore.Release();
                    int prog = Interlocked.Increment(ref completed);
                    progressCallback?.Invoke(prog);
                }
            });

            await Task.WhenAll(tasks);

            return result;
        }
    }
}
