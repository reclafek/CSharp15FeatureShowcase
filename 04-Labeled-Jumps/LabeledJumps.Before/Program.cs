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
var stopImport = false;

foreach(var file in files)
{
    Console.WriteLine($"Importing {file.Name}...");
    var skipFile = false;
    
    if (file.Header != "id;name;email")
    {
        Console.WriteLine($"Error: Invalid header in {file.Name}. Skipping file.");
        skipFile = true;
    }
    if(!skipFile)
    {        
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
                    stopImport = true; //add a flag to stop the import process
                    break;
                }

                continue;
            }

            imported++;
        }        
    }
    if (stopImport) //check the flag to break the outer loop
        break;
    
}

Console.WriteLine($"Imported {imported} rows, {badRows} bad rows.");

public record CsvFile(
    string Name,
    string Header,
    string[] Rows
);