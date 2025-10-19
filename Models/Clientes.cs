namespace System.ComponentModel.DataAnnotations;

public class Clientes
{
    [Key]
    public Int32 id {get;set;}
    public string? nit {get;set;}
    public string? nombres {get;set;}
    public string? apellidos {get;set;}
    public string? telefono {get;set;}
    public string? direccion {get;set;}
    public DateTime? fecha_nacimiento {get;set;}

}