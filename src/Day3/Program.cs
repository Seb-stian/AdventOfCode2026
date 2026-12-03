using AOC.Shared;

const char Tree = '#';
Span2D<char> grid = Input.GetEmbeddedResourceGrid("input.txt");

int squares = CountSquares(grid), rotatedSquares = CountRotatedSquares(grid);
Console.WriteLine($"Squares: {squares}");
Console.WriteLine($"Rotated Squares: {rotatedSquares}");
Console.WriteLine($"Total Squares: {squares + rotatedSquares}");

static int CountSquares(Span2D<char> grid)
{
    int squares = 0;

    for (int y = 0; y < grid.Height - 1; y++)
    {
        for (int x = 0; x < grid.Width - 1; x++)
        {
            if (grid[x, y] != Tree)
            {
                continue;
            }

            int limit = Math.Min(grid.Width, x + grid.Height - y);
            for (int x2 = x + 1; x2 < limit; x2++)
            {
                if (grid[x2, y] != Tree)
                {
                    continue;
                }

                int distance = x2 - x;
                int y2 = y + distance;

                if (grid[x, y2] == Tree && grid[x2, y2] == Tree)
                {
                    squares++;
                }
            }
        }
    }

    return squares;
}

static int CountRotatedSquares(Span2D<char> grid)
{
    int squares = 0;

    for (int y = 0; y < grid.Height - 1; y++)
    {
        for (int x = 0; x < grid.Width - 1; x++)
        {
            if (grid[x, y] != Tree)
            {
                continue;
            }

            // Search subsquare starting at (x + 1, y + 1)
            for (int y2 = y + 1; y2 < grid.Height; y2++)
            {
                for (int x2 = x + 1; x2 < grid.Width; x2++)
                {
                    if (grid[x2, y2] != Tree)
                    {
                        continue;
                    }

                    int distanceX = x2 - x, distanceY = y2 - y;

                    int x3 = x - distanceY, y3 = y + distanceX;
                    int x4 = x3 + distanceX, y4 = y3 + distanceY;

                    if (x3 >= 0 && y4 < grid.Height && grid[x3, y3] == Tree && grid[x4, y4] == Tree)
                    {
                        squares++;
                    }
                }
            }
        }
    }

    return squares;
}
