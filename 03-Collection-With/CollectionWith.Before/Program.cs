string[] defaultRoles = ["User", "Admin"]; 
string[] rolesFromConfig = ["Finance"];

HashSet<string> refundRoles = [..defaultRoles, ..rolesFromConfig];

string[] tokenRoles = ["admin"];
// true if any of the tokenRoles is in refundRoles tokenRoles.Any(role => refundRoles.Contains(role))
var canRefund = tokenRoles.Any(refundRoles.Contains); //false Admin != admin
Console.WriteLine($"Can refund: {canRefund}");

const int expectedRows = 50_000;
List<int> rows = [.. ReadRows(expectedRows)]; // [0,1,2,...,49999]
Console.WriteLine($"Rows {rows.Count}, capacity: {rows.Capacity}, wasted slots: {rows.Capacity - rows.Count}"); // capacity is set to 65_536, so wasted slots: 15_536

static IEnumerable<int> ReadRows(int count)
{
    for (int i = 0; i < count; i++)
    {
        yield return i;
    }
}