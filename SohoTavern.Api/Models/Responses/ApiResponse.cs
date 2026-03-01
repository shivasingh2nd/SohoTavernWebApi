using System;

namespace SohoTavern.Api.Models.Responses;

public record ApiResponse<T>(string Status, T? Data, string? Message = null) where T : class
{
    public static ApiResponse<T> Success(T data) => new("success", data, null);
    public static ApiResponse<T> Fail(string message) => new("fail", null, message);
    public static ApiResponse<T> Error(string message) => new("error", null, message);
}

public record ApiListResponse<T>(string Status, int Results, T? Data, string? Message = null) where T : class
{
    public static ApiListResponse<T> Success(int count, T data) => new("success", count, data, null);
    public static ApiListResponse<T> Error(string message) => new("error", 0, null, message);
}