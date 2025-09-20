using System.ComponentModel.DataAnnotations;
using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models.Dtos
{
    [EntityName("dynamic_upsert_dto")]
    public class DynamicUpsertDto<T> where T : class
    {
        [Required]
        public string EntityType { get; set; } = string.Empty;
        
        [Required]
        public T Data { get; set; } = null!;
        
        public string? Operation { get; set; } = "upsert"; // upsert, create, update
    }

    public class DynamicUpsertRequestDto
    {
        [Required]
        public string EntityType { get; set; } = string.Empty;
        
        [Required]
        public object Data { get; set; } = null!;
        
        public string? Operation { get; set; } = "upsert";
    }
} 
