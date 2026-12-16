string[] defaultRoles = ["User", "Admin"];
string[] rolesFromConfig = ["Finance"];

HashSet<string> refundRoles = [with(StringComparer.OrdinalIgnoreCase), .. defaultRoles, .. rolesFromConfig];

string[] tokenRoles = ["admin"];
// true if any of the tokenRoles is in refundRoles tokenRoles.Any(role => refundRoles.Contains(role))
var canRefund = tokenRoles.Any(refundRoles.Contains); //true because of using StringComparer.OrdinalIgnoreCase
Console.WriteLine($"Can refund: {canRefund}");

const int expectedRows = 50_000;
List<int> rows = [with(capacity: expectedRows), .. ReadRows(expectedRows)]; // [0,1,2,...,49999] set capacity to expectedRows
Console.WriteLine($"Rows {rows.Count}, capacity: {rows.Capacity}, wasted slots: {rows.Capacity - rows.Count}");  // capacity is set to expectedRows, so wasted slots: 0

static IEnumerable<int> ReadRows(int count)
{
    for (int i = 0; i < count; i++)
    {
        yield return i;
    }
}