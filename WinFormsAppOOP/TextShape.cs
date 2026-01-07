using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsAppOOP
{
    internal class TextShape
    {
        
        public double width { get; set; }
        public double height { get; set; }
        public string letter { get; set; }
        public string result { get; set; }

        public TextShape(double Width, double Height)
        {
            this.letter = "A";
            this.width = Width;   
            this.height = Height; 
            this.result = "";
        }

        public void DrawTriangle()
        {
            this.result = ""; 
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    this.result += letter;
                }
                this.result += Environment.NewLine;
            }
        }

        public void DrawRectangle()
        {
            this.result = "";
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++) 
                {
                    this.result += letter;
                }
                this.result += Environment.NewLine;
            }
        }
    }
}