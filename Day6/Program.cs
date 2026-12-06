// See https://aka.ms/new-console-template for more information

Dictionary<int, HashSet<int>> connections = new Dictionary<int, HashSet<int>>();

using (StreamReader file = File.OpenText("input.txt"))
{
    while (!file.EndOfStream)
    {
        var line = file.ReadLine().Split('-');
        var connection = (int.Parse(line[0]), line[1].Split(',').Select(x => int.Parse(x)).ToArray());
        if (!connections.ContainsKey(connection.Item1))
            connections[connection.Item1] = new HashSet<int>();
        foreach (var neighbour in connection.Item2)
        {
            if (!connections.ContainsKey(neighbour))
                connections[neighbour] = new HashSet<int>();
            connections[neighbour].Add(connection.Item1);
            connections[connection.Item1].Add(neighbour);
        }
    }
}

List<List<int>> grid = new List<List<int>>();
grid.Add(new List<int>());
// Find a corner (must have 2 connections)
var corner = connections.First(x => x.Value.Count == 2);
grid[0].Add(corner.Key);
var cur = corner.Value.First();
var prev = 0;
while (true)
{
    grid[0].Add(cur);
    // find until amount of neighbors is 3 and find the next node along the edge (but not the one we are coming from)
    var next = connections[cur].FirstOrDefault(x => connections[x].Count == 3 && x != prev);
    if (next == 0)
        break;
    prev = cur;
    cur = next;
}
// add corner to complete the first row
cur = connections[cur].First(x => connections[x].Count == 2 && x != grid[0][0]);
grid[0].Add(cur);
int i = 1;
while (connections.Count != grid[0].Count)
{
    grid.Add(new List<int>());
    foreach (var num in grid[i-1])
    {
        // Add neighbor that is above the previous row and remove the connections from previous row so that edges all have 3 neighbors
        // and corners 2
        grid[i].Add(connections[num].First(x => !grid[i-1].Contains(x)));
        var neighbors = connections[num];
        foreach (var neighbor in neighbors)
            connections[neighbor].Remove(num);
        connections.Remove(num);
    }
    i++;
}

Console.WriteLine($"Solution to part one: {grid[grid.Count / 2][grid.Count / 2]}");

// Find coordinates of anchors
int found = 0;
var one = (0, 0);
var two = (0, 0);
var year = (0, 0);
for (int j = 0; j < grid.Count; j++)
{
    for (int k = 0; k < grid[j].Count; k++)
    {
        if (grid[j][k] == 1)
        {
            one = (k, j);
            found++;
        }
        if (grid[j][k] == 2)
        {
            two = (k, j);
            found++;
        }
        if (grid[j][k] == 2026)
        {
            year = (k, j);
            found++;
        }
        
        if (found == 3)
            break;
    }
    if (found == 3)
        break;
}

// Do magic to determine how is the grid flipped or rotated on the coordinates and calculate coordinates of 2026
int xDif = two.Item1 - one.Item1;
int yDif = two.Item2 - one.Item2;

int cofX = 1;
int cofY = 1;

int x, y;
if (Math.Abs(xDif) == 29)
{
    if (xDif < 0)
        cofX = -1;
    if (yDif > 0) 
        cofY = -1;
    
    x = 47 + cofY * (year.Item2 - one.Item2);
    y = 30 + cofX * (year.Item1 - one.Item1);
}
else
{
    if (xDif > 0)
        cofX = -1;
    if (yDif < 0) 
        cofY = -1;
    
    x = 47 + cofX * (year.Item1 - one.Item1);
    y = 30 + cofY * (year.Item2 - one.Item2);
}
Console.WriteLine($"{x},{y}"); 