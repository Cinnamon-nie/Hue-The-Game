using UnityEngine;
using System.Collections.Generic;

public enum ColorWheelLevel
{
    Level1_RYB = 3, 
    Level2_6Colors = 6,
    Level3_12Colors = 12
}

public enum GameColor
{
    Colorless = -1,
    Red = 0,          
    PurpleRed = 1,    
    Purple = 2,      
    BluePurple = 3,  
    Blue = 4,         
    GreenBlue = 5,    
    Green = 6,        
    YellowGreen = 7,  
    Yellow = 8,       
    OrangeYellow = 9, 
    Orange = 10,      
    RedOrange = 11    
}

public static class ColorLogic
{
    private static readonly Dictionary<GameColor, string> HexColors = new Dictionary<GameColor, string>()
    {
        { GameColor.Colorless,    "#FFFFFF" }, 
        { GameColor.Red,          "#FF0000" },
        { GameColor.Yellow,       "#F6F601" },
        { GameColor.Blue,         "#0A53A8" },
        { GameColor.Orange,       "#FF9500" },
        { GameColor.Green,        "#11734B" },
        { GameColor.Purple,       "#5A3286" }, 
        { GameColor.RedOrange,    "#EA390B" },
        { GameColor.OrangeYellow, "#FFBB18" },
        { GameColor.YellowGreen,  "#BBE80E" },
        { GameColor.GreenBlue,    "#1AB58E" }, 
        { GameColor.BluePurple,   "#604FD6" },
        { GameColor.PurpleRed,    "#BA1583" }
    };

    public static Color GetColorValue(GameColor gameColor)
    {
        if (HexColors.TryGetValue(gameColor, out string hex))
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color parsedColor))
            {
                return parsedColor;
            }
        }
        return Color.black;
    }

    private static int GetIndexInWheel(GameColor color, ColorWheelLevel level)
    {
        if (color == GameColor.Colorless) return -1;

        if (level == ColorWheelLevel.Level3_12Colors)
        {
            return (int)color; 
        }
        else if (level == ColorWheelLevel.Level2_6Colors)
        {
            switch (color)
            {
                case GameColor.Red: return 0;
                case GameColor.Purple: return 1;
                case GameColor.Blue: return 2;
                case GameColor.Green: return 3;
                case GameColor.Yellow: return 4;
                case GameColor.Orange: return 5;
                default: return -1;
            }
        }
        else 
        {
            switch (color)
            {
                case GameColor.Red: return 0;
                case GameColor.Blue: return 1;
                case GameColor.Yellow: return 2;
                default: return -1;
            }
        }
    }

    private static GameColor GetColorFromIndex(int index, ColorWheelLevel level)
    {
        if (index < 0) return GameColor.Colorless;

        if (level == ColorWheelLevel.Level3_12Colors)
        {
            return (GameColor)index;
        }
        else if (level == ColorWheelLevel.Level2_6Colors)
        {
            switch (index)
            {
                case 0: return GameColor.Red;
                case 1: return GameColor.Purple;
                case 2: return GameColor.Blue;
                case 3: return GameColor.Green;
                case 4: return GameColor.Yellow;
                case 5: return GameColor.Orange;
            }
        }
        else 
        {
            switch (index)
            {
                case 0: return GameColor.Red;
                case 1: return GameColor.Blue;
                case 2: return GameColor.Yellow;
            }
        }
        return GameColor.Colorless;
    }

    public static GameColor getOppositeColor(GameColor color, ColorWheelLevel level) //for mirror
    {
        if(color == GameColor.Colorless || level == ColorWheelLevel.Level1_RYB) return color;

        int N = (int)level;
        int currentIndex = GetIndexInWheel(color, level);
        if(currentIndex == -1) return color;

        int oppositeIndex = (currentIndex + N/2) % N;
        return GetColorFromIndex(oppositeIndex, level);
    }


    public static GameColor Mix(GameColor colorA, GameColor colorB, ColorWheelLevel level)
    {
        if (colorA == GameColor.Colorless) return colorB;
        if (colorB == GameColor.Colorless) return colorA;

        int N = (int)level;
        int A = GetIndexInWheel(colorA, level);
        int B = GetIndexInWheel(colorB, level);

        if (A == -1 || B == -1) return colorA;
        if (A == B) return colorA;

        int dClockwise = (B - A + N) % N;
        int dCounterClockwise = (A - B + N) % N;

        int D;
        bool isClockwise;

        if (dClockwise <= dCounterClockwise)
        {
            D = dClockwise;
            isClockwise = true;
        }
        else
        {
            D = dCounterClockwise;
            isClockwise = false;
        }

        if (N % 2 == 0 && D == N / 2)
        {
            return GameColor.Colorless;
        }

        if (D == 1)
        {
            return colorB;
        }

        if (D > 1 && D % 2 != 0)
        {
            return colorA;
        }

        if (D > 1 && D % 2 == 0)
        {
            int i;
            if (isClockwise)
            {
                i = (A + D / 2) % N;
            }
            else
            {
                i = (A - D / 2 + N) % N;
            }

            return GetColorFromIndex(i, level);
        }

        return colorA;
    }
}
