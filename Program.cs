// See https://aka.ms/new-console-template for more information

Color random = new Color(6, 34, 145);
Color expectedColor =  Color.GetOrange();

Console.WriteLine($"Red:{random.Red} Green:{random.Green} Blue:{random.Blue}");
Console.WriteLine($"Red:{expectedColor.Red} Green:{expectedColor.Green} Blue:{expectedColor.Blue}");

public class Color
{
    public byte Red { get; }
    public byte Green { get; }  
    public byte Blue { get; }   
   


    public Color (byte red, byte green, byte blue)
    {
        Red = red;
        Green = green;
        Blue = blue;
        
    }

    public static Color GetWhite() => new Color(255, 255, 255);
    public static Color GetBlack() => new Color(0, 0, 0);
    public static Color GetRed() => new Color(255, 0, 0);
    public static Color GetOrange() => new Color(255, 165, 0);
    public static Color GetYellow() => new Color(255, 255, 0);
    public static Color GetGreen() => new Color(0, 128, 0);
    public static Color GetBlue() => new Color(0, 0, 255);
    public static Color GetPurple() => new Color(128, 0, 128);

}
