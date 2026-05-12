using System;
using System.Collections.Generic;

public interface IValidator
{
    bool Validate(string input);
}

public class LengthValidator : IValidator
{
    private readonly int _minLength;

    public LengthValidator(int minLength)
    {
        _minLength = minLength;
    }

    public bool Validate(string input)
    {
        return input != null && input.Length >= _minLength;
    }
}

public class ContainsUpperValidator : IValidator
{
    public bool Validate(string input)
    {
        if (input == null)
            return false;

        for (int i = 0; i < input.Length; i++)
        {
            if (char.IsUpper(input[i]))
                return true;
        }

        return false;
    }
}

public class ContainsDigitValidator : IValidator
{
    public bool Validate(string input)
    {
        if (input == null)
            return false;

        for (int i = 0; i < input.Length; i++)
        {
            if (char.IsDigit(input[i]))
                return true;
        }

        return false;
    }
}

public static class Solution
{
    public static bool ValidatePassword(string password, string[] rules)
    {
        List<IValidator> validators = new List<IValidator>();

        for (int i = 0; i < rules.Length; i++)
        {
            IValidator validator = CreateValidator(rules[i]);

            if (validator != null)
                validators.Add(validator);
        }

        for (int i = 0; i < validators.Count; i++)
        {
            if (!validators[i].Validate(password))
                return false;
        }

        return true;
    }

    private static IValidator CreateValidator(string rule)
    {
        if (rule == "upper")
            return new ContainsUpperValidator();

        if (rule == "digit")
            return new ContainsDigitValidator();

        if (rule != null && rule.StartsWith("length"))
        {
            string value = rule.Substring("length".Length);

            if (int.TryParse(value, out int minLength))
                return new LengthValidator(minLength);
        }

        return null;
    }
}