using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Navegación_Interna_con_Retroceso.Navigation
{
    public class LinkedStack
    {
        private StackNode top;

        public void Push(Section value)
        {
            var newNode = new StackNode(value);
            newNode.Next = top;
            top = newNode;
        }

        public Section Pop()
        {
            if (top == null)
                return null;

            var value = top.Data;
            top = top.Next;
            return value;
        }

        public Section Peek()
        {
            return top?.Data;
        }

        public bool IsEmpty => top == null;
    }

}
