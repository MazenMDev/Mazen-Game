using System;
using System.Collections.Generic;
using System.Text;

namespace MazeGame.Models {
    public class GridModel {
        public int Size { get; private set; }
        public CellType[,] Cells { get; private set; }
        public (int Row, int Col)? Start { get; private set; }
        public List<(int Row, int Col)> Goals { get; } = new();

        public GridModel(int size) {
            Size = size;
            Cells = new CellType[size, size];
        }

        public void ToggleWall(int row, int col) {
            if (Cells[row, col] == CellType.Empty) {
                Cells[row, col] = CellType.Wall;
            }
            else if (Cells[row, col] == CellType.Wall) {
                Cells[row, col] = CellType.Empty;
            }
        }
        public void SetStart(int row, int col) {
            if (Cells[row, col] == CellType.Wall || Cells[row, col] == CellType.Goal) return;

            if (Start != null) {
                var old = Start.Value;
                Cells[old.Row, old.Col] = CellType.Empty;
            }

            Cells[row, col] = CellType.Start;
            Start = (row, col);
        }

        public void ToggleGoal(int row, int col) {
            if (Cells[row, col] == CellType.Goal) {
                Cells[row, col] = CellType.Empty;
                Goals.Remove((row, col));
            }
            else if (Cells[row, col] == CellType.Empty) {
                Cells[row, col] = CellType.Goal;
                Goals.Add((row, col));
            }
        }

        public void Erase(int row, int col) {
            if (Cells[row, col] == CellType.Start) Start = null;
            else if (Cells[row, col] == CellType.Goal) Goals.Remove((row, col));

            Cells[row, col] = CellType.Empty;
        }
    } 
} 
