
var ids = new SortedList<int, int>();

foreach (string id in File.ReadLines(@"./input.txt"))
{
	var intId = Int32.Parse(id);

	if (ids.ContainsKey(intId))
	{
		ids[intId]++;
	}
	else
	{
		ids.Add(intId, 1);
	}
}

var desc = ids.OrderByDescending(kv => kv.Value).ToList();
Console.WriteLine("Part 1: {0}", desc[0].Key * desc[1].Key * desc[2].Key);

var asc = ids.OrderBy(kv => kv.Value).ToList();
Console.WriteLine("Part 2: {0}", asc[0].Key * asc[1].Key * asc[2].Key);
