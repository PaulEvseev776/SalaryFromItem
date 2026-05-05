using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace CalculatingSalary.Statics
{
    public static class FilesSettings
    {
        private static string xsltFileName = "";
        private static string inFileName = "";
        private static string outFileName = "";

        public static string XsltFileName 
        { 
            get 
            { 
                if (string.IsNullOrEmpty(xsltFileName))
                {
                    MessageBox.Show("Задайте xslt-файл");
                    OpenFileDialog openFileDialog = new();
                    openFileDialog.Filter = "xslt-file (*.xslt)|*.xslt";

                    if (openFileDialog.ShowDialog() == true)
                    {
                        xsltFileName = openFileDialog.FileName;
                    }
                }
                
                return xsltFileName; 
            } 
        }

        public static string InFileName
        {
            get
            {
                if (string.IsNullOrEmpty(inFileName))
                {
                    MessageBox.Show("Задайте входной xml-файл");
                    OpenFileDialog openFileDialog = new();
                    openFileDialog.Filter = "входной xml-file (*.xml)|*.xml";

                    if (openFileDialog.ShowDialog() == true)
                    {
                        inFileName = openFileDialog.FileName;
                    }
                }

                return inFileName;
            }
        }

        public static string OutFileName
        {
            get
            {
                if (string.IsNullOrEmpty(outFileName))
                {
                    MessageBox.Show("Задайте выходной xml-файл");
                    SaveFileDialog saveFileDialog = new();
                    saveFileDialog.Filter = "выходной xml-file (*.xml)|*.xml";

                    if (saveFileDialog.ShowDialog() == true)
                    {
                        outFileName = saveFileDialog.FileName;
                    }
                }

                return outFileName;
            }
        }

        public static void Clear()
        {
            xsltFileName = "";
            inFileName = "";
            outFileName = "";
        }
    }
}
