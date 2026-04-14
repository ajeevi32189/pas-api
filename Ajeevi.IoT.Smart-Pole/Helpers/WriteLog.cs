using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Helpers
{
    public class WriteLog
    {
        public static void WriteLogs(string pMsg, [CallerFilePath] string file = "",
                            [CallerMemberName] string member = "",
                            [CallerLineNumber] int line = 0)
        {


            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/trace.txt");
            StreamWriter? sw = null;
            if (File.Exists(filePath) == false)
            {
                // Create a file to write to.
                sw = File.CreateText(filePath);
                sw.WriteLine(" ---------- Begin ------------");
                sw.Flush();
                sw.Close();
            }
            try
            {
                sw = File.AppendText(filePath);
                sw.WriteLine(string.Format("{0:dd-MMM-yyyy, hh:mm:ss tt} - On {2} In {3} At Line No. {4} -> {1} ", DateTime.Now, pMsg, Path.GetFileName(file), member, line));
                //sw.WriteLine(string.Format("{0} -> {1}({2}) -> ", Path.GetFileName(file), member, line));
                sw.Flush();
                sw.Close();
            }
            catch (Exception Ex)
            {
                throw new Exception("ERROR: write log: " + Ex.Message.ToString(), Ex);
            }
        }


        public static string LogLocation(
                            [CallerFilePath] string file = "",
                            [CallerMemberName] string member = "",
                            [CallerLineNumber] int line = 0)
        {
            try
            {
                return string.Format("{0} -> {1}({2}) -> ", Path.GetFileName(file), member, line);
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }
        }
    }
}
