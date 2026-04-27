namespace RamirezEnzoParcial.Models
{
    public class Producto
    {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public decimal Precio { get; set; }
            public string Marca { get; set; }
            public bool Favorito { get; set; }
            public int CategoriaId { get; set; }
            public Categoria Categoria { get; set; }
    
    }
}
