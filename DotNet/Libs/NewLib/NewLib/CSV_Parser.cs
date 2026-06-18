// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace NewLib
{
    public class CSV_Parser
    {
        /*
             public static void loadData()
            {
                StreamReader R = new StreamReader("/home/jwc/src/MONO/Covid-by-county/covid-19-data/us-counties.csv");
                CSV_Parser par = new CSV_Parser(R);
                dta = par.Parse<CountyData>();
            }
         */
        
        
        public System.IO.StreamReader In;

        public CSV_Parser(System.IO.StreamReader In)
        {
            this.In = In;
        }

        public delegate Object parseDelegate(List<String> P);
        
        public Dictionary<Type, parseDelegate> parsers = new Dictionary<Type, parseDelegate>();

        public parseDelegate getParser(Type T)
        {
            parseDelegate d;
            
            if (!parsers.TryGetValue(T, out d))
            {
                ConstructorInfo con = T.GetConstructor(new Type[] { });
                FieldInfo[] fields = T.GetFields();

                DynamicMethod dm = new DynamicMethod("parse", typeof(object), new Type[]{typeof(List<String>)});

                ILGenerator gen = dm.GetILGenerator();
                dm.InitLocals = false;

                LocalBuilder O = gen.DeclareLocal(T);
                
                gen.Emit(OpCodes.Newobj, con);
                gen.Emit(OpCodes.Stloc, O);

                LocalBuilder S = gen.DeclareLocal(typeof(String));

                MethodInfo listRead = typeof(List<String>).GetMethod("get_Item");
                MethodInfo equals = typeof(String).GetMethod("Equals", new Type[]{typeof(String)});
                
                for (int i = 0; i < fields.Length; i++)
                {
                    FieldInfo F = fields[i];
                    
                    gen.Emit(OpCodes.Ldarg_0);
                    gen.Emit(OpCodes.Ldc_I4, i);
                    gen.Emit(OpCodes.Callvirt, listRead);
                    gen.Emit(OpCodes.Stloc, S);

                    Label skip = gen.DefineLabel();
                    gen.Emit(OpCodes.Ldloc, S);
                    gen.Emit(OpCodes.Ldstr, "");
                    gen.Emit(OpCodes.Callvirt, equals);
                    gen.Emit(OpCodes.Brtrue, skip);

                    MethodInfo mi = F.FieldType.GetMethod("Parse", BindingFlags.Static | BindingFlags.Public, null,
                        new Type[] {typeof(String)}, new ParameterModifier[]{new ParameterModifier()});

                    gen.Emit(OpCodes.Ldloc, O);
                    gen.Emit(OpCodes.Ldloc, S);
                    if (mi != null) gen.Emit(OpCodes.Call, mi);
                    gen.Emit(OpCodes.Stfld, fields[i]);
                    
                    gen.MarkLabel(skip);

                    /*
                    FieldInfo f = fields[i];
            
                    if (T == typeof(String)) return In;
            MethodInfo mi = T.GetMethod("Parse", BindingFlags.Static | BindingFlags.Public, null,
                new Type[] {typeof(String)}, new ParameterModifier[]{new ParameterModifier()});

            if (In.Equals("")) return null;
            
            return mi.Invoke(null, new object[]{In});
            
                    object v = parse(f.FieldType, vals[i]);
                    if (v != null) f.SetValue(O, v);
                    */
                }
                
                
                
                gen.Emit(OpCodes.Ldloc, O);
                gen.Emit(OpCodes.Ret);
                /*
                for (int i = 0; i < fields.Length; i++)
                {
                    FieldInfo f = fields[i];
                    object v = parse(f.FieldType, vals[i]);
                    if (v != null) f.SetValue(O, v);
                }*/

                d = (parseDelegate) dm.CreateDelegate(typeof(parseDelegate));
                parsers[T] = d;
            }

            return d;
        }
        
        public List<T> Parse<T>()
        {
            In.ReadLine();
            
            bool c;

            String S;

            List<T> R = new List<T>();

            parseDelegate pd = getParser(typeof(T));
            
            while ((S = In.ReadLine()) != null)
            {
                List<String> vals = split(S);
                R.Add((T)pd(vals));

            }

            return R;
        }

        public object parse(Type T, String In)
        {
            if (T == typeof(String)) return In;
            MethodInfo mi = T.GetMethod("Parse", BindingFlags.Static | BindingFlags.Public, null,
                new Type[] {typeof(String)}, new ParameterModifier[]{new ParameterModifier()});

            if (In.Equals("")) return null;
            
            return mi.Invoke(null, new object[]{In});
        }

        public List<String> split(String In)
        {
            List<String> Ret = new List<string>();
            
            StringBuilder B = new StringBuilder();

            int p = 0;
            bool InQuote = false;
            
            while (p < In.Length)
            {
                char C = In[p];

                if (C == ',' && !InQuote)
                {
                    Ret.Add(B.ToString().Trim());
                    B = new StringBuilder();
                }
                else
                {
                    if (C == '"') InQuote = !InQuote;
                    B.Append(C);
                }

                p++;
            }

            Ret.Add(B.ToString().Trim());

            return Ret;
        }
    }
}