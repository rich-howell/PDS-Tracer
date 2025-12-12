using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace PDS_Tracer.App.Models
{
    public class PdsSearchParameters
    {
        public bool FuzzyMatch { get; set; }
        public bool ExactMatch { get; set; }
        public bool History { get; set; }

        public int? MaxResults { get; set; } = 1;

        public string FamilyName { get; set; }
        public List<string> GivenNames { get; set; } = new();
        public string Gender { get; set; }

        public List<string> BirthDates { get; set; } = new();  // eq2010-10-22 or geYYYY-MM-DD etc.
        public List<string> DeathDates { get; set; } = new();

        public string AddressPostcode { get; set; }
        public string GeneralPractitioner { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string ToQueryString()
        {
            var query = HttpUtility.ParseQueryString(string.Empty);

            if (FuzzyMatch) query["_fuzzy-match"] = "true";
            if (ExactMatch) query["_exact-match"] = "true";
            if (History) query["_history"] = "true";
            if (MaxResults.HasValue) query["_max-results"] = MaxResults.ToString();

            if (!string.IsNullOrWhiteSpace(FamilyName)) query["family"] = FamilyName;

            foreach (var g in GivenNames)
                query.Add("given", g);

            if (!string.IsNullOrWhiteSpace(Gender)) query["gender"] = Gender;

            foreach (var d in BirthDates)
                query.Add("birthdate", d);

            foreach (var d in DeathDates)
                query.Add("death-date", d);

            if (!string.IsNullOrWhiteSpace(AddressPostcode)) query["address-postalcode"] = AddressPostcode;
            if (!string.IsNullOrWhiteSpace(GeneralPractitioner)) query["general-practitioner"] = GeneralPractitioner;
            if (!string.IsNullOrWhiteSpace(Email)) query["email"] = Email;
            if (!string.IsNullOrWhiteSpace(Phone)) query["phone"] = Phone;

            return query.AllKeys.Length > 0 ? query.ToString() : string.Empty;
        }
    }

}
