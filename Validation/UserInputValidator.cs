using System.Net.Mail;
using BackendDevModule2.Models;

namespace BackendDevModule2.Validation;

public static class UserInputValidator
{
    /// <summary>Returns field errors keyed by property name; empty when the input is valid.</summary>
    public static Dictionary<string, string[]> Validate(UserInput input)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(input.Name)) errors["name"] = ["Name is required."];
        if (!MailAddress.TryCreate(input.Email, out _)) errors["email"] = ["A valid email is required."];
        return errors;
    }
}
