using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LV2_RPPOON
{
    public class FileLogger : ILogger
    {
        private string filePath;
        public FileLogger(string filePath)
        {
            this.filePath = filePath;
        }

        public void Log(ILogable data)
        {
            using (System.IO.StreamWriter writer =
                   new System.IO.StreamWriter(filePath, true
                   ))
            {
                writer.WriteLine(data.GetStringRepresentation());
            }
        }
    }
}
