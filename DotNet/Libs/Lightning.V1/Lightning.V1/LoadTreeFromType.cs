// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;

namespace Lightning
{
    public class TreeFunction : Attribute
    {
    }

    public class LoadTreeFromType
    {
        public static Tree<String, Value> LoadTree<Value>
            (Type type, String Predicate)
        {
            MethodInfo[] mi = type.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

            Tree<String, Value> tree = new Tree<string, Value>();
            
            foreach (MethodInfo info in from var in mi
                                        where
                                            var.GetCustomAttributes(typeof(TreeFunction), true).Count() > 0 
                                            && var.ReturnType == typeof(Value)
                                            && var.Name.StartsWith(Predicate+"__")
                                        orderby var.Name select var)
            {
                String[] Root = info.Name.Split(new string[] { "__" }, StringSplitOptions.None);
                Tree<String, Value> t = tree;

                for (int i = 1; i < Root.Length; i++)
                {
                    t = t[Root[i]];
                }

                t.value = (Value)info.Invoke(null, null)!;
                
                
            }

            return tree;
        }
    }
}
