using Dms.Common.Contracts.Models;

namespace Dms.Common.Contracts.Extensions
{
    public static class DiagnoseModelExtensions
    {
        public static string GetDisplayName(this DiagnoseModel model)
        {
            //TODO get localized name 
            return $"{model.Code} {model.Name}".Trim();
        }
    }
}
