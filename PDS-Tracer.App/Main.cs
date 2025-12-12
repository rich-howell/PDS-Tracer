using PDS_Tracer.App.Models;
using PDS_Tracer.App.Services;
using System.Collections.Concurrent;
using System.Reflection.Metadata;
using System.Text;

namespace PDS_Tracer.App
{
    public partial class Main : Form
    {
        private IPdsClient _pdsClient;
        private readonly object _progressLock = new object();
        private int _completedCount = 0;
        CancellationTokenSource _cts;

        public Main()
        {
            InitializeComponent();

            ConfigureAddressGrid();

            var http = new HttpClient
            {
                BaseAddress = new Uri("https://sandbox.api.service.nhs.uk/personal-demographics/FHIR/R4/")
            };

            _pdsClient = new PdsClient(http);

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            var parameters = new PdsSearchParameters
            {
                FamilyName = txtFamily.Text,
                GivenNames = txtGiven.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList(),
                Gender = cboGender.Text,
                BirthDates = new List<string> { $"eq{dtDob.Value:yyyy-MM-dd}" },
                FuzzyMatch = chkFuzzy.Checked
            };

            var response = await _pdsClient.SearchPatientAsync(parameters);

            if (!response.Success || response.Resource == null)
            {
                MessageBox.Show(
                    $"Search failed.\n\nStatus: {response.StatusCode}\nMessage: {response.ErrorMessage}",
                    "PDS Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var bundle = response.Resource;

            if (bundle.Entry != null && bundle.Entry.Any())
            {
                // Single match example:
                var patient = bundle.Entry.First().Resource;
                DisplayPatient(patient);

                // Or populate a grid:
                // gridSearchResults.DataSource = bundle.Entry.Select(e => e.Resource).ToList();
            }
            else
            {
                MessageBox.Show("No matching patients found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private async void btnGetPatient_Click(object sender, EventArgs e)
        {
            var nhs = txtNhsNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(nhs))
            {
                MessageBox.Show("Please enter an NHS number.");
                return;
            }

            var response = await _pdsClient.GetPatientAsync(nhs);

            if (!response.Success || response.Resource == null)
            {
                MessageBox.Show(
                    $"Unable to retrieve patient.\n\nStatus: {response.StatusCode}\nMessage: {response.ErrorMessage}",
                    "PDS Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DisplayPatient(response.Resource);
        }

        private async void btnBulkGo_Click(object sender, EventArgs e)
        {
            _cts = new CancellationTokenSource();

            var path = txtBulkCsvPath.Text;

            if (!File.Exists(path))
            {
                MessageBox.Show("Please select a valid CSV file.");
                return;
            }

            var nhsNumbers = LoadNhsNumbersFromCsv(path);

            if (nhsNumbers.Count == 0)
            {
                MessageBox.Show("No NHS numbers in CSV.");
                return;
            }

            progressBar.Minimum = 0;
            progressBar.Maximum = nhsNumbers.Count;
            progressBar.Value = 0;

            var result = await _pdsClient.GetPatientsBulkAsync(
                nhsNumbers,
                progress => progressBar.Invoke(new Action(() =>
                {
                    progressBar.Value = progress;
                })),
                _cts.Token
            );

            gridBulk.DataSource = result.Success;

            lstFailed.DataSource = result.Failed;
            lstInvalid.DataSource = result.Invalid;

        }

        private void DisplayPatient(PdsPatient patient)
        {
            if (patient == null)
            {
                MessageBox.Show("No patient found.");
                return;
            }

            var name = patient.Name?.FirstOrDefault();
            lblName.Text = $"{string.Join(" ", name?.Given ?? new List<string>())} {string.Join(" ", name?.Family ?? new List<string>())}".Trim();

            lblDob.Text = patient.BirthDate ?? "Unknown";
            lblGender.Text = patient.Gender ?? "Unknown";

            var nhsId = patient.Identifier?.FirstOrDefault(i =>
                i.System != null && i.System.Contains("nhs-number"));

            lblNhsNumber.Text = nhsId?.Value ?? "Unknown";

            if (patient.Address != null && patient.Address.Any())
            {
                var addressList = patient.Address.Select(a => new
                {
                    a.Use,
                    Premises = a.Parsed.Premises,
                    Street = a.Parsed.Street,
                    Locality = a.Parsed.Locality,
                    City = a.Parsed.City ?? a.City,        
                    County = a.Parsed.County ?? a.District,
                    a.Postcode,
                    a.Country,
                    PeriodDisplay = a.PeriodDisplay
                }).ToList();

                dataGridAddresses.DataSource = addressList;
            }
            else
            {
                dataGridAddresses.DataSource = null;
            }

        }

        private void ConfigureAddressGrid()
        {
            dataGridAddresses.AutoGenerateColumns = false;
            dataGridAddresses.Columns.Clear();

            dataGridAddresses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Use",
                HeaderText = "Use",
                Width = 80
            });

            dataGridAddresses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Premises",
                HeaderText = "Premises",
                Width = 150
            });

            dataGridAddresses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Street",
                HeaderText = "Street",
                Width = 150
            });

            dataGridAddresses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Locality",
                HeaderText = "Locality",
                Width = 150
            });

            dataGridAddresses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "City",
                HeaderText = "City",
                Width = 120
            });

            dataGridAddresses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "County",
                HeaderText = "County",
                Width = 120
            });

            dataGridAddresses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Postcode",
                HeaderText = "Postcode",
                Width = 80
            });

            dataGridAddresses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Country",
                HeaderText = "Country",
                Width = 80
            });

            dataGridAddresses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PeriodDisplay",
                HeaderText = "Period",
                Width = 140
            });
        }

        private void btnBrowseCsv_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Title = "Select NHS Number CSV"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtBulkCsvPath.Text = dialog.FileName;
            }
        }

        private List<string> LoadNhsNumbersFromCsv(string path)
        {
            try
            {
                var lines = File.ReadAllLines(path);

                return lines
                    .Select(l => l.Trim())
                    .Where(l => !string.IsNullOrWhiteSpace(l))
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to read CSV:\n{ex.Message}");
                return new List<string>();
            }
        }

        private void btnCancelBulk_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = "bulk_results.csv"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                ExportResultsToCsv(dialog.FileName);
            }
        }

        private void ExportResultsToCsv(string path)
        {
            var sb = new StringBuilder();

            sb.AppendLine("NHSNumber,Name,DOB,Gender,Postcode");

            foreach (PdsPatient p in gridBulk.DataSource as List<PdsPatient>)
            {
                var nhs = p.Identifier?.FirstOrDefault(i => i.System.Contains("nhs-number"))?.Value ?? "";
                var name = p.Name?.FirstOrDefault()?.ToFullName() ?? "";
                var dob = p.BirthDate ?? "";
                var gender = p.Gender ?? "";
                var postcode = p.Address?.FirstOrDefault()?.Postcode ?? "";

                sb.AppendLine($"{nhs},{name},{dob},{gender},{postcode}");
            }

            File.WriteAllText(path, sb.ToString());
        }

    }
}
