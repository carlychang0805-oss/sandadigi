namespace IssueReportSite.Models;

/// <summary>
/// 服務層操作結果（對齊 EIPLib.Models.Result；EIPLib 可用時改引用）。
/// </summary>
public class Result
{
    /// <summary>
    /// 是否成功。
    /// </summary>
    public bool IsSuccess { get; init; }

    /// <summary>
    /// 訊息。
    /// </summary>
    public string? Message { get; init; }

    /// <summary>
    /// 錯誤碼。
    /// </summary>
    public string? ErrorCode { get; init; } 

    /// <summary>
    /// 建立成功結果。
    /// </summary>
    /// <param name="message">訊息。</param>
    /// <returns>成功結果。</returns>
    public static Result Success(string? message = null) =>
        new() { IsSuccess = true, Message = message };

    /// <summary>
    /// 建立失敗結果。
    /// </summary>
    /// <param name="message">錯誤訊息。</param>
    /// <param name="errorCode">錯誤碼。</param>
    /// <returns>失敗結果。</returns>
    public static Result Failure(string message, string? errorCode = null) =>
        new() { IsSuccess = false, Message = message, ErrorCode = errorCode };

    /// <summary>
    /// 建立找不到資源結果。
    /// </summary>
    /// <param name="message">錯誤訊息。</param>
    /// <returns>失敗結果。</returns>
    public static Result NotFound(string message = "找不到資料") =>
        Failure(message, "NOT-FOUND");
}

/// <summary>
/// 含資料的服務層操作結果。
/// </summary>
/// <typeparam name="T">資料型別。</typeparam>
public class Result<T> : Result
{
    /// <summary>
    /// 回傳資料。
    /// </summary>
    public T? Data { get; init; }

    /// <summary>
    /// 建立成功結果。
    /// </summary>
    /// <param name="data">資料。</param>
    /// <param name="message">訊息。</param>
    /// <returns>成功結果。</returns>
    public static Result<T> Success(T data, string? message = null) =>
        new() { IsSuccess = true, Data = data, Message = message };

    /// <summary>
    /// 建立失敗結果。
    /// </summary>
    /// <param name="message">錯誤訊息。</param>
    /// <param name="errorCode">錯誤碼。</param>
    /// <returns>失敗結果。</returns>
    public new static Result<T> Failure(string message, string? errorCode = null) =>
        new() { IsSuccess = false, Message = message, ErrorCode = errorCode };

    /// <summary>
    /// 建立找不到資源結果。
    /// </summary>
    /// <param name="message">錯誤訊息。</param>
    /// <returns>失敗結果。</returns>
    public new static Result<T> NotFound(string message = "找不到資料") =>
        Failure(message, "NOT-FOUND");
}
