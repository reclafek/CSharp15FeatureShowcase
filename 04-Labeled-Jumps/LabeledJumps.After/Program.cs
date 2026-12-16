const int maxBadRows = 3;

CsvFile[] files =
[
    new("data-1.csv", "id;name;email", ["1;Ada;ada@example.com", "2;Bob;", "3;Charlie;charlie@example.com"]),
    new("data-2.csv", "id;name", ["4,;Alan", "5,Max"]),  //wrong delimiter in header
    new("data-3.csv", "id;name;email", ["6;Eve;", "7;;frank@example.com", "8;Grace;","9;Henry;henry@example.com"]),
    new("data-4.csv", "id;name;email", ["10;Ivy;ivy@example.com"]),
];

var imported = 0;
var badRows = 0;

importAll: //label for the outer loop
foreach (var file in files)
{
    Console.WriteLine($"Importing {file.Name}...");    

    if (file.Header != "id;name;email")
    {
        Console.WriteLine($"Error: Invalid header in {file.Name}. Skipping file.");
        continue importAll; //skip to the next file
    }
    
    foreach (var row in file.Rows)
    {
        var parts = row.Split(';');
        if (parts.Length != 3 || parts.Any(string.IsNullOrWhiteSpace))
        {
            badRows++;
            Console.WriteLine($"Error: Invalid row '{row}' ({badRows}/{maxBadRows}) in {file.Name}.");

            if (badRows >= maxBadRows)
            {
                Console.WriteLine("Too many bad rows. Stopping import.");                
                break importAll; //break out of both loops and stop the import process
            }

            continue;
        }

        imported++;
    }    
}

Console.WriteLine($"Imported {imported} rows, {badRows} bad rows.");

public record CsvFile(
    string Name,
    string Header,
    string[] Rows
);