namespace APIMercado.Dtos
{
    public partial class ProdutoToAddDto
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; } = "";
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public string Categoria { get; set; } = "";
    }
}