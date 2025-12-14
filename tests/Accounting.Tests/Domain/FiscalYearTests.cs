using Accounting.Domain.Entities;
using Accounting.Domain.Exceptions;

namespace Accounting.Tests.Domain;

public class FiscalYearTests
{
    [Fact]
    public void Create_Should_Require_EndDate_After_StartDate()
    {
        var act = () => FiscalYear.Create("FY24", new DateOnly(2024, 1, 1), new DateOnly(2023, 12, 31));

        act.Should().Throw<DomainException>().WithMessage("*after start*");
    }

    [Fact]
    public void Close_Should_Set_Flag()
    {
        var fy = FiscalYear.Create("FY24", new DateOnly(2024, 1, 1), new DateOnly(2024, 12, 31));

        fy.Close();

        fy.IsClosed.Should().BeTrue();
    }
}
