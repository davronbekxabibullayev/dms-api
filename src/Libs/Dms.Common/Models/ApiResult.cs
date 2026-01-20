namespace Dms.Common.Models
{
    public record ApiResult<TResult>(TResult Result, string Message);
}
