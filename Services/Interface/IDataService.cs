using LibraryDBApi.Models;
using ApiRestWorldGaming.Models;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IDataService
    {
        // Métodos básicos
        Task<StoredProcedureResult<IEnumerable<TResult>>> EjecutarProcedimientoAsync<TResult>(string nombreProcedimiento, object parametros) where TResult : new();
        Task<StoredProcedureResult<IEnumerable<TResult>>> EjecutarProcedimientoAsync<TResult>(string procedureName) where TResult : new();
        Task<BulkOperationResult> ActualizarDatosMasivamenteAsync<TModel>(string procedureName, IEnumerable<object> data, string keyColumn) where TModel : class;
        Task<BulkOperationResult> InsertarDatosMasivamenteAsync<TModel>(string procedureName, IEnumerable<object> data) where TModel : class;
    }
} 
