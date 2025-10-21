using APIMercado.Data;
using APIMercado.Dtos;
using APIMercado.Models;
using Microsoft.AspNetCore.Mvc;

namespace APIMercado.Controllers;

[ApiController]
[Route("[Controller]")]

public class ProdutoController : ControllerBase
{
    DataContextDapper _Dapper;

    public ProdutoController(IConfiguration config)
    {
        _Dapper = new DataContextDapper(config);
    }
    [HttpGet("TestConnection")]
    public DateTime TestConnection()
    {
        return _Dapper.LoadDataSingle<DateTime>("SELECT GETDATE()");
    }

    [HttpGet("GetNome")]

    public IEnumerable<Produto> GetNome()
    {
        string sql = @"
        SELECT 
            [ProdutoId],
            [Nome],
            [Preco],
            [Quantidade],
            [Categoria] 
        FROM EstoqueSchema.Estoque";

        IEnumerable<Produto> produto = _Dapper.LoadData<Produto>(sql);

        return produto;

    }

    [HttpGet("GetSingleNome/{ProdutoId}")]

    public Produto GetSingleNome(int ProdutoId)
    {
        string sql = @"
        SELECT 
            [ProdutoId],
            [Nome],
            [Preco],
            [Quantidade],
            [Categoria] 
        FROM EstoqueSchema.Estoque
        WHERE ProdutoId = " + ProdutoId.ToString();

        Produto produto = _Dapper.LoadDataSingle<Produto>(sql);

        return produto;
    }

    [HttpPut("EditProduto")]

    public IActionResult EditProduto(Produto produto)
    {
        string sql = @"
        UPDATE EstoqueSchema.Estoque 
            SET [Nome] = '" + produto.Nome +
            "', [Preco] = '" + produto.Preco +
            "', [Quantidade] = '" + produto.Quantidade +
            "', [Categoria] = '" + produto.Categoria +
        "' WHERE ProdutoId = " + produto.ProdutoId;

        if (_Dapper.ExecuteSql(sql))
        {
            return Ok();
        }

        throw new Exception("Erro ao atualizar");
    }

    [HttpPost("AddProduto")]
    
    public IActionResult AddProduto(ProdutoToAddDto produto)
    {
        string sql = @"
        INSERT INTO EstoqueSchema.Estoque( 
            [Nome],
            [Preco],
            [Quantidade],
            [Categoria])
        VALUES(" +
            "'" + produto.Nome +
            "', '" + produto.Preco +
            "', '" + produto.Quantidade +
            "', '" + produto.Categoria +
        "')";

        if (_Dapper.ExecuteSql(sql))
        {
            return Ok();
        }

        throw new Exception("Erro ao atualizar");
    }

}
