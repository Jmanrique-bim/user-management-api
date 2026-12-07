namespace BackendDevModule2.Models;

public record User(int Id, string Name, string Email);

/// <summary>Request body for creating or updating a user.</summary>
public record UserInput(string Name, string Email);
