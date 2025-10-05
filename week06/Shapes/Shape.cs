using System;

public class Shape
{
    private string _color;

    // Constructor
    public Shape(string color)
    {
        _color = color;
    }

    // Getter and Setter for color
    public string GetColor()
    {
        return _color;
    }

    public void SetColor(string color)
    {
        _color = color;
    }

    // Virtual method for GetArea (to be overridden by derived classes)
    public virtual double GetArea()
    {
        return 0; // Default value
    }
}
