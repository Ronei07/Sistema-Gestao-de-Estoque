namespace GestaoEstoque.Core;

public class MovimentacaoEstoque
{
    public int Id { get; set; }

    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;

    public TipoMovimentacao Tipo { get; set; }
    public int Quantidade { get; set; }
    public DateTime Data { get; set; }
    public string? Observacao { get; set; }
}
