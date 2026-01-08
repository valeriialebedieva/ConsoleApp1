using System.IO;
using System.Collections.Generic;
using System.Text; // Required for StringBuilder
using Newtonsoft.Json; 

var currentDirectory = Directory.GetCurrentDirectory();
var storesDirectory = Path.Combine(currentDirectory, "stores");

var salesTotalDir = Path.Combine(currentDirectory, "salesTotalDir");
Directory.CreateDirectory(salesTotalDir); 

var salesFiles = FindFiles(storesDirectory);

// Call the new function to generate the report
GenerateSalesSummary(salesFiles, salesTotalDir);

// ---------------------------------------------------------
// NEW FUNCTION: Generates the text report
// ---------------------------------------------------------
void GenerateSalesSummary(IEnumerable<string> files, string outputFolder)
{
    double grandTotal = 0;
    
    // We use a StringBuilder to capture the "Details" section while we loop.
    // This allows us to calculate the total and format the list in one pass.
    StringBuilder detailsSection = new StringBuilder();
    detailsSection.AppendLine(" Details:");

    foreach (var file in files)
    {
        // Read and parse the data
        string salesJson = File.ReadAllText(file);
        SalesData? data = JsonConvert.DeserializeObject<SalesData>(salesJson);
        double fileTotal = data?.Total ?? 0;

        // Add to the grand total
        grandTotal += fileTotal;

        // Append this file's info to the details section
        // Format: "  filename: $1,234.00"
        detailsSection.AppendLine($"  {Path.GetFileName(file)}: {fileTotal:C}");
    }

    // Now build the final report string
    StringBuilder finalReport = new StringBuilder();
    finalReport.AppendLine("Sales Summary");
    finalReport.AppendLine("----------------------------");
    finalReport.AppendLine($" Total Sales: {grandTotal:C}"); // :C formats as Currency ($)
    finalReport.AppendLine(); // Adds an empty line
    finalReport.Append(detailsSection.ToString());

    // Write the report to a file
    string reportPath = Path.Combine(outputFolder, "summary.txt");
    File.WriteAllText(reportPath, finalReport.ToString());

    Console.WriteLine($"Successfully created report: {reportPath}");
    Console.WriteLine($"Total Sales: {grandTotal:C}");
}

// ---------------------------------------------------------
// Helper: Finds all .json files
// ---------------------------------------------------------
IEnumerable<string> FindFiles(string folderName)
{
    List<string> salesFiles = new List<string>();
    var foundFiles = Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories);

    foreach (var file in foundFiles)
    {
        if (file.EndsWith("sales.json"))
        {
            salesFiles.Add(file);
        }
    }

    return salesFiles;
}

// ---------------------------------------------------------
// Helper: Class to map JSON data
// ---------------------------------------------------------
class SalesData
{
    public double Total { get; set; }
}