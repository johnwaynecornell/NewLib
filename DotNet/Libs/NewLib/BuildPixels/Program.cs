// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Diagnostics;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Text;

namespace BuildPixels
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Program P = new Program();
            P.main(args);
        }

        private string Template;
        
        String[] widths = new[] {"byte", "ushort", "double", "float"};
        String[] formats = new[] {"rgb", "bgr", "argb", "abgr", "rgba", "rgbla", "bgra", "lum"};
        String[] f2 = new[] {"rgb", "rgb", "rgba", "rgba", "rgba", "rgbla", "rgba","lum"};

        public void main(string[] args)
        {
            StreamReader R = new StreamReader("pixel.template");
            Template = R.ReadToEnd();
            R.Close();
            
            foreach (String w in widths)
            {
                for (int i=0; i<formats.Length; i++)
                {
                    String f = formats[i];
                    Process(f, f2[i], w, f.Contains("a"), f.Contains("la") , !w.Equals("byte"));
                }
            }
        }

        public string high(string width)
        {
            if (width.Equals("byte")) return "0xFF";
            if (width.Equals("ushort")) return "0xFFFF";
            return "1";
        }

        public bool isFloat(string width)
        {
            if (width.Equals("byte") || width.Equals("ushort")) return false;
            return true;
        }

        public String nameof(String format, String width)
        {
            string c = width.Substring(0, 1);
            if (c == "u") c = width.Substring(1, 1);
            
            return format + "_" + c;
        }
        
        public void Process(String lformat, String format, String width, bool hasAlpha, bool hasLum, bool isFloat)
        {
            
            // take the Name from the first charachter of the last id in width
            String Name = nameof(lformat, width);
            
            string s = Template.Replace("{NAME}", Name).Replace("{width}",width);

            if (width.Equals("byte"))
            {
                s = s.Replace("{random}", "rand.Next(0x100)");
                s = s.Replace("{High}", "0xFF");
                s = s.Replace("{width2}", "int");
            }
            else if (width.Equals("ushort"))
            {
                s = s.Replace("{random}", "rand.Next(0x10000)");
                s = s.Replace("{High}", "0xFFFF");
                s = s.Replace("{width2}", "int");
                
            } else 
            {
                s = s.Replace("{random}", "rand.NextDouble()");
                s = s.Replace("{High}", "1");
                s = s.Replace("{width2}", width);
            }

            s = Filter(s, "{lumin}", "{/lumin}", hasLum);
            s = Filter(s, "{alpha}", "{/alpha}", hasAlpha);
            s = Filter(s, "{float}", "{/float}", isFloat);

            bool lum = format.Equals("lum");
            
            s = Filter(s, "{nolum}", "{/nolum}", !lum);
            s = Filter(s, "{lum}", "{/lum}", lum);

            s = Expand(s, "{L}", "{/L}", lformat);
            s = Expand(s, "{X}", "{/X}", format);

            string f3 = format.IndexOf("a") != -1 ? format.Remove(format.IndexOf("a"), 1) : format;
            
            s = Expand(s, "{x}", "{/x}", f3);

            s = DoCasts(s, lformat, width, hasAlpha, hasLum, isFloat);
            
            StreamWriter W = new StreamWriter(Name+".cs");
            W.Write(s);
            W.Close();
        }

        public bool hasAlpha(String format)
        {
            return format.Contains("a");
        }
        
        public bool _hasLum(String format)
        {
            return format.Contains("la");
        }

        
        public string DoCasts(string s, String format, String width, bool alpha, bool hasLum, bool flt)
        {
            int ii;
            for (ii=0; ii<widths.Length; ii++)
                if (widths[ii].Equals(width))
                    break;

            bool lum = format.Equals("lum");
            
            StringBuilder B = new StringBuilder();

            for (int wi=0; wi<widths.Length; wi++)
            {
                String w = widths[wi];
                for (int i=0; i<formats.Length; i++)
                {
                    String f = formats[i];
                    bool l = f.Equals("lum");

                    if (!(wi == ii && format.Equals(f)))
                    {
                        String n = nameof(f, w);
                        String Self = nameof(format, width);
                        
                        bool ex = wi < ii || (alpha && !hasAlpha(f));

                        B.AppendLine("public static " + (ex ? "explicit" : "implicit") + " operator " + n + "(" + Self + " q)");
                        B.AppendLine("{");

                        String S = "";
                        
                        String h1 = high(w);
                        String h2 = high(width);

                        if (!(l || lum))
                        {
                            bool first = true;

                            String target = "rgb";
                            if (hasLum && _hasLum(f)) target += "l";
                            
                            bool toLum = !hasLum && _hasLum(f);

                            if (toLum)
                            {
                                //B.AppendLine("\t"+Self+" Q=q.Normal;");
                                B.AppendLine("\tdouble L=q.d;");
                                target += "l";
                            }
                            
                            if (alpha && hasAlpha(f)) target += "a";

                            foreach (char channel in target)
                            {
                                if (!first) S += ", ";
                                first = false;

                                String conv;

                                if (h1.Equals(h2)) conv = "";
                                else conv = " * " + h1 + " / " + (isFloat(w) ? "(" + w + ")" : "") + h2;

                                if (hasLum && !_hasLum(f))
                                {
                                    conv = " * q.l /" + h2 + conv;
                                }

                                String T = "q";

                                if (toLum)
                                {
                                    if (channel != 'l')
                                    {
                                        S += "(" + w + ")((q." + channel.ToString() +" / L)" + conv + ")";
                                    }
                                    else S += "("+w+")((L/Sqrt3)" + conv + ")";
                                }
                                else S += "(" + w + ")(q." + channel.ToString() + conv + ")";
                            }
                        } else if (l && lum)
                        {
                            String conv;

                            if (h1.Equals(h2)) conv = "";
                            else conv = " * " + h1 + " / " + (isFloat(w) ? "(" + w + ")" : "") + h2;

                            S += "(" + w + ")(q.v" + conv + ")";
                        }
                        else if (l)
                        {
                            String conv;

                            if (h1.Equals(h2)) conv = "";
                            else conv = " * " + h1 + " / " + (isFloat(w) ? "(" + w + ")" : "") + h2;

                            S += "(" + w + ")(q.d / "+nameof(format,width)+".Sqrt3" + conv + ")";
                        }
                        else
                        {
                            String conv;

                            if (h1.Equals(h2)) conv = "";
                            else conv = " * " + h1 + " / " + (isFloat(w) ? "(" + w + ")" : "") + h2;

                            B.AppendLine(w + " val = (" + w + ") (q.v" + conv+");");
                            
                            bool first = true;
                            foreach (char channel in "rgb")
                            {
                                if (!first) S += ", ";
                                first = false;
                                
                                S += "val";
                            }
                        }

                        B.AppendLine("\treturn new " + n + "(" + S + ");");
                        
                        B.AppendLine("}");

                    }
                    
                }
            }
            
            s = s.Replace("{casts}", B.ToString());
            return s;
        }

        public String Filter(String s, string tag, string endtag, bool keep)
        {
            int i;
            do
            {
                i = s.IndexOf(tag);

                if (i != -1)
                {
                    string _s = s.Substring(0, i);
                    string _x = s.Substring(i+tag.Length);

                    int i2 = _x.IndexOf(endtag);

                    string _s2 = _x.Substring(i2 + endtag.Length);
                    _x = _x.Substring(0, i2);

                    if (!keep) _x = "";
                    
                    s = _s + _x+ _s2;
                }
            } while (i != -1);

            return s;
        }
        
        public String Expand(String s, String tag, String endtag, String format)
        {

            if (format.Equals("lum")) format = "v";
            
            int i;
            do
            {
                i = s.IndexOf(tag);

                if (i != -1)
                {
                    string _s = s.Substring(0, i);
                    string _x = s.Substring(i + tag.Length);

                    int i2 = _x.IndexOf(endtag);

                    string _s2 = _x.Substring(i2 + endtag.Length);
                    _x = _x.Substring(0, i2);

                    String _xt="";
                    
                    foreach (char c in format)
                    {
                        String _x2 = _x.Replace("{chan}", c.ToString());
                        _xt += _x2;
                    }

                    int q = _xt.IndexOf("{comma}");
                    if (q != -1) _xt = _xt.Substring(0, q) + _xt.Substring(q + 7);

                    _xt = _xt.Replace("{comma}", ",");
                    
                    s = _s + _xt+ _s2;
                }
            } while (i != -1);

            return s;
        }
    }
}