using System.Text;
using StockHub.Application.Common;
using StockHub.Application.Features.Reports;
using Xunit;

namespace StockHub.UnitTests.Application;

public class CsvWriterTests
{
    [Fact]
    public void Write_QuotesSpecialCharacters()
    {
        var bytes = CsvWriter.Write(["A"], [["x,\"y\""]]);

        Assert.EndsWith("A\r\n\"x,\"\"y\"\"\"\r\n", Encoding.UTF8.GetString(bytes));
    }

    [Fact]
    public void Text_NeutralizesFormula()
    {
        Assert.Equal("'=1+1", CsvWriter.Text("=1+1"));
    }

    [Fact]
    public void PageRequest_ClampsValues()
    {
        var page = new PageRequest(int.MaxValue, 100000, "  ").Normalize();

        Assert.Equal(100, page.PageSize);
        Assert.True(page.Skip >= 0);
        Assert.Null(page.Search);
    }
}
