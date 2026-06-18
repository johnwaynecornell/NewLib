namespace NewLib;

public class AsciiBox
{
    public static AsciiBox self = new AsciiBox();

    public struct box
    {
        public char[,] hollow;
        public char[,] full;

        public box(char[,] hollow, char[,] full)
        {
            this.hollow = hollow;
            this.full = full;
        }
    }

    public char GetAt(int lines, int fullness, int x, int y)
    {
        x++; y++; // Adjust to correct index range

        box b = ch[lines];
        char[,] set = fullness == 1 ? b.full : b.hollow;
        return set[y, x];
    }

    public box[] ch = new box[]
    {
        // Light Box
        new box
        (
            new char[,]
            {
                { '┌', '─', '┐' },
                { '│', ' ', '│' },
                { '└', '─', '┘' }
            },
            new char[,]
            {
                { '┌', '┬', '┐' },
                { '├', '┼', '┤' },
                { '└', '┴', '┘' }
            }
        ), 
        
        // Heavy Box
        new box
        (
            new char[,]
            {
                { '╔', '═', '╗' },
                { '║', ' ', '║' },
                { '╚', '═', '╝' }
            },
            new char[,]
            {
                { '╔', '╦', '╗' },
                { '╠', '╬', '╣' },
                { '╚', '╩', '╝' }
            }
        ),
        // Mixed Borders A
        new box
        (
            new char[,]
            {
                { '╓', '─', '╖' },
                { '║', ' ', '║' },
                { '╙', '─', '╜' }
            },
            new char[,]
            {
                { '╓', '╥', '╖' },
                { '╟', '╫', '╢' },
                { '╙', '╨', '╜' }
            }),
            // Mixed Borders B
            new box
            (
                new char[,]
                {
                    { '╒', '═', '╕' },
                    { '│', ' ', '│' },
                    { '╘', '═', '╛' }
                },
                new char[,]
                {
                    { '╒', '╤', '╕' }, // '╤' = Double horizontal, single vertical split
                    { '╞', '╪', '╡' }, // '╞' = Left double junction, '╡' = Right double junction
                    { '╘', '╧', '╛' }  // '╧' = Double horizontal bottom split
                }
            )
    };
    
    public static char[][,] corners = new char[][,] {
        new char [2,2]{ 
            { '⌜', '⌝' },
            { '⌞', '⌟' }}, 
        
        new char [2,2]{
            { '◢', '◣' },
            { '◥', '◤' }
        }, 
    };
}