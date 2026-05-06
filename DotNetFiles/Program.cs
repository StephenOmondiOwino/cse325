// Get the current directory
string currentDirectory = Directory.GetCurrentDirectory();
string storesDirectory = Path.Combine(currentDirectory, "stores");

// Get all subdirectories in the stores folder
string[] storeFolders = Directory.GetDirectories(storesDirectory);

Console.WriteLine("Store Sales Files Found:");
Console.WriteLine("------------------------");

// Loop through each store folder
foreach (string storeFolder in storeFolders)
{
    string storeName = Path.GetFileName(storeFolder);
    string salesFile = Path.Combine(storeFolder, "sales.json");

    if (File.Exists(salesFile))
    {
        string content = File.ReadAllText(salesFile);
        Console.WriteLine($"Store {storeName}: {content.Trim()}");
    }
}

// Generate the sales summary report
GenerateSalesSummary(storesDirectory);

static void GenerateSalesSummary(string folderPath)
{
    string[] storeFolders = Directory.GetDirectories(folderPath);

    decimal totalSales = 0;
    var details = new System.Text.StringBuilder();

    foreach (string storeFolder in storeFolders)
    {
        string storeName = Path.GetFileName(storeFolder);
        string salesFile = Path.Combine(storeFolder, "sales.json");

        if (File.Exists(salesFile))
        {
            string content = File.ReadAllText(salesFile);

            if (decimal.TryParse(content.Trim(), out decimal fileSales))
            {
                totalSales += fileSales;
                details.AppendLine($"  {storeName}: {fileSales.ToString("C")}");
            }
        }
    }

    var report = new System.Text.StringBuilder();
    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($" Total Sales: {totalSales.ToString("C")}");
    report.AppendLine();
    report.AppendLine(" Details:");
    report.Append(details);

    string outputPath = Path.Combine(folderPath, "sales-summary.txt");
    File.WriteAllText(outputPath, report.ToString());

    Console.WriteLine("\n--- Sales Summary Report ---");
    Console.WriteLine(report.ToString());
    Console.WriteLine($"Report saved to: {outputPath}");
}