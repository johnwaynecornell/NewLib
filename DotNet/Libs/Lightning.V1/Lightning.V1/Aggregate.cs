// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;

namespace Lightning
{
    public class Prop
    {
        public String? Identifier;
        public bool get;
        public bool set;
    }

    public interface IAggregate
    {
        IEnumerable<Prop> Properties
        {
            get;
        }

        bool A_Avail(String Identifier);

        bool A_PropIO(IAggregation? self, int MyPlace, bool ForeOrAft, bool SetOrGet, String Identifier, ref Object? Value);
        bool A_Event(IAggregation? self, int MyPlace, bool ForeOrAft, String Identifier, List<Object> Parameters);
    }

    public interface IAggregation : IAggregate, IList<IAggregate>
    {
        bool A_Pass(int MyPlace, bool ForeOrAft, bool SetOrGet, String Identifier, ref Object? Value);
    }

    public interface IAggregates
    {
        IEnumerable<IAggregation> MultiPlex();
    }

    public class Aggregation : List<IAggregate> , IAggregation
    {
        #region IAggregate Members

        public List<Prop> Properties = new List<Prop>();
        
        IEnumerable<Prop> IAggregate.Properties
        {
            get { return Properties; }
        }

        public bool A_Avail(string Identifier)
        {
            foreach (IAggregate ia in this) if (ia.A_Avail(Identifier)) return true;
            return false;
        }

        public virtual bool A_PropIO(IAggregation? self, int MyPlace, bool ForeOrAft, bool SetOrGet, string Identifier, ref object? Value)
        {
            for (int I = 0; I < Count; I++) if (this[I].A_PropIO(this, I, true, SetOrGet, Identifier, ref Value)) break;
            for (int I = Count - 1; I >= 0; I--) if (this[I].A_PropIO(this, I, false, SetOrGet, Identifier, ref Value)) break;
            return false;
        }

        public virtual bool A_Pass(int Place, bool ForeOrAft, bool SetOrGet, string Identifier, ref object? Value)
        {
            int i = Place;
            
            do
            {
                i += (ForeOrAft ? 1 : -1);
                if (!(i >= 0 && i <Count)) break;
                if (this[i].A_PropIO(this, i, SetOrGet, ForeOrAft, Identifier, ref Value)) return true;

            } while (true);

            return false;
        }

        public bool A_Event(IAggregation? self, int MyPlace, bool ForeOrAft, String Identifier, List<Object> Parameters)
        {
            for (int I = 0; I < Count; I++) if (this[I].A_Event(this, I, true, Identifier, Parameters)) break;
            for (int I = Count - 1; I >= 0; I--) if (this[I].A_Event(this, I, false, Identifier, Parameters)) break;
            return false;
        }

        #endregion

        
		
		public static T? GetValue<T> (IAggregation A, String Name)
		{
			Object? Value = null;
			if (A.A_PropIO(null, 0 , false, false, Name, ref Value)==false)
			{
				//throw gcnew System::Exception("Value not found");
			}
			return (T?) Value;
		}

    }
}
