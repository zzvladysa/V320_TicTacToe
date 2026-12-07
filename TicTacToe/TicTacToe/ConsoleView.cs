

namespace TicTacToe
{
    public class ConsoleView
    {
        public void DrawBoard(Board board)
        {
            Console.WriteLine("┌───┬───┬───┐");
            Console.WriteLine($"│ {board.GetCell(1)} │ {board.GetCell(2)} │ {board.GetCell(3)} │");
            Console.WriteLine("├───┼───┼───┤");
            Console.WriteLine($"│ {board.GetCell(4)} │ {board.GetCell(5)} │ {board.GetCell(6)} │");
            Console.WriteLine("├───┼───┼───┤");
            Console.WriteLine($"│ {board.GetCell(7)} │ {board.GetCell(8)} │ {board.GetCell(9)} │");
            Console.WriteLine("└───┴───┴───┘");
        }

        private string GetCellText(Board board, int cell)
        {
            Mark cellValue = board.GetCell(cell);
            if (cellValue == Mark.Empty)
            {
                return cell.ToString();
            }

            return cellValue.ToString();

        }
        private void drawRow( Board board, int start)
        {
            string leftCell = GetCellText(board, start);
            string middleCell = GetCellText(board, start + 1);
            string rightCell = GetCellText(board, start + 2);

            Console.WriteLine($"│ {leftCell} │ {middleCell} │ {rightCell} │");
        }
    }
}