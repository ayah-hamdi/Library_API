using System.ComponentModel.DataAnnotations;

 namespace Library.Application.DTOs.Auther;
 
 public class CreateAuthorRequest
 {
     [Required,StringLength(100)]
     public string Name { get; init; }=string.Empty;
     
 }