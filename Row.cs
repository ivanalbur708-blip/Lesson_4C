using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson_4C
{
    internal class Row
    {
        private object[] row;

        public Row(params object[] objects)
        {
            row = objects;
        }

        public object this[int index]
        {
            get { return row[index]; }
            set { row[index] = value; }
        }

      
    }
}
