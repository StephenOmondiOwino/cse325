# W01 Assignment Notes
**Student:** Stephen Omondi
---

## Part 1: Pizza API Evidence

### GET all pizzas (200 OK)
```json
[
  { "id": 1, "name": "Classic Italian", "isGlutenFree": false },
  { "id": 2, "name": "Veggie", "isGlutenFree": true },
  { "id": 3, "name": "Hawaiian", "isGlutenFree": false }
]
```

### POST create a pizza (201 Created)
```json
{ "id": 4, "name": "Pepperoni", "isGlutenFree": false }
```

### PUT update a pizza (204 No Content)
Request: PUT /pizza/2
```json
{ "id": 2, "name": "Veggie Deluxe", "isGlutenFree": true }
```

### DELETE a pizza (204 No Content)
Request: DELETE /pizza/2
Response: 204 No Content

---

## Part 2: Sales Summary Function

```csharp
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
```