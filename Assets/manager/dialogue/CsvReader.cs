using System.Collections.Generic;
using System.Text;

// Splits CSV text into rows of cells. Follows the same rules as Excel:
// a cell with a comma, a quote or a new line is written in quotes, and "" inside quotes means one quote.
public static class CsvReader
{
    public class Row
    {
        public int line;                // line in the file, for error messages
        public List<string> cells = new List<string>();
    }

    // Empty lines are left out
    public static List<Row> Read(string text)
    {
        List<Row> rows = new List<Row>();
        StringBuilder cell = new StringBuilder();
        bool inQuotes = false;
        int line = 1;
        Row row = new Row { line = 1 };

        void EndCell()
        {
            row.cells.Add(cell.ToString());
            cell.Clear();
        }
        void EndRow()
        {
            EndCell();
            if (row.cells.Exists(c => c.Trim() != "")) rows.Add(row);
            row = new Row { line = line };
        }

        text = text.TrimStart('\uFEFF').Replace("\r\n", "\n").Replace('\r', '\n');   // Excel adds an invisible mark (BOM)
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '\n') line++;

            if (inQuotes)
            {
                if (c != '"') cell.Append(c);
                else if (i + 1 < text.Length && text[i + 1] == '"')
                {
                    cell.Append('"');
                    i++;
                }
                else inQuotes = false;
            }
            else if (c == '"' && cell.Length == 0) inQuotes = true;
            else if (c == ',') EndCell();
            else if (c == '\n') EndRow();
            else cell.Append(c);
        }
        if (inQuotes) throw new System.Exception($"the quote (\") that opens in line {row.line} is never closed");
        EndRow();
        return rows;
    }
}
