using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_struct_vs_class_enum_nullable
{
    internal struct File
    {
        public FileAccess Permissions;

        public bool CanRead()
        {
            return (Permissions & FileAccess.Read) == FileAccess.Read;
        }

        public bool CanWrite()
        {
            return (Permissions & FileAccess.Write) == FileAccess.Write;
        }
    }
}
