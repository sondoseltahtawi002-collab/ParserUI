using System;
using System.Collections.Generic;

public class Parser
{
    static List<string> tokens;
    static int pos;

    static void Match(string expected)
    {
        if (pos < tokens.Count && tokens[pos] == expected)
            pos++;
        else
            throw new Exception("Syntax Error");
    }

    static void E()
    {
        T();
        while (pos < tokens.Count && tokens[pos] == "+")
        {
            Match("+");
            T();
        }
    }

    static void T()
    {
        F();
        while (pos < tokens.Count && tokens[pos] == "*")
        {
            Match("*");
            F();
        }
    }

    static void F()
    {
        if (pos >= tokens.Count)
            throw new Exception("Syntax Error");

        if (tokens[pos] == "id")
        {
            Match("id");
        }
        else if (tokens[pos] == "(")
        {
            Match("(");
            E();
            Match(")");
        }
        else
        {
            throw new Exception("Syntax Error");
        }
    }

    public static string Parse(string input)
    {
        // Tokenize by spaces; also trim and normalize
        tokens = new List<string>(input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        pos = 0;
        try
        {
            E();
            if (pos == tokens.Count)
                return "Valid Expression";
            else
                return "Syntax Error";
        }
        catch
        {
            return "Syntax Error";
        }
    }
}
