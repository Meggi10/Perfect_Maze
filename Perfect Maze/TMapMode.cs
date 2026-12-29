using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perfect_maze
{
    public enum CellVisibility { Unexplored, Explored, Visible }
    public class TMapMode
    {
        private bool[,] DiscoveredCells;
        private bool[,] VisibleCells;
        private int r;
        private int n;
        private bool IsFogOfWarMode;
        public TMapMode(int n, int r, bool IsFogOfWarMode = false)
        {
            this.n = n;
            this.r = r;
            this.IsFogOfWarMode = IsFogOfWarMode;
            DiscoveredCells = new bool[n, n];
            VisibleCells = new bool[n, n];
        }
        public bool IsVisible(int x, int y)
        {
            if (IsFogOfWarMode)
                return VisibleCells[x, y];
            return DiscoveredCells[x, y];
        }
        public CellVisibility GetVisibility(int x, int y)
        {
            if (!IsFogOfWarMode)
                return DiscoveredCells[x, y] ? CellVisibility.Visible : CellVisibility.Unexplored;

            // Zwracamy Unexplored dla wszystkiego poza latarnią -> korytarze całkowicie znikają!
            return VisibleCells[x, y] ? CellVisibility.Visible : CellVisibility.Unexplored;
        }

        //public CellVisibility GetVisibility(int x, int y)
        //{
        //    if (!IsFogOfWarMode)
        //        return DiscoveredCells[x, y] ? CellVisibility.Visible : CellVisibility.Unexplored;
        //    if (VisibleCells[x, y])
        //        return CellVisibility.Visible;
        //    if (DiscoveredCells[x, y])
        //        return CellVisibility.Explored;
        //    return CellVisibility.Unexplored;
        //}

        public void RevealArea(int posX, int posY, TCell[,] cells)
        {
            if (IsFogOfWarMode)
                Array.Clear(VisibleCells, 0, VisibleCells.Length);
            int minX = Math.Max(0, posX - r);
            int maxX = Math.Min(n - 1, posX + r);
            int minY = Math.Max(0, posY - r);
            int maxY = Math.Min(n - 1, posY + r);
            for (int x = minX; x <= maxX; x++)
                for (int y = minY; y <= maxY; y++)
                {
                    int distSq = (x - posX) * (x - posX) + (y - posY) * (y - posY);
                    if (distSq > r * r)
                        continue;
                    if (HasLineOfSight(posX, posY, x, y, cells))
                    {
                        DiscoveredCells[x, y] = true;
                        if (IsFogOfWarMode)
                            VisibleCells[x, y] = true;
                    }
                }
        }
        private bool HasLineOfSight(int x0, int y0, int x1, int y1, TCell[,] cells)
        {
            var line = TAlgorithm.Bresenham(x0, y0, x1, y1);
            for (int i = 0; i < line.Count - 1; i++)
            {
                TCell current = cells[line[i].X, line[i].Y];
                TCell next = cells[line[i + 1].X, line[i + 1].Y];
                if (!current.Connected.Contains(next))
                    return false;
            }
            return true;
        }
    }
}
