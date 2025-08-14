string[] lines = File.ReadAllLines("C:\\Users\\UTL_ADMIN\\Downloads\\MT101FIRST_INDO_20250805152927_20250813125611_22d0887d15ca4c4f8c27e01c2d91091b");

string rawMessage = string.Join("\n", lines);

var mt101 = MT101Parser.Parse(rawMessage);

Console.WriteLine($"Transaction Reference: {mt101.TransactionReferenceNumber}");
Console.WriteLine($"Amount: {mt101.Amount}");
Console.WriteLine($"Beneficiary: {mt101.BeneficiaryNameAndAddress}");
