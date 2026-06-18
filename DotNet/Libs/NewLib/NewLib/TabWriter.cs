// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System.Diagnostics;
using System.Text;
using Lightning;

namespace NewLib;

public class TabWriter
{
    public int tab_suspend = 0;
    public int tabs = 0;
    
    public QuickList<object> tree = new QuickList<object>();

    protected QuickList<char> quoteChars = new QuickList<char>{'"'};
    
    public class Mark
    {
        public string value;
        public int Lines;
        public bool First;

        public Mark(string value)
        {
            this.value = value;
        }
    }
    
    public TabWriter()
    {

    }

    public string string_passthrough(string input) => input;

    public Func<string, string> tabsTransform = null;
    public virtual void DoTabs(StringBuilder B)
    {
        
        if (tab_suspend == 0)
        {
            int t = tabs;
            if (need_tabs && t > 0)
            {
                if (tabsTransform == null) tabsTransform = string_passthrough;
                StringBuilder b = new StringBuilder();
                _DoTabs(b);
                B.Append(tabsTransform(b.ToString()));
            }
        }
        need_tabs = false;
    }
    
    public void _Write(object text)
    {
        if (text is string)
        {
            StringBuilder b = null;
            
            string s = text as string;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];

                if (c == '\n')
                {
                    if (b != null)
                    {
                        tree.Add(b.ToString());
                        b = null;
                    }
                    
                    tree.Add(new Mark("NL"));
                }
                else
                {
                    if (b == null) b = new StringBuilder();
                    b.Append(c);
                }
            }
            
            if (b != null)
            {
                tree.Add(b.ToString());
                b = null;
            }
            
        } else if (text is char && (char) text=='\n')
        {
            tree.Add(new Mark("NL"));
        } else tree.Add(text);
    }

    public void Write(params object[] text)
    {
        foreach (object o in text) _Write(o);
    }

    public void WriteLine(params object[] text)
    {
        foreach (object o in text) _Write(o);
        NewLine();
    }

    
    public virtual void NewLine()
    {
        tree.Add(new Mark("NL"));
    }

    public virtual void scope_in(string symbol = null)
    {
        if (symbol != null) tree.Add(symbol);
        tree.Add(new Mark("+"));
    }

    public virtual void scope_out(string symbol = null)
    {
        tree.Add(new Mark("-"));
        if (symbol != null) tree.Add(symbol);
    }

    public virtual void ResumeTabs()
    {
        tree.Add(new Mark("t+"));
    }

    public virtual void SuspendTabs()
    {
        tree.Add(new Mark("t-"));
    }
    
    public bool need_tabs = false;

    public string tab_string = "    ";

    public virtual void _DoTabs(StringBuilder B)
    {
        int t = tabs;
        for (int i = 0; i < t; i++)
            B.Append(tab_string);
        need_tabs = false;
    }

    private bool did_new_line = false;
    private bool on_new_line = false;

    private bool softNL = false;

    public QuickList<QuickList<object>> capture_stack = new QuickList<QuickList<object>>();

    public bool inCapture => capture_stack.Tail != null;
    public virtual void do_mark(Mark M, StringBuilder B)
    {
        if (inCapture)
        {
            if (M.value == "+") capture_stack.Tail.Value.Add(capture_stack.Add(new QuickList<object>()).Value);
            if (M.value != "softNL") capture_stack.Tail.Value.Add(M);
        }
        
        if (M.value == "t+") tab_suspend--;
        else if (M.value == "t-") tab_suspend++;
        else if (M.value == "+")
        {
            //need_tabs = true;
            tabs++;
        }
        else if (M.value == "-") tabs--;
        else if (M.value == "softNL")
        {
            if (!on_new_line) softNL = true;
        }
        else if (M.value == "NL")
        {
            softNL = false;
            {
                if (!inCapture) B.Append('\n');
                
                need_tabs = true;
                on_new_line = true;
            }
        }
        
        if (inCapture)
        {
            if (M.value == "-") capture_stack.PopTail();
        }

    }

    public virtual void process(Object O, StringBuilder B)
    {
        if (O is TabWriter) 
        {
            process((O as TabWriter).tree, B);
        } else if (O is IEnumerable<object>)
        {
            foreach (object o in O as IEnumerable<object>)
            {
                process(o, B);
            }
        } else if (O is Mark)
        {
            do_mark(O as Mark, B);
        } else if (O is string)
        {
            string s = O as string;
            for (int i=0; i<s.Length; i++)
            {
                do_char(s[i], B);
            }
        } else if (O is char) do_char((char) O, B);
    }

    public virtual void Flush(StringBuilder B)
    {
        if (softNL && !on_new_line)
        {
            do_mark(new Mark("NL"), B);
        }
    }
    
    private bool escaped = false;
    private char? in_quote = null;

    public bool PreserveLeadingSpace = false;
    
    public virtual void do_char(char c, StringBuilder B)
    {
        if (in_quote != null)
        {
            if (c == '\\') escaped = true;
            else
            {
                if (!escaped && c == in_quote) in_quote = null;
                escaped = false;
            }

            if (inCapture) capture_stack.Tail.Value.Add(c);
            else B.Append(c);
        }
        else
        {
            if (c == '\n') 
                do_mark(new Mark("NL"), B);
            else
            {
                //if (c > ' ')
                

                //if (c == phcd ' && on_new_line) current_tabs++;
                
                if (quoteChars.Contains(c)) 
                    in_quote = c;
                
                if (!PreserveLeadingSpace && in_quote==null && ("\r\n \t".Contains(c) && on_new_line))
                {
                }
                else
                {
                    {
                        if (softNL && !on_new_line)
                        {
                            need_tabs = false;
                            do_mark(new Mark("NL"), B);
                        }
                        else softNL = false;
                    }
                    
                    if (PreserveLeadingSpace || !on_new_line || !"\r\n \t".Contains(c))
                    {
                        if (inCapture) capture_stack.Tail.Value.Add(c);
                        else
                        {
                            DoTabs(B);
                            B.Append(c);
                        }

                        on_new_line = false;
                    }
                }
            }
        }
    }
    
    public virtual string FinalString(int tabs = 0)
    {
        this.tabs = tabs;
        need_tabs = true;

        StringBuilder B = new StringBuilder();
        process(tree, B);
        
        Flush(B);
        
        return B.ToString();
    }
}

public class TreeWriter : TabWriter
{
    public override void _DoTabs(StringBuilder B)
    {
        AsciiBox.box box = AsciiBox.self.ch[1];
        /*new char[,]
        {
            { '╓', '─', '╖' },
            { '║', ' ', '║' },
            { '╙', '─', '╜' }
        };*/

        int i;
        int t = tabs;
        for (i = 0; i < t - 1; i++)
        {
            //if (R[i].Lines > R[i + 1].Lines)
            if (R[i].Lines > 0)
            {
                /* "│   "*/
                B.Append(box.hollow[1, 0]);
                B.Append("   ");

            }
            else B.Append("    ");

        }

        //if (i > 0)
        {
            //int V = R[i - 1].Lines - R[i].Lines; 

            if (R[i].Lines > 1)
            {
                //B.Append("├───");
                B.Append(box.full[1, 0]);
                for (int q = 0; q < 3; q++) B.Append(box.hollow[0, 1]);

            }
            else
            {
                //B.Append("└───");
                B.Append(box.hollow[2, 0]);
                for (int q = 0; q < 3; q++) B.Append(box.hollow[0, 1]);
            }
        }
    }

    public LIFO<Mark> R = new LIFO<Mark>();

    public override void do_mark(Mark M, StringBuilder B)
    {
        if (M.value == "+")
        {

            R.Add(M);
        }
        else if (M.value == "-") 
            R.PopTail();
        else if (M.value == "NL")
        {
            R.Tail.Value.Lines--;
            /*
            for (var c = R.NewCursor(); c; c.Advance())
            {
                c.Value.Lines--;
            }*/
        }


        base.do_mark(M, B);
    }

    public int SumNL(QuickList<object> tree)
    {
        if (tree.Head.Value is QuickList<object> qlo) return SumNL(qlo);

        QuickList<object>.Node cur = tree.Head;
        while (cur != null && !(cur.Value is Mark)) cur = cur.Next;
        Mark M = (Mark) cur.Value;

        M.First = true;
        M.Lines = 0;
        
        for (var c = tree.NewCursor(); c; c.Advance())
        {
            if (c.Current is Mark m && m.value == "NL") M.Lines++;
            if (c.Current is QuickList<object> ql) /*M.Lines += */ SumNL(ql);
        }

        return M.Lines;
    }
    
    public override string FinalString(int tabs = 0)
    {
        QuickList<object> cap = capture_stack.Add(new QuickList<object>()).Value;
        process(tree, null);
        Flush(null);

        //cap = cap.Head.Value as QuickList<object>;
        
        SumNL(cap);
        capture_stack.PopTail();

        
        tree = cap;
        
        return base.FinalString(tabs);
    }
}

public class CodeWriter : TabWriter
{
    public CodeWriter()
    {
        quoteChars = new QuickList<char>{'"', '\''};
    }

    public override void scope_in(string symbol = null)
    {
        if (symbol == null) symbol = "{\n";
        base.scope_in(symbol);
    }

    public override void scope_out(string symbol = null)
    {
        if (symbol == null) symbol = "}\n";
        base.scope_out(symbol);
    }
}