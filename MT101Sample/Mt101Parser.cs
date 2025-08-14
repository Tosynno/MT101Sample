using System.Text.RegularExpressions;

public class MT101Parser
{
    public static MT101Message Parse(string rawMessage)
    {
        var mt101 = new MT101Message();

        // Extract tags using regex
        mt101.TransactionReferenceNumber = Regex.Match(rawMessage, @":20:(.+)").Groups[1].Value.Trim();
        mt101.MessageIndex = Regex.Match(rawMessage, @":28D:(.+)").Groups[1].Value.Trim();
        mt101.OrderingCustomerAccount = Regex.Match(rawMessage, @":50H:/(\d+)").Groups[1].Value.Trim();

        var orderingCustomerMatch = Regex.Match(rawMessage, @":50H:/\d+\s*(.+?)\r?\n(?=:52A:)", RegexOptions.Singleline);
        mt101.OrderingCustomerName = orderingCustomerMatch.Success ? orderingCustomerMatch.Groups[1].Value.Trim() : null;

        mt101.OrderingInstitutionCode = Regex.Match(rawMessage, @":52A://(.+)").Groups[1].Value.Trim();
        mt101.OrderingInstitutionBIC = Regex.Match(rawMessage, @":52A://.+\s*(\w{8,11})").Groups[1].Value.Trim();
        mt101.ValueDate = Regex.Match(rawMessage, @":30:(\d+)").Groups[1].Value.Trim();
        mt101.SenderReference = Regex.Match(rawMessage, @":25:(.+)").Groups[1].Value.Trim();
        mt101.RelatedReference = Regex.Match(rawMessage, @":21:(.+)").Groups[1].Value.Trim();
        mt101.AdditionalReference = Regex.Match(rawMessage, @":21F:(.+)").Groups[1].Value.Trim();
        mt101.BankOperationCode = Regex.Match(rawMessage, @":23E:(.+)").Groups[1].Value.Trim();
        mt101.Amount = Regex.Match(rawMessage, @":32B:NGN([\d,\.]+)").Groups[1].Value.Trim();
        mt101.BeneficiaryInstitution = Regex.Match(rawMessage, @":57A:(.+)").Groups[1].Value.Trim();
        mt101.BeneficiaryAccount = Regex.Match(rawMessage, @":59:/(\d+)").Groups[1].Value.Trim();

        var beneficiaryMatch = Regex.Match(rawMessage, @":59:/\d+\s*(.+?)(?=\r?\n:70:)", RegexOptions.Singleline);
        if (beneficiaryMatch.Success)
        {
            // Split by newlines
            var lines = beneficiaryMatch.Groups[1].Value
                            .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            // First line is the name
            mt101.BeneficiaryName = lines.Length > 0 ? lines[0].Trim() : null;

            // Remaining lines are the address
            if (lines.Length > 1)
            {
                mt101.BeneficiaryAddress = string.Join(", ", lines, 1, lines.Length - 1).Trim();
            }
        }

        mt101.RemittanceInfo = Regex.Match(rawMessage, @":70:(.+)").Groups[1].Value.Trim();
        mt101.RegulatoryReporting = Regex.Match(rawMessage, @":77B:(.+)").Groups[1].Value.Trim();
        mt101.Currency = Regex.Match(rawMessage, @":33B:(\w+)").Groups[1].Value.Trim();
        mt101.Charges = Regex.Match(rawMessage, @":71A:(.+)").Groups[1].Value.Trim();

        return mt101;
    }
}

public class MT101Message
{
    public string TransactionReferenceNumber { get; set; } // :20:
    public string MessageIndex { get; set; }               // :28D:
    public string OrderingCustomerAccount { get; set; }   // :50H:
    public string OrderingCustomerName { get; set; }      // :50H:
    public string OrderingInstitutionCode { get; set; }   // :52A:
    public string OrderingInstitutionBIC { get; set; }    // :52A:
    public string ValueDate { get; set; }                 // :30:
    public string SenderReference { get; set; }           // :25:
    public string RelatedReference { get; set; }          // :21:
    public string AdditionalReference { get; set; }      // :21F:
    public string BankOperationCode { get; set; }        // :23E:
    public string Amount { get; set; }                   // :32B:
    public string BeneficiaryInstitution { get; set; }   // :57A:
    public string BeneficiaryAccount { get; set; }       // :59:
    public string BeneficiaryNameAndAddress { get; set; }// :59:
    public string RemittanceInfo { get; set; }           // :70:
    public string RegulatoryReporting { get; set; }     // :77B:
    public string Currency { get; set; }                 // :33B:
    public string Charges { get; set; }                  // :71A:
    public string? BeneficiaryName { get; set; }
    public string BeneficiaryAddress { get; set; }
}
