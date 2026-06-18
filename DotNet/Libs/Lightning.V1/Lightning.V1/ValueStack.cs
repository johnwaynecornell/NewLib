// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
namespace Lightning
{
    public class ValueStack<T> : QuickList<T>
    {
        public static implicit operator T?(ValueStack<T> stack)
        {
            return stack.Head != null ? stack.Head.Value : default(T);
        }

        public virtual QuickList<T>.Node? Enter(T Value)
        {
            return AddHead(Value);
        }

        public virtual QuickList<T>.Node? Leave()
        {
            QuickList<T>.Node? R = Head;
            PopHead();
            return R;
        }
        
        public T Value => Head != null ? Head.Value : default(T);
    }
}